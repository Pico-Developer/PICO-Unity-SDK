#if ENABLE_PICO_XR_SDK
/*******************************************************************************
Copyright © 2015-2022 PICO Technology Co., Ltd.All rights reserved.  

NOTICE：All information contained herein is, and remains the property of 
PICO Technology Co., Ltd. The intellectual and technical concepts 
contained herein are proprietary to PICO Technology Co., Ltd. and may be 
covered by patents, patents in process, and are protected by trade secret or 
copyright law. Dissemination of this information or reproduction of this 
material is strictly forbidden unless prior written permission is obtained from
PICO Technology Co., Ltd. 
*******************************************************************************/

using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Rendering;
using UnityEngine;
using UnityEngine.XR;

namespace ByteDance.PICO.XR
{
    internal static class PXR_SrpFoveationRendering
    {
#if UNITY_6000_0_OR_NEWER
        private static readonly List<XRDisplaySubsystem> DisplaySubsystems = new List<XRDisplaySubsystem>();
        private static bool hasRequestedState;
        private static FoveationLevel requestedLevel;
        private static bool requestedIsETFR;
#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool nativeBridgeUnavailable;
        [DllImport(PXR_Plugin.PXR_PLATFORM_DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern int Pxr_EnableSrpFoveationInfo(int enabled, string engineVersion);
#endif
#endif

        internal static bool TryApplyProjectSettings()
        {
#if UNITY_6000_0_OR_NEWER
            if (hasRequestedState)
            {
                return TryApplyRequestedState();
            }

            PXR_ProjectSetting projectConfig = PXR_ProjectSetting.GetProjectConfig();
            if (projectConfig == null)
            {
                return false;
            }

            return TrySetFoveationLevel(projectConfig.foveationLevel, projectConfig.enableETFR);
#else
            return false;
#endif
        }

        internal static bool TryReapplyLastRequestedState()
        {
#if UNITY_6000_0_OR_NEWER
            return hasRequestedState ? TryApplyRequestedState() : TryApplyProjectSettings();
#else
            return false;
#endif
        }

        internal static bool TrySetFoveationLevel(FoveationLevel level, bool isETFR)
        {
#if UNITY_6000_0_OR_NEWER
            requestedLevel = level;
            requestedIsETFR = isETFR;
            hasRequestedState = true;
            return TryApplyRequestedState();
#else
            return false;
#endif
        }

#if UNITY_6000_0_OR_NEWER
        private static bool TryApplyRequestedState()
        {
            XRDisplaySubsystem displaySubsystem;
            if (!TryGetRunningDisplaySubsystem(out displaySubsystem))
            {
                return false;
            }

            // Only SRP on Unity 6/Vulkan opts in. Built-in keeps legacy eye attachments.
            // Pair this C# change with the updated AAR; old AARs fail back safely.
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!nativeBridgeUnavailable)
            {
                try
                {
                    bool useBridge = GraphicsSettings.currentRenderPipeline != null &&
                                     SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan;
                    Pxr_EnableSrpFoveationInfo(useBridge ? 1 : 0, Application.unityVersion);
                }
                catch (System.EntryPointNotFoundException)
                {
                    nativeBridgeUnavailable = true;
                    Debug.LogWarning("SRP_FOVEATION_V3 native bridge unavailable; use matching experimental AAR.");
                }
            }
#endif
            displaySubsystem.foveatedRenderingFlags = requestedIsETFR && requestedLevel != FoveationLevel.None
                ? XRDisplaySubsystem.FoveatedRenderingFlags.GazeAllowed
                : XRDisplaySubsystem.FoveatedRenderingFlags.None;
            displaySubsystem.foveatedRenderingLevel = ToSrpFoveationLevel(requestedLevel);
            return true;
        }
#endif

        internal static bool TryGetFoveationLevel(out FoveationLevel level)
        {
#if UNITY_6000_0_OR_NEWER
            XRDisplaySubsystem displaySubsystem;
            if (TryGetRunningDisplaySubsystem(out displaySubsystem))
            {
                level = FromSrpFoveationLevel(displaySubsystem.foveatedRenderingLevel);
                return true;
            }
#endif
            level = FoveationLevel.None;
            return false;
        }

#if UNITY_6000_0_OR_NEWER
        private static bool TryGetRunningDisplaySubsystem(out XRDisplaySubsystem displaySubsystem)
        {
            DisplaySubsystems.Clear();
            SubsystemManager.GetSubsystems(DisplaySubsystems);
            for (int i = 0; i < DisplaySubsystems.Count; i++)
            {
                XRDisplaySubsystem candidate = DisplaySubsystems[i];
                if (candidate != null && candidate.running)
                {
                    displaySubsystem = candidate;
                    return true;
                }
            }

            displaySubsystem = null;
            return false;
        }

        private static float ToSrpFoveationLevel(FoveationLevel level)
        {
            switch (level)
            {
                case FoveationLevel.Low:
                    return 0.25f;
                case FoveationLevel.Med:
                    return 0.5f;
                case FoveationLevel.High:
                    return 0.75f;
                case FoveationLevel.TopHigh:
                    return 1.0f;
                case FoveationLevel.None:
                default:
                    return 0.0f;
            }
        }

        private static FoveationLevel FromSrpFoveationLevel(float level)
        {
            if (level <= 0.0f)
            {
                return FoveationLevel.None;
            }

            if (level <= 0.25f)
            {
                return FoveationLevel.Low;
            }

            if (level <= 0.5f)
            {
                return FoveationLevel.Med;
            }

            if (level <= 0.75f)
            {
                return FoveationLevel.High;
            }

            return FoveationLevel.TopHigh;
        }
#endif
    }
}
#endif
