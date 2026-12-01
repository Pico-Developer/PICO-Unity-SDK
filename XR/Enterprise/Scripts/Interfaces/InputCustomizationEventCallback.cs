using System;
using UnityEngine;

namespace ByteDance.PICO.Enterprise
{
    public sealed class InputCustomizationEventCallback : AndroidJavaProxy
    {
        private readonly Action<InputCustomizationEvent> callback;

        public InputCustomizationEventCallback(Action<InputCustomizationEvent> callback)
            : base("com.picoxr.tobservice.interfaces.InputCustomizationEventCallback")
        {
            this.callback = callback;
        }

        public void CallBack(string eventJson)
        {
            InputCustomizationEvent value =
                JsonParser.ParseInputCustomizationEventFromJson(eventJson);
            if (value == null || callback == null)
            {
                return;
            }

            _ = PXR_EnterpriseTools.Instance;
            PXR_EnterpriseTools.QueueOnMainThread(() => callback(value));
        }
    }
}
