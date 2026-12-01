using System;
using UnityEngine;

namespace ByteDance.PICO.Enterprise
{
    public sealed class CrownRotateCallback : AndroidJavaProxy
    {
        private readonly Action<CrownRotateEvent> callback;

        public CrownRotateCallback(Action<CrownRotateEvent> callback)
            : base("com.picoxr.tobservice.interfaces.CrownRotateCallback")
        {
            this.callback = callback;
        }

        public void CallBack(string eventJson)
        {
            CrownRotateEvent value = JsonParser.ParseCrownRotateEventFromJson(eventJson);
            if (value == null || callback == null)
            {
                return;
            }

            _ = PXR_EnterpriseTools.Instance;
            PXR_EnterpriseTools.QueueOnMainThread(() => callback(value));
        }
    }
}
