using System;

namespace ByteDance.PICO.Enterprise
{
    [Serializable]
    public class HandTrackingResult
    {
        public const int HAND_LEFT = 0;
        public const int HAND_RIGHT = 1;
        public const int COORDINATE_GLOBAL = 1;
        public const int COORDINATE_LOCAL = 2;

        public const int STATUS_HAND_TRACKED = 1;
        public const int STATUS_INPUT_VALID = 2;
        public const int STATUS_RAY_VALID = 4;
        public const int STATUS_HOME_VALID = 8;
        public const int STATUS_SYSTEM_GESTURE_IN_PROGRESS = 64;
        public const int STATUS_DOMINANT_HAND = 128;
        public const int STATUS_MENU_PRESSED = 256;
        public const int STATUS_HOME_PRESSED = 512;
        public const int STATUS_RESET_PRESSED = 1024;
        public const int STATUS_QUICK_HOME_PRESSED = 2048;
        public const int STATUS_FIST_GESTURE = 4096;
        public const int STATUS_RELEASE_GESTURE = 8192;

        public const int PINCH_THUMB = 1;
        public const int PINCH_INDEX = 2;
        public const int PINCH_MIDDLE = 4;
        public const int PINCH_RING = 8;
        public const int PINCH_PINKY = 16;

        public const int CONFIDENCE_LOW = 0;
        public const int CONFIDENCE_HIGH = 1;

        public const int FINGER_THUMB = 0;
        public const int FINGER_INDEX = 1;
        public const int FINGER_MIDDLE = 2;
        public const int FINGER_RING = 3;
        public const int FINGER_PINKY = 4;

        public const int JOINT_PALM = 0;
        public const int JOINT_WRIST = 1;
        public const int JOINT_THUMB_METACARPAL = 2;
        public const int JOINT_THUMB_PROXIMAL = 3;
        public const int JOINT_THUMB_DISTAL = 4;
        public const int JOINT_THUMB_TIP = 5;
        public const int JOINT_INDEX_METACARPAL = 6;
        public const int JOINT_INDEX_PROXIMAL = 7;
        public const int JOINT_INDEX_INTERMEDIATE = 8;
        public const int JOINT_INDEX_DISTAL = 9;
        public const int JOINT_INDEX_TIP = 10;
        public const int JOINT_MIDDLE_METACARPAL = 11;
        public const int JOINT_MIDDLE_PROXIMAL = 12;
        public const int JOINT_MIDDLE_INTERMEDIATE = 13;
        public const int JOINT_MIDDLE_DISTAL = 14;
        public const int JOINT_MIDDLE_TIP = 15;
        public const int JOINT_RING_METACARPAL = 16;
        public const int JOINT_RING_PROXIMAL = 17;
        public const int JOINT_RING_INTERMEDIATE = 18;
        public const int JOINT_RING_DISTAL = 19;
        public const int JOINT_RING_TIP = 20;
        public const int JOINT_LITTLE_METACARPAL = 21;
        public const int JOINT_LITTLE_PROXIMAL = 22;
        public const int JOINT_LITTLE_INTERMEDIATE = 23;
        public const int JOINT_LITTLE_DISTAL = 24;
        public const int JOINT_LITTLE_TIP = 25;
        public const int JOINT_COUNT = 26;
        public const int FINGER_COUNT = 5;
        public const int PINCH_COUNT = 5;

        public int resultCode;
        public int handType;
        public int coordinateType;
        public int status;
        public int pinches;
        public float[] pinchStrength;
        public float clickStrength;
        public float handScale;
        public int handConfidence;
        public int[] fingerConfidence;
        public long requestedTimestampNs;
        public long sampleTimestampNs;
        public float[] rootPosition;
        public float[] rootOrientation;
        public float[] pointerPosition;
        public float[] pointerOrientation;
        public float[] jointPositions;
        public float[] jointOrientations;
        public float[] jointRadii;
        public long[] jointLocationFlags;

        public HandTrackingResult()
        {
            pinchStrength = new float[PINCH_COUNT];
            fingerConfidence = new int[FINGER_COUNT];
            rootPosition = new float[3];
            rootOrientation = new float[4];
            pointerPosition = new float[3];
            pointerOrientation = new float[4];
            jointPositions = new float[JOINT_COUNT * 3];
            jointOrientations = new float[JOINT_COUNT * 4];
            jointRadii = new float[JOINT_COUNT];
            jointLocationFlags = new long[JOINT_COUNT];
        }
    }
}
