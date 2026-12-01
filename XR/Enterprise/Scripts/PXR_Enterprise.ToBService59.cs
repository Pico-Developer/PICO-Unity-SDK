using System.Collections.Generic;
using System;
using HandType = ByteDance.PICO.XR.HandType;

namespace ByteDance.PICO.Enterprise
{
    public partial class PXR_Enterprise
    {
        /// <summary>
        /// Gets the runtime Spatial Container IDs for a package.
        /// Requires PICO OS 6.1.0 or later. An empty list means no running match;
        /// null means the query is unavailable or failed.
        /// </summary>
        public static List<string> GetContainerIDByPackage(string packageName)
        {
            return PXR_EnterprisePlugin.UPxr_GetContainerIDByPackage(packageName);
        }

        /// <summary>
        /// Gets the runtime Spatial Container ID for an Activity class name.
        /// Requires PICO OS 6.1.0 or later. Returns null when no match exists or
        /// when the query is unavailable.
        /// </summary>
        public static string GetContainerIDByClassName(string className)
        {
            return PXR_EnterprisePlugin.UPxr_GetContainerIDByClassName(className);
        }

        /// <summary>
        /// Applies configuration to a running Spatial Container.
        /// Requires PICO OS 6.1.0 or later. Returns false for invalid input,
        /// unsupported firmware, service disconnection, or a native failure.
        /// </summary>
        public static bool SetContainerConfig(string containerId, ContainerConfig config)
        {
            return PXR_EnterprisePlugin.UPxr_SetContainerConfig(containerId, config);
        }

        /// <summary>
        /// Gets configuration for a running Spatial Container.
        /// Requires PICO OS 6.1.0 or later. Returns null when the container is
        /// unavailable, unsupported, disconnected, or cannot be parsed.
        /// </summary>
        public static ContainerConfig GetContainerConfig(string containerId)
        {
            return PXR_EnterprisePlugin.UPxr_GetContainerConfig(containerId);
        }

        /// <summary>
        /// Gets whether USB socket access is forced.
        /// Requires PICO OS 6.1.0 or later. Native values are 0 for disabled,
        /// 1 for enabled, and -5 when the service is disconnected.
        /// </summary>
        public static int GetForceAllowAccessUsbSocket()
        {
            return PXR_EnterprisePlugin.UPxr_GetForceAllowAccessUsbSocket();
        }

        /// <summary>
        /// Sets whether USB socket access is forced.
        /// Requires PICO OS 6.1.0 or later. Returns the unmodified native result;
        /// 0 is success and -5 indicates service disconnection.
        /// </summary>
        public static int SetForceAllowAccessUsbSocket(bool enable, int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetForceAllowAccessUsbSocket(enable, ext);
        }

        /// <summary>
        /// Enables or disables tracking loop correction.
        /// Requires PICO OS 6.1.0 or later. Returns the unmodified native result;
        /// 0 is success, 1 is failure, and -5 indicates service disconnection.
        /// </summary>
        public static int SetTrackingEnableLoopCorrect(bool enable, int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetTrackingEnableLoopCorrect(enable, ext);
        }

        /// <summary>
        /// Gets the tracking loop-correction state.
        /// Requires PICO OS 6.1.0 or later. Returns 0 when disabled, 1 when
        /// enabled, -2 when unsupported, or -5 when disconnected.
        /// </summary>
        public static int GetTrackingEnableLoopCorrect()
        {
            return PXR_EnterprisePlugin.UPxr_GetTrackingEnableLoopCorrect();
        }

        /// <summary>
        /// Enables or disables OpenXR arm segmentation.
        /// Requires PICO OS 6.1.0 or later. Returns the unmodified native result.
        /// There is no authoritative native getter for this setting.
        /// </summary>
        public static int SetOpenXRArmSegmentationEnable(bool enable, int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetOpenXRArmSegmentationEnable(enable, ext);
        }

        /// <summary>
        /// Sets the controller and hand interaction strategy.
        /// Requires PICO OS 6.2.0 or later. Returns 0 on success, 1 on a native
        /// configuration failure, -3 for an invalid strategy, or -5 when disconnected.
        /// </summary>
        public static int SetInteractionStrategy(
            InteractionStrategy strategy,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetInteractionStrategy(strategy, ext);
        }

        /// <summary>
        /// Gets the controller and hand interaction strategy.
        /// Requires PICO OS 6.2.0 or later. The underlying integer can be -5 when
        /// disconnected, so callers should inspect the numeric enum value.
        /// </summary>
        public static InteractionStrategy GetInteractionStrategy()
        {
            return PXR_EnterprisePlugin.UPxr_GetInteractionStrategy();
        }

        /// <summary>
        /// Gets the COPE mode state.
        /// Requires PICO OS 6.2.0 or later. Returns 1 when enabled, 0 when disabled,
        /// 2 when the caller lacks system-UID authority, -2 when unsupported, or
        /// -5 when disconnected.
        /// </summary>
        public static int GetCopeMode(int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetCopeMode(ext);
        }

        /// <summary>
        /// Enables or disables Spatial Runtime PTW.
        /// Requires PICO OS 6.2.0 or later. Returns the unmodified native result,
        /// including unsupported, invalid-parameter, and disconnected error codes.
        /// </summary>
        public static int SetSpatialRuntimePtwEnable(bool enable, int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetSpatialRuntimePtwEnable(enable, ext);
        }

        /// <summary>
        /// Gets the Spatial Runtime PTW state.
        /// Requires PICO OS 6.2.0 or later. Returns 1 when enabled, 0 when disabled,
        /// -2 when unsupported, or -5 when disconnected.
        /// </summary>
        public static int GetSpatialRuntimePtwEnable(int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetSpatialRuntimePtwEnable(ext);
        }

        /// <summary>
        /// Sets the enterprise policy state for a control-center shortcut.
        /// Requires PICO OS 6.2.0 or later. Returns the unmodified native result.
        /// </summary>
        public static int SetShortcutState(
            ShortcutKeyEnum key,
            ShortcutStateEnum state,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetShortcutState(key, state, ext);
        }

        /// <summary>
        /// Gets the enterprise policy state for a control-center shortcut.
        /// Requires PICO OS 6.2.0 or later. ENABLED is also the native fallback for
        /// missing properties, permission failures, unsupported devices, invalid
        /// input, and service disconnection; it does not prove a successful query.
        /// </summary>
        public static ShortcutStateEnum GetShortcutState(
            ShortcutKeyEnum key,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetShortcutState(key, ext);
        }

        /// <summary>
        /// Registers a Crown rotation listener.
        /// Requires PICO OS 6.2.0 or later. Events and the optional result callback
        /// are delivered on the Unity main thread. Registering the same callback
        /// instance reuses the same native listener.
        /// </summary>
        public static void RegisterCrownRotateListener(
            Action<CrownRotateEvent> onRotate,
            Action<bool> result = null)
        {
            PXR_EnterprisePlugin.UPxr_RegisterCrownRotateListener(onRotate, result);
        }

        /// <summary>
        /// Unregisters a Crown rotation listener.
        /// Requires the same callback instance used during registration. The raw
        /// sequence value is never rewritten, allowing applications to detect gaps.
        /// </summary>
        public static void UnregisterCrownRotateListener(
            Action<CrownRotateEvent> onRotate,
            Action<bool> result = null)
        {
            PXR_EnterprisePlugin.UPxr_UnregisterCrownRotateListener(onRotate, result);
        }

        /// <summary>
        /// Gets hand-tracking data for collection.
        /// Requires PICO OS 6.3.0 or later. predictionOffsetNs is a relative
        /// prediction offset in nanoseconds, not an absolute timestamp.
        /// Inspect resultCode and status before consuming tracking arrays.
        /// </summary>
        public static HandTrackingResult GetHandTrackingDataForDataCollection(
            HandType handType,
            long predictionOffsetNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetHandTrackingDataForDataCollection(
                handType,
                predictionOffsetNs,
                coordinateType,
                ext);
        }

        /// <summary>
        /// Gets the head pose for collection.
        /// Requires PICO OS 6.3.0 or later. predictTimeNs is an absolute
        /// CLOCK_MONOTONIC timestamp in nanoseconds. Returns null on failure.
        /// </summary>
        public static Pose GetHeadPoseForDataCollection(
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetHeadPoseForDataCollection(
                predictTimeNs,
                coordinateType,
                ext);
        }

        /// <summary>
        /// Gets controller poses for collection.
        /// Requires PICO OS 6.3.0 or later. predictTimeNs is an absolute
        /// CLOCK_MONOTONIC timestamp in nanoseconds. Index 0 is left and index 1
        /// is right; null indicates a query failure.
        /// </summary>
        public static List<Pose> GetControllerPoseForDataCollection(
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetControllerPoseForDataCollection(
                predictTimeNs,
                coordinateType,
                ext);
        }

        /// <summary>
        /// Gets a Swift device pose for collection.
        /// Requires PICO OS 6.3.0 or later. predictTimeNs is an absolute
        /// CLOCK_MONOTONIC timestamp in nanoseconds. Returns null on failure.
        /// </summary>
        public static Pose GetSwiftPoseForDataCollection(
            string swiftSN,
            long predictTimeNs,
            CoordinateType coordinateType,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetSwiftPoseForDataCollection(
                swiftSN,
                predictTimeNs,
                coordinateType,
                ext);
        }

        /// <summary>
        /// Starts the requested calibration page.
        /// Requires PICO OS 6.3.0 or later. A successful result means only that
        /// the page was launched; it does not report calibration completion.
        /// </summary>
        public static int StartCalibration(CalibrationTypeEnum type)
        {
            return PXR_EnterprisePlugin.UPxr_StartCalibration(type);
        }

        /// <summary>
        /// Changes visibility for a running Spatial Container.
        /// Requires PICO OS 6.3.0 or later. Container IDs are runtime identifiers
        /// and must not be persisted across application restarts.
        /// </summary>
        public static int SetSpatialContainerVisibility(
            string containerId,
            bool isVisible,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetSpatialContainerVisibility(
                containerId,
                isVisible,
                ext);
        }

        /// <summary>
        /// Makes all running Spatial Containers invisible.
        /// Requires PICO OS 6.3.0 or later. This can hide the caller's own
        /// container; it does not terminate container processes.
        /// </summary>
        public static int SetAllContainerInVisible(int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetAllContainerInVisible(ext);
        }

        /// <summary>
        /// Gets information for a runtime Spatial Container ID.
        /// Requires PICO OS 6.3.0 or later. Returns null for stale or invalid IDs,
        /// unsupported firmware, service disconnection, or native failures.
        /// </summary>
        public static ContainerInfo GetSpatialContainerInfoById(
            string containerId,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetSpatialContainerInfoById(
                containerId,
                ext);
        }

        /// <summary>
        /// Sets whether TeaTracker data reporting is allowed.
        /// Requires PICO OS 6.3.0 or later. The raw native result is preserved.
        /// Changing the value may show a system-wide notification.
        /// </summary>
        public static int SetTeaTrackerReportData(
            bool reportAllowed,
            int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_SetTeaTrackerReportData(
                reportAllowed,
                ext);
        }

        /// <summary>
        /// Gets the TeaTracker data-reporting state.
        /// Requires PICO OS 6.3.0 or later. Returns 1 when allowed, 0 when
        /// blocked, -2 when unsupported, or -5 when disconnected.
        /// </summary>
        public static int GetTeaTrackerReportData(int ext = 0)
        {
            return PXR_EnterprisePlugin.UPxr_GetTeaTrackerReportData(ext);
        }

        /// <summary>
        /// Sets a controller Home action.
        /// Requires PICO OS 6.3.0 or later. Click supports DEFAULT, GO_TO_HOME,
        /// and DISABLE; double-click supports DEFAULT and DISABLE; long-press
        /// supports RECENTER and DISABLE. Invalid combinations return false.
        /// </summary>
        public static void SetControllerHomeFunction(
            ControllerEnum controller,
            HomeActionTypeEnum actionType,
            ControllerHomeFuncEnum function,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetControllerHomeFunction(
                controller,
                actionType,
                function,
                callback);
        }

        /// <summary>
        /// Gets a controller Home action.
        /// Requires PICO OS 6.3.0 or later. The disconnected fallback is RECENTER
        /// for long-press and DEFAULT for the other actions.
        /// </summary>
        public static ControllerHomeFuncEnum GetControllerHomeFunction(
            ControllerEnum controller,
            HomeActionTypeEnum actionType)
        {
            return PXR_EnterprisePlugin.UPxr_GetControllerHomeFunction(
                controller,
                actionType);
        }

        /// <summary>
        /// Sets a Function-plus-volume-up combo action.
        /// Requires PICO OS 6.3.0 or later. Short press supports screenshot or
        /// disabled; long press supports screen recording or disabled.
        /// </summary>
        public static void SetComboKeyFunction(
            ComboKeyEnum comboKey,
            ComboFuncEnum function,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetComboKeyFunction(
                comboKey,
                function,
                callback);
        }

        /// <summary>
        /// Gets a Function-plus-volume-up combo action.
        /// Requires PICO OS 6.3.0 or later. Disconnected defaults are screenshot
        /// for short press and screen recording for long press.
        /// </summary>
        public static ComboFuncEnum GetComboKeyFunction(ComboKeyEnum comboKey)
        {
            return PXR_EnterprisePlugin.UPxr_GetComboKeyFunction(comboKey);
        }

        /// <summary>
        /// Sets the gesture Home function.
        /// Requires PICO OS 6.3.0 or later. The completion callback is delivered
        /// on the Unity main thread.
        /// </summary>
        public static void SetGestureHomeFunction(
            GestureHomeFuncEnum function,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetGestureHomeFunction(function, callback);
        }

        /// <summary>
        /// Gets the gesture Home function.
        /// Requires PICO OS 6.3.0 or later. DEFAULT is returned when disconnected.
        /// </summary>
        public static GestureHomeFuncEnum GetGestureHomeFunction()
        {
            return PXR_EnterprisePlugin.UPxr_GetGestureHomeFunction();
        }

        /// <summary>
        /// Shows or hides the gesture Home button without changing its function.
        /// Requires PICO OS 6.3.0 or later. S_ON shows and S_OFF hides the button.
        /// </summary>
        public static void SetGestureHomeButtonVisible(
            SwitchEnum visible,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetGestureHomeButtonVisible(visible, callback);
        }

        /// <summary>
        /// Gets gesture Home button visibility.
        /// Requires PICO OS 6.3.0 or later. S_ON is returned when disconnected.
        /// </summary>
        public static SwitchEnum GetGestureHomeButtonVisible()
        {
            return PXR_EnterprisePlugin.UPxr_GetGestureHomeButtonVisible();
        }

        /// <summary>
        /// Sets a Crown key function.
        /// Requires PICO OS 6.3.0 or later. GO_TO_HOME is valid only for a single
        /// click; other actions support DEFAULT or DISABLE.
        /// </summary>
        public static void SetCrownKeyFunction(
            CrownActionTypeEnum actionType,
            CrownFuncEnum function,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetCrownKeyFunction(
                actionType,
                function,
                callback);
        }

        /// <summary>
        /// Gets a Crown key function.
        /// Requires PICO OS 6.3.0 or later. DEFAULT is returned when disconnected.
        /// </summary>
        public static CrownFuncEnum GetCrownKeyFunction(CrownActionTypeEnum actionType)
        {
            return PXR_EnterprisePlugin.UPxr_GetCrownKeyFunction(actionType);
        }

        /// <summary>
        /// Sets a Function key action to DEFAULT or DISABLE.
        /// Requires PICO OS 6.3.0 or later. Other function values are rejected by
        /// the native validity contract.
        /// </summary>
        public static void SetFunctionKeyFunction(
            FunctionKeyActionTypeEnum actionType,
            FunctionKeyFuncEnum function,
            Action<bool> callback)
        {
            PXR_EnterprisePlugin.UPxr_SetFunctionKeyFunction(
                actionType,
                function,
                callback);
        }

        /// <summary>
        /// Gets a Function key action.
        /// Requires PICO OS 6.3.0 or later. DEFAULT is returned when disconnected.
        /// </summary>
        public static FunctionKeyFuncEnum GetFunctionKeyFunction(
            FunctionKeyActionTypeEnum actionType)
        {
            return PXR_EnterprisePlugin.UPxr_GetFunctionKeyFunction(actionType);
        }

        /// <summary>
        /// Registers an input-customization event listener.
        /// Requires PICO OS 6.3.0 or later. Events and the optional result callback
        /// are delivered on the Unity main thread. The AAR restores the native
        /// subscription after reconnect without creating a duplicate managed proxy.
        /// </summary>
        public static void RegisterInputCustomizationEventListener(
            Action<InputCustomizationEvent> onEvent,
            Action<bool> result = null)
        {
            PXR_EnterprisePlugin.UPxr_RegisterInputCustomizationEventListener(
                onEvent,
                result);
        }

        /// <summary>
        /// Unregisters an input-customization event listener.
        /// Requires the same callback instance used during registration. Null,
        /// unknown, already removed, and disconnected callbacks return false.
        /// </summary>
        public static void UnregisterInputCustomizationEventListener(
            Action<InputCustomizationEvent> onEvent,
            Action<bool> result = null)
        {
            PXR_EnterprisePlugin.UPxr_UnregisterInputCustomizationEventListener(
                onEvent,
                result);
        }
    }
}
