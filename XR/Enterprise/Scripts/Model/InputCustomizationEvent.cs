using System;

namespace ByteDance.PICO.Enterprise
{
    [Serializable]
    public class InputCustomizationEvent
    {
        public int eventCode;
        public long eventTime;
        public long sequence;
    }
}
