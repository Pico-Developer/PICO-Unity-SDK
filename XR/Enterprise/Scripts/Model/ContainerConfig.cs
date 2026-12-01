using System;

namespace ByteDance.PICO.Enterprise
{
    [Serializable]
    public class ContainerConfig
    {
        [Serializable]
        public class Resize
        {
            public int width;
            public int height;
            public int depth;
        }

        public ContainerPose pose;
        public float scale = -1.0f;
        public Resize resize;
        public bool scaleBarVisible = true;
        public bool captionBarVisible = true;
        public bool focusMode;
        public bool captionBarClosable = true;
        public bool captionBarCollapsible = true;
        public bool captionBarDraggable = true;
    }
}
