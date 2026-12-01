using System;

namespace ByteDance.PICO.Enterprise
{
    [Serializable]
    public class ContainerInfo
    {
        public string containerId;
        public string packageName;
        public string className;
        public string containerName;
        public int containerType;
        public int containerCategory;
        public int width;
        public int height;
        public int depth;
        public bool isSpatialApp;
        public bool isSystem;
        public bool hasFocus;
        public bool isVisible;
        public bool isSighted;
        public bool isStaged;
        public int lifeCycleState;
        public long createTime;
        public long lastActiveTime;
        public string callerPackageName;
        public int callerContainerId;
    }
}
