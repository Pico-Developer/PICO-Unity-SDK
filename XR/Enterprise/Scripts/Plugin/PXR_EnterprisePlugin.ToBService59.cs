#if UNITY_ANDROID && !UNITY_EDITOR
#define PICO_PLATFORM
#endif

using System;
using System.Collections.Generic;
using HandType = ByteDance.PICO.XR.HandType;

namespace ByteDance.PICO.Enterprise
{
    public partial class PXR_EnterprisePlugin
    {
        private const int ErrorServiceNotConnected = -5;
        private static readonly ListenerProxyRegistry<
            Action<CrownRotateEvent>,
            CrownRotateCallback> CrownRotateListeners =
            new ListenerProxyRegistry<Action<CrownRotateEvent>, CrownRotateCallback>();
        private static readonly ListenerProxyRegistry<
            Action<InputCustomizationEvent>,
            InputCustomizationEventCallback> InputCustomizationListeners =
            new ListenerProxyRegistry<
                Action<InputCustomizationEvent>,
                InputCustomizationEventCallback>();

        public static List<string> UPxr_GetContainerIDByPackage(string packageName)
        {
            if (packageName == null)
            {
                return null;
            }

            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetContainerIDByPackage),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string[] containerIds =
                tobHelper.Call<string[]>("getContainerIDByPackage", packageName);
            return containerIds == null ? null : new List<string>(containerIds);
#else
            return null;
#endif
        }

        public static string UPxr_GetContainerIDByClassName(string className)
        {
            if (className == null)
            {
                return null;
            }

            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetContainerIDByClassName),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? null
                : tobHelper.Call<string>("getContainerIDByClassName", className);
#else
            return null;
#endif
        }

        public static bool UPxr_SetContainerConfig(
            string containerId,
            ContainerConfig config)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetContainerConfig),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return false;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return false;
            }

            string json = JsonParser.ContainerConfigToJson(config);
            return json != null
                   && tobHelper.Call<bool>("setContainerConfig", containerId, json);
#else
            return false;
#endif
        }

        public static ContainerConfig UPxr_GetContainerConfig(string containerId)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetContainerConfig),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>("getContainerConfig", containerId);
            return JsonParser.ParseContainerConfigFromJson(json);
#else
            return null;
#endif
        }

        public static int UPxr_GetForceAllowAccessUsbSocket()
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetForceAllowAccessUsbSocket),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("getforceAllowaccessUsbSocket");
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetForceAllowAccessUsbSocket(
            bool enable,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetForceAllowAccessUsbSocket),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "setforceAllowaccessUsbSocket",
                    ToNativeBoolInt(enable),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetTrackingEnableLoopCorrect(
            bool enable,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetTrackingEnableLoopCorrect),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "setTrackingEnableLoopCorrect",
                    ToNativeBoolInt(enable),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_GetTrackingEnableLoopCorrect()
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetTrackingEnableLoopCorrect),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("getTrackingEnableLoopCorrect");
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetOpenXRArmSegmentationEnable(
            bool enable,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetOpenXRArmSegmentationEnable),
                    ToBServiceVersionGate.V57MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "setOpenXRArmSegmentationEnable",
                    ToNativeBoolInt(enable),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetInteractionStrategy(
            InteractionStrategy strategy,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetInteractionStrategy),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("setInteractionStrategy", (int)strategy, ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static InteractionStrategy UPxr_GetInteractionStrategy()
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetInteractionStrategy),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return (InteractionStrategy)ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            int result = tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("getInteractionStrategy");
            return (InteractionStrategy)result;
#else
            return (InteractionStrategy)ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_GetCopeMode(int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetCopeMode),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("pbsGetCopeMode", ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetSpatialRuntimePtwEnable(
            bool enable,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetSpatialRuntimePtwEnable),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "pbsSetSpatialRuntimePtwEnable",
                    ToNativeBoolInt(enable),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_GetSpatialRuntimePtwEnable(int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetSpatialRuntimePtwEnable),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("pbsGetSpatialRuntimePtwEnable", ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetShortcutState(
            ShortcutKeyEnum key,
            ShortcutStateEnum state,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetShortcutState),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "pbsSetShortcutState",
                    GetEnumType(key),
                    GetEnumType(state),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static ShortcutStateEnum UPxr_GetShortcutState(
            ShortcutKeyEnum key,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetShortcutState),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                return ShortcutStateEnum.ENABLED;
            }

#if PICO_PLATFORM
            int result = tobHelper == null
                ? (int)ShortcutStateEnum.ENABLED
                : tobHelper.Call<int>("pbsGetShortcutState", GetEnumType(key), ext);
            return (ShortcutStateEnum)result;
#else
            return ShortcutStateEnum.ENABLED;
#endif
        }

        public static void UPxr_RegisterCrownRotateListener(
            Action<CrownRotateEvent> onRotate,
            Action<bool> result = null)
        {
            if (onRotate == null)
            {
                QueueListenerResult(result, false);
                return;
            }

            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_RegisterCrownRotateListener),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                QueueListenerResult(result, false);
                return;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                QueueListenerResult(result, false);
                return;
            }

            CrownRotateCallback proxy = CrownRotateListeners.BeginRegistration(
                onRotate,
                callback => new CrownRotateCallback(callback),
                out bool created,
                out long generation);
            try
            {
                tobHelper.Call(
                    "pbsRegisterCrownRotateListener",
                    proxy,
                    new BoolCallback(success =>
                    {
                        CrownRotateListeners.CompleteRegistration(
                            onRotate,
                            proxy,
                            generation,
                            created,
                            success);
                        result?.Invoke(success);
                    }));
            }
            catch (Exception)
            {
                CrownRotateListeners.CompleteRegistration(
                    onRotate,
                    proxy,
                    generation,
                    created,
                    false);
                QueueListenerResult(result, false);
            }
#else
            QueueListenerResult(result, false);
#endif
        }

        public static void UPxr_UnregisterCrownRotateListener(
            Action<CrownRotateEvent> onRotate,
            Action<bool> result = null)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_UnregisterCrownRotateListener),
                    ToBServiceVersionGate.V58MinimumVersion))
            {
                QueueListenerResult(result, false);
                return;
            }

            if (!CrownRotateListeners.TryBeginUnregister(
                    onRotate,
                    out CrownRotateCallback proxy,
                    out long generation))
            {
                QueueListenerResult(result, false);
                return;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                CrownRotateListeners.CompleteUnregister(
                    onRotate,
                    proxy,
                    generation,
                    false);
                QueueListenerResult(result, false);
                return;
            }

            try
            {
                tobHelper.Call(
                    "pbsUnregisterCrownRotateListener",
                    proxy,
                    new BoolCallback(success =>
                    {
                        CrownRotateListeners.CompleteUnregister(
                            onRotate,
                            proxy,
                            generation,
                            success);
                        result?.Invoke(success);
                    }));
            }
            catch (Exception)
            {
                CrownRotateListeners.CompleteUnregister(
                    onRotate,
                    proxy,
                    generation,
                    false);
                QueueListenerResult(result, false);
            }
#else
            CrownRotateListeners.CompleteUnregister(
                onRotate,
                proxy,
                generation,
                false);
            QueueListenerResult(result, false);
#endif
        }

        public static HandTrackingResult UPxr_GetHandTrackingDataForDataCollection(
            HandType handType,
            long predictionOffsetNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetHandTrackingDataForDataCollection),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>(
                "getHandTrackingDataForDataCollection",
                ToNativeEnumInt(handType),
                predictionOffsetNs,
                ToNativeEnumInt(coordinateType),
                ext);
            return JsonParser.ParseHandTrackingResultFromJson(json);
#else
            return null;
#endif
        }

        public static Pose UPxr_GetHeadPoseForDataCollection(
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetHeadPoseForDataCollection),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>(
                "getHeadPoseForDataCollection",
                predictTimeNs,
                ToNativeEnumInt(coordinateType),
                ext);
            return JsonParser.ParsePoseFromJson(json);
#else
            return null;
#endif
        }

        public static List<Pose> UPxr_GetControllerPoseForDataCollection(
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetControllerPoseForDataCollection),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>(
                "getControllerPoseForDataCollection",
                predictTimeNs,
                ToNativeEnumInt(coordinateType),
                ext);
            return JsonParser.ParsePoseArrayFromJson(json);
#else
            return null;
#endif
        }

        public static Pose UPxr_GetSwiftPoseForDataCollection(
            string swiftSN,
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetSwiftPoseForDataCollection),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>(
                "getSwiftPoseForDataCollection",
                swiftSN,
                predictTimeNs,
                ToNativeEnumInt(coordinateType),
                ext);
            return JsonParser.ParsePoseFromJson(json);
#else
            return null;
#endif
        }

        public static int UPxr_StartCalibration(CalibrationTypeEnum type)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_StartCalibration),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("startCalibration", GetEnumType(type));
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetSpatialContainerVisibility(
            string containerId,
            bool isVisible,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetSpatialContainerVisibility),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "setSpatialContainerVisibility",
                    containerId,
                    isVisible,
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_SetAllContainerInVisible(int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetAllContainerInVisible),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("setAllContainerInVisible", ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static ContainerInfo UPxr_GetSpatialContainerInfoById(
            string containerId,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetSpatialContainerInfoById),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return null;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                return null;
            }

            string json = tobHelper.Call<string>(
                "getSpatialContainerInfoById",
                containerId,
                ext);
            return JsonParser.ParseContainerInfoFromJson(json);
#else
            return null;
#endif
        }

        public static int UPxr_SetTeaTrackerReportData(
            bool reportAllowed,
            int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetTeaTrackerReportData),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>(
                    "pbsSetTeaTrackerReportData",
                    ToNativeBoolInt(reportAllowed),
                    ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static int UPxr_GetTeaTrackerReportData(int ext = 0)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetTeaTrackerReportData),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return ErrorServiceNotConnected;
            }

#if PICO_PLATFORM
            return tobHelper == null
                ? ErrorServiceNotConnected
                : tobHelper.Call<int>("pbsGetTeaTrackerReportData", ext);
#else
            return ErrorServiceNotConnected;
#endif
        }

        public static void UPxr_SetControllerHomeFunction(
            ControllerEnum controller,
            HomeActionTypeEnum actionType,
            ControllerHomeFuncEnum function,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetControllerHomeFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetControllerHomeFunction",
                callback,
                GetEnumType(controller),
                GetEnumType(actionType),
                GetEnumType(function));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static ControllerHomeFuncEnum UPxr_GetControllerHomeFunction(
            ControllerEnum controller,
            HomeActionTypeEnum actionType)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetControllerHomeFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return actionType == HomeActionTypeEnum.ACTION_LONG
                    ? ControllerHomeFuncEnum.CONTROLLER_HOME_RECENTER
                    : ControllerHomeFuncEnum.CONTROLLER_HOME_DEFAULT;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                int result = tobHelper.Call<int>(
                    "pbsGetControllerHomeFunction",
                    GetEnumType(controller),
                    GetEnumType(actionType));
                return (ControllerHomeFuncEnum)result;
            }
#endif
            return actionType == HomeActionTypeEnum.ACTION_LONG
                ? ControllerHomeFuncEnum.CONTROLLER_HOME_RECENTER
                : ControllerHomeFuncEnum.CONTROLLER_HOME_DEFAULT;
        }

        public static void UPxr_SetComboKeyFunction(
            ComboKeyEnum comboKey,
            ComboFuncEnum function,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetComboKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetComboKeyFunction",
                callback,
                GetEnumType(comboKey),
                GetEnumType(function));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static ComboFuncEnum UPxr_GetComboKeyFunction(ComboKeyEnum comboKey)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetComboKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return comboKey == ComboKeyEnum.COMBO_FUNC_VOL_UP_SHORT
                    ? ComboFuncEnum.COMBO_FUNC_SCREEN_CAP
                    : ComboFuncEnum.COMBO_FUNC_SCREEN_RECORD;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                int result = tobHelper.Call<int>(
                    "pbsGetComboKeyFunction",
                    GetEnumType(comboKey));
                return (ComboFuncEnum)result;
            }
#endif
            return comboKey == ComboKeyEnum.COMBO_FUNC_VOL_UP_SHORT
                ? ComboFuncEnum.COMBO_FUNC_SCREEN_CAP
                : ComboFuncEnum.COMBO_FUNC_SCREEN_RECORD;
        }

        public static void UPxr_SetGestureHomeFunction(
            GestureHomeFuncEnum function,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetGestureHomeFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetGestureHomeFunction",
                callback,
                GetEnumType(function));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static GestureHomeFuncEnum UPxr_GetGestureHomeFunction()
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetGestureHomeFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return GestureHomeFuncEnum.GESTURE_HOME_DEFAULT;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                return (GestureHomeFuncEnum)tobHelper.Call<int>(
                    "pbsGetGestureHomeFunction");
            }
#endif
            return GestureHomeFuncEnum.GESTURE_HOME_DEFAULT;
        }

        public static void UPxr_SetGestureHomeButtonVisible(
            SwitchEnum visible,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetGestureHomeButtonVisible),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetGestureHomeButtonVisible",
                callback,
                GetEnumType(visible));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static SwitchEnum UPxr_GetGestureHomeButtonVisible()
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetGestureHomeButtonVisible),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return SwitchEnum.S_ON;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                return (SwitchEnum)tobHelper.Call<int>(
                    "pbsGetGestureHomeButtonVisible");
            }
#endif
            return SwitchEnum.S_ON;
        }

        public static void UPxr_SetCrownKeyFunction(
            CrownActionTypeEnum actionType,
            CrownFuncEnum function,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetCrownKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetCrownKeyFunction",
                callback,
                GetEnumType(actionType),
                GetEnumType(function));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static CrownFuncEnum UPxr_GetCrownKeyFunction(
            CrownActionTypeEnum actionType)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetCrownKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return CrownFuncEnum.CROWN_FUNC_DEFAULT;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                return (CrownFuncEnum)tobHelper.Call<int>(
                    "pbsGetCrownKeyFunction",
                    GetEnumType(actionType));
            }
#endif
            return CrownFuncEnum.CROWN_FUNC_DEFAULT;
        }

        public static void UPxr_SetFunctionKeyFunction(
            FunctionKeyActionTypeEnum actionType,
            FunctionKeyFuncEnum function,
            Action<bool> callback)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_SetFunctionKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(callback, false);
                return;
            }

#if PICO_PLATFORM
            CallInputCustomizationSetter(
                "pbsSetFunctionKeyFunction",
                callback,
                GetEnumType(actionType),
                GetEnumType(function));
#else
            QueueListenerResult(callback, false);
#endif
        }

        public static FunctionKeyFuncEnum UPxr_GetFunctionKeyFunction(
            FunctionKeyActionTypeEnum actionType)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_GetFunctionKeyFunction),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                return FunctionKeyFuncEnum.FUNCTION_KEY_DEFAULT;
            }

#if PICO_PLATFORM
            if (tobHelper != null)
            {
                return (FunctionKeyFuncEnum)tobHelper.Call<int>(
                    "pbsGetFunctionKeyFunction",
                    GetEnumType(actionType));
            }
#endif
            return FunctionKeyFuncEnum.FUNCTION_KEY_DEFAULT;
        }

        public static void UPxr_RegisterInputCustomizationEventListener(
            Action<InputCustomizationEvent> onEvent,
            Action<bool> result = null)
        {
            if (onEvent == null)
            {
                QueueListenerResult(result, false);
                return;
            }

            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_RegisterInputCustomizationEventListener),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(result, false);
                return;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                QueueListenerResult(result, false);
                return;
            }

            InputCustomizationEventCallback proxy =
                InputCustomizationListeners.BeginRegistration(
                onEvent,
                callback => new InputCustomizationEventCallback(callback),
                out bool created,
                out long generation);
            try
            {
                tobHelper.Call(
                    "pbsRegisterInputCustomizationEventListener",
                    proxy,
                    new BoolCallback(success =>
                    {
                        InputCustomizationListeners.CompleteRegistration(
                            onEvent,
                            proxy,
                            generation,
                            created,
                            success);
                        result?.Invoke(success);
                    }));
            }
            catch (Exception)
            {
                InputCustomizationListeners.CompleteRegistration(
                    onEvent,
                    proxy,
                    generation,
                    created,
                    false);
                QueueListenerResult(result, false);
            }
#else
            QueueListenerResult(result, false);
#endif
        }

        public static void UPxr_UnregisterInputCustomizationEventListener(
            Action<InputCustomizationEvent> onEvent,
            Action<bool> result = null)
        {
            if (!ToBServiceVersionGate.IsSupported(
                    nameof(UPxr_UnregisterInputCustomizationEventListener),
                    ToBServiceVersionGate.V59MinimumVersion))
            {
                QueueListenerResult(result, false);
                return;
            }

            if (!InputCustomizationListeners.TryBeginUnregister(
                    onEvent,
                    out InputCustomizationEventCallback proxy,
                    out long generation))
            {
                QueueListenerResult(result, false);
                return;
            }

#if PICO_PLATFORM
            if (tobHelper == null)
            {
                InputCustomizationListeners.CompleteUnregister(
                    onEvent,
                    proxy,
                    generation,
                    false);
                QueueListenerResult(result, false);
                return;
            }

            try
            {
                tobHelper.Call(
                    "pbsUnregisterInputCustomizationEventListener",
                    proxy,
                    new BoolCallback(success =>
                    {
                        InputCustomizationListeners.CompleteUnregister(
                            onEvent,
                            proxy,
                            generation,
                            success);
                        result?.Invoke(success);
                    }));
            }
            catch (Exception)
            {
                InputCustomizationListeners.CompleteUnregister(
                    onEvent,
                    proxy,
                    generation,
                    false);
                QueueListenerResult(result, false);
            }
#else
            InputCustomizationListeners.CompleteUnregister(
                onEvent,
                proxy,
                generation,
                false);
            QueueListenerResult(result, false);
#endif
        }

        private static int ToNativeBoolInt(bool value)
        {
            return value ? 1 : 0;
        }

        private static int ToNativeEnumInt(Enum value)
        {
            return Convert.ToInt32(value);
        }

        private static void CallInputCustomizationSetter(
            string methodName,
            Action<bool> callback,
            params object[] arguments)
        {
#if PICO_PLATFORM
            if (tobHelper == null)
            {
                QueueListenerResult(callback, false);
                return;
            }

            object[] callArguments = new object[arguments.Length + 1];
            Array.Copy(arguments, callArguments, arguments.Length);
            callArguments[arguments.Length] = new BoolCallback(callback);
            try
            {
                tobHelper.Call(methodName, callArguments);
            }
            catch (Exception)
            {
                QueueListenerResult(callback, false);
            }
#else
            QueueListenerResult(callback, false);
#endif
        }

        private static void QueueListenerResult(Action<bool> callback, bool result)
        {
            if (callback == null)
            {
                return;
            }

            _ = PXR_EnterpriseTools.Instance;
            PXR_EnterpriseTools.QueueOnMainThread(() => callback(result));
        }

        private static void ClearToBServiceListenerRegistries()
        {
            CrownRotateListeners.Clear();
            InputCustomizationListeners.Clear();
        }
    }
}
