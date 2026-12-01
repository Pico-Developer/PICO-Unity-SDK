using System;
using System.Collections;
using LitJson;
using UnityEngine;

namespace ByteDance.PICO.Enterprise
{
    public partial class JsonParser
    {
        public static HandTrackingResult ParseHandTrackingResultFromJson(string json)
        {
            return ParseToBServiceModel<HandTrackingResult>(json);
        }

        public static ContainerConfig ParseContainerConfigFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                JsonData root = JsonMapper.ToObject(json);
                if (root == null || !root.IsObject)
                {
                    return null;
                }

                bool hasPose = HasObjectProperty(root, "pose");
                bool hasResize = HasObjectProperty(root, "resize");
                ContainerConfig config = JsonUtility.FromJson<ContainerConfig>(json);
                if (config == null)
                {
                    return null;
                }

                if (!hasPose)
                {
                    config.pose = null;
                }

                if (!hasResize)
                {
                    config.resize = null;
                }

                return config;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"JSON parse error: {exception.Message}");
                return null;
            }
        }

        public static ContainerInfo ParseContainerInfoFromJson(string json)
        {
            return ParseToBServiceModel<ContainerInfo>(json);
        }

        public static InputCustomizationEvent ParseInputCustomizationEventFromJson(string json)
        {
            return ParseToBServiceModel<InputCustomizationEvent>(json);
        }

        public static CrownRotateEvent ParseCrownRotateEventFromJson(string json)
        {
            return ParseToBServiceModel<CrownRotateEvent>(json);
        }

        public static string ContainerConfigToJson(ContainerConfig config)
        {
            if (config == null)
            {
                return null;
            }

            try
            {
                JsonData root = JsonMapper.ToObject(JsonUtility.ToJson(config));
                IDictionary fields = root as IDictionary;
                if (fields == null)
                {
                    return null;
                }

                if (config.pose == null)
                {
                    fields.Remove("pose");
                }

                if (config.resize == null)
                {
                    fields.Remove("resize");
                }

                return root.ToJson();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Object to JSON error: {exception.Message}");
                return null;
            }
        }

        private static T ParseToBServiceModel<T>(string json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"JSON parse error: {exception.Message}");
                return null;
            }
        }

        private static bool HasObjectProperty(JsonData root, string propertyName)
        {
            return root.ContainsKey(propertyName)
                   && root[propertyName] != null
                   && root[propertyName].IsObject;
        }
    }
}
