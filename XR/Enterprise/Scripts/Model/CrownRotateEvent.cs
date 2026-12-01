using System;

namespace ByteDance.PICO.Enterprise
{
    [Serializable]
    public class CrownRotateEvent
    {
        public const int DIRECTION_CW = 1;
        public const int DIRECTION_CCW = 2;

        public int direction;
        public int steps;
        public long eventTime;
        public int source;
        public long sequence;
    }
}
