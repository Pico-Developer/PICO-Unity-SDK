"""Check exported Sample Texture 2D UVs against Unity UVs and glTF mesh data.

Usage:
  python3 texture_uv_regression.py material.usda character.glb unity-uv0.json

The JSON is {"uv0": [{"x": ..., "y": ...}, ...]} from the source Unity mesh.
This checks exported graph arithmetic, not device rendering. The image-boundary
contract is top-left image coordinates; graph math is bottom-left Unity UVs.
"""

import json
import math
import re
import struct
import sys
from pathlib import Path


def parse_value(text):
    if text.startswith("<"):
        return ("connection", text[1:text.index(">")])
    if text.startswith("("):
        return [float(part) for part in text[1:text.index(")")].split(",")]
    if text.startswith('"'):
        return text.split('"')[1]
    if text.startswith("@"):
        return text.split("@")[1]
    return [float(text)]


def ports(body):
    return {
        name: parse_value(value)
        for name, value in re.findall(
            r"^\s*\w+ inputs:(\w+)(?:\.connect)? = (.+)$", body, re.M
        )
    }


class ExportedGraph:
    def __init__(self, source):
        text = Path(source).read_text()
        self.properties = ports(text.split("def Shader", 1)[0])
        self.nodes = {}
        for name, body in re.findall(
            r'def Shader "([^"]+)"\s*\{(.*?)\n\s*\}', text, re.S
        ):
            node_type = re.search(r'info:id = "([^"]+)"', body).group(1)
            self.nodes[name] = (node_type, ports(body))

    def read(self, value, uv):
        if isinstance(value, tuple):
            connection = value[1]
            if ".inputs:" in connection:
                return self.properties[connection.split(".inputs:")[1]]
            return self.evaluate(connection.rsplit("/", 1)[1].split(".outputs:")[0], uv)
        return value

    def evaluate(self, name, uv):
        node_type, inputs = self.nodes[name]
        get = lambda port: self.read(inputs[port], uv)
        if node_type in ("ND_texcoord_vector2", "UsdPrimvarReader_float2"):
            return uv
        if node_type.startswith("ND_swizzle_"):
            values = get("in")
            return [values["xyzw".index(c) if c in "xyzw" else "rgba".index(c)]
                    for c in get("channels")]
        if node_type.startswith("ND_combine"):
            return [get("in" + str(i))[0] for i in range(1, int(node_type[10]) + 1)]
        if node_type.startswith("ND_constant"):
            return get("value")
        if node_type.startswith(("ND_add_", "ND_multiply_")):
            a, b = get("in1"), get("in2")
            operation = (lambda x, y: x + y) if node_type.startswith("ND_add_") else (lambda x, y: x * y)
            return [operation(a[i % len(a)], b[i % len(b)])
                    for i in range(max(len(a), len(b)))]
        raise AssertionError("Unsupported node in UV path: " + node_type)

    def sample_uv(self, property_name, uv):
        samples = []
        for node_type, inputs in self.nodes.values():
            if node_type != "ND_image_vector4":
                continue
            file = inputs.get("file")
            if isinstance(file, tuple) and file[1].endswith(".inputs:" + property_name):
                samples.append(self.read(inputs["texcoord"], uv))
        assert len(samples) == 1, (property_name, samples)
        return samples[0]


def mesh_uvs(file, vertex_count):
    data = Path(file).read_bytes()
    assert data[:4] == b"glTF"
    offset, document, binary = 12, None, None
    while offset < len(data):
        length, kind = struct.unpack_from("<II", data, offset)
        chunk = data[offset + 8:offset + 8 + length]
        if kind == 0x4E4F534A:
            document = json.loads(chunk)
        elif kind == 0x004E4942:
            binary = chunk
        offset += 8 + length
    candidates = set()
    for mesh in document["meshes"]:
        for primitive in mesh["primitives"]:
            accessor_id = primitive["attributes"].get("TEXCOORD_0")
            if accessor_id is not None and document["accessors"][accessor_id]["count"] == vertex_count:
                candidates.add(accessor_id)
    assert len(candidates) == 1, ("Expected one matching UV0 accessor", candidates)
    accessor = document["accessors"][candidates.pop()]
    assert accessor["componentType"] == 5126 and accessor["type"] == "VEC2"
    view = document["bufferViews"][accessor["bufferView"]]
    base = view.get("byteOffset", 0) + accessor.get("byteOffset", 0)
    stride = view.get("byteStride", 8)
    return [struct.unpack_from("<ff", binary, base + i * stride) for i in range(vertex_count)]


def check(usd_path, mesh_path, source_path):
    source = json.loads(Path(source_path).read_text())["uv0"]
    exported = mesh_uvs(mesh_path, len(source))
    graph = ExportedGraph(usd_path)
    worst_mesh, worst_sample = 0.0, 0.0
    # Nonidentity and negative tiling catch a flip accidentally placed before
    # the artist-authored transform instead of at the sampling boundary.
    transforms = [graph.properties["_MainTex_ST"], [2.3, 0.7, 0.13, 0.21],
                  [-0.8, -1.4, 0.32, 0.16]]
    for original, uv in zip(source, exported):
        worst_mesh = max(worst_mesh, abs(uv[0] - original["x"]),
                         abs(uv[1] - (1 - original["y"])))
        for transform in transforms:
            graph.properties["_MainTex_ST"] = transform
            expected = [original["x"] * transform[0] + transform[2],
                        1 - (original["y"] * transform[1] + transform[3])]
            for texture in ("_MainTex", "_SpecTex"):
                actual = graph.sample_uv(texture, uv)
                assert all(math.isfinite(v) for v in actual)
                worst_sample = max(worst_sample, *(abs(a - b) for a, b in zip(actual, expected)))
    assert worst_mesh < 1e-6, ("Unexpected glTF UV convention", worst_mesh)
    assert worst_sample < 1e-6, ("Image sampling UV mismatch", worst_sample)
    checks = len(source) * len(transforms) * 2
    print(f"PASS: {checks} sample-coordinate checks over {len(source)} real vertices; "
          f"mesh error={worst_mesh:.3g}, image UV error={worst_sample:.3g}")


if __name__ == "__main__":
    if len(sys.argv) != 4:
        raise SystemExit(__doc__)
    check(*sys.argv[1:])
