using System;
using System.Collections.Generic;
using UnityEditor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEditor.XR.Management;
using UnityEngine;

namespace ByteDance.PICO.XR.Editor
{
    /// <summary>Editor-only telemetry. No package installation or project mutation is performed here.</summary>
    [InitializeOnLoad]
    internal static class PXR_EditorAnalytics
    {
        internal const string PicoXR = "pico_xr";
        internal const string UnityOpenXR = "unity_openxr";
        internal const string PicoSpatial = "pico_spatial";
        internal const string None = "none";
        private const string SessionKey = "PICO.XR.Analytics.Session";
        private const string StartedKey = "PICO.XR.Analytics.Started";
        private const string ModeKey = "PICO.XR.Analytics.Mode";
        private const string StateKey = "PICO.XR.Analytics.PackageState";
        private const double SettleSeconds = 1.0;
        private static double nextCheck;
        private static double stableSince;
        private static string candidate;
        private static bool domainReported;
        // Injectable transport lets editor tests verify lifecycle behavior without sending telemetry.
        internal static Func<string, Dictionary<string, string>, bool> SendEvent = PXR_AppLog.TrySendEvent;

        internal readonly struct Snapshot
        {
            internal Snapshot(string mode, string source, string packageState)
            {
                Mode = mode;
                Source = source;
                PackageState = packageState;
            }

            internal string Mode { get; }
            internal string Source { get; }
            internal string PackageState { get; }
            internal string Signature => Mode + ":" + PackageState;
        }

        static PXR_EditorAnalytics()
        {
#if UNITY_EDITOR_WIN || UNITY_EDITOR_OSX
            if (!Application.isBatchMode)
            {
                // SessionState survives domain reloads, but is cleared when the Editor process exits.
                GetSessionId();
                EditorApplication.update += Update;
            }
#endif
        }

        internal static string GetSessionId()
        {
            string id = SessionState.GetString(SessionKey, string.Empty);
            if (string.IsNullOrEmpty(id))
            {
                id = Guid.NewGuid().ToString();
                SessionState.SetString(SessionKey, id);
            }
            return id;
        }

        private static string ManualModeKey => "PICO.XR.Analytics.ManualMode." + Hash128.Compute(Application.dataPath);

        /// <summary>Called by explicit mode controls, not by automatic symbol synchronization.</summary>
        internal static void MarkManualMode(string mode)
        {
            EditorPrefs.SetString(ManualModeKey, mode);
            // Restart settling so a series of loader/package mutations is reported only once.
            candidate = null;
        }

        internal static Snapshot DetectSnapshot()
        {
            var settings = PXR_Settings.GetSettings();
            bool spatialSelected = settings != null && settings.appMode == PXR_Settings.AppMode.Spatial;
            bool picoLoader = false;
            bool openXRLoader = false;
            var general = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            if (general != null && general.AssignedSettings != null)
            {
                // These modes share a loader list. Use the first configured supported loader,
                // not compilation symbols or the mere presence of an installed package.
                foreach (var loader in general.AssignedSettings.activeLoaders)
                {
                    if (loader == null)
                    {
                        continue;
                    }
                    string type = loader.GetType().FullName;
                    if (type == "ByteDance.PICO.XR.PXR_Loader")
                    {
                        picoLoader = true;
                        break;
                    }
                    if (type == "UnityEngine.XR.OpenXR.OpenXRLoader")
                    {
                        openXRLoader = true;
                        break;
                    }
                }
            }

            var packages = PackageInfo.GetAllRegisteredPackages();
            bool picoLoaded = HasPackage(packages, "com.bytedance.pico.xr");
            bool openXRLoaded = HasPackage(packages, "com.unity.xr.openxr");
            bool spatialLoaded = HasPackage(packages, "com.bytedance.pico.spatialadapter");
            string mode = ResolveMode(picoLoader, openXRLoader, spatialSelected);
            string state = ResolvePackageState(mode, picoLoader, openXRLoader, picoLoaded, openXRLoaded, spatialLoaded);
            string manualMode = EditorPrefs.GetString(ManualModeKey, string.Empty);
            return new Snapshot(mode, manualMode == mode ? "manual" : "auto_detect", state);
        }

        private static bool HasPackage(PackageInfo[] packages, string name)
        {
            if (packages == null)
            {
                return false;
            }
            foreach (var package in packages)
            {
                if (package != null && package.name == name)
                {
                    return true;
                }
            }
            return false;
        }

        internal static string ResolveMode(bool picoLoader, bool openXRLoader, bool spatialSelected)
        {
            if (openXRLoader)
            {
                return UnityOpenXR;
            }
            if (spatialSelected)
            {
                // Preserve selected Spatial mode with inactive state when its dependency is missing.
                return PicoSpatial;
            }
            return picoLoader ? PicoXR : None;
        }

        internal static string ResolvePackageState(string mode, bool picoLoader, bool openXRLoader,
            bool picoLoaded, bool openXRLoaded, bool spatialLoaded)
        {
            bool active = mode == PicoXR ? picoLoader && picoLoaded
                : mode == UnityOpenXR ? openXRLoader && openXRLoaded
                : mode == PicoSpatial && picoLoader && picoLoaded && spatialLoaded;
            return active ? "active" : "inactive";
        }

        internal static string GetTriggerReason(bool started, bool reportedInDomain, string previousMode,
            string previousState, Snapshot current)
        {
            if (!started)
            {
                return "startup";
            }
            if (previousMode != current.Mode)
            {
                return "mode_switch";
            }
            if (!reportedInDomain || previousState != current.PackageState)
            {
                return "module_reload";
            }
            return null;
        }

        private static void Update()
        {
            double now = EditorApplication.timeSinceStartup;
            if (now < nextCheck || EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }
            nextCheck = now + SettleSeconds;

            try
            {
                Snapshot current = DetectSnapshot();
                if (candidate != current.Signature)
                {
                    candidate = current.Signature;
                    stableSince = now;
                    return;
                }
                if (now - stableSince < SettleSeconds)
                {
                    return;
                }

                if (!ProcessSnapshot(current, PXR_AppLog.IsDataCollectionEnabled()))
                {
                    // A missing native backend should not flood the editor with retries.
                    nextCheck = now + 30.0;
                }
            }
            catch (Exception)
            {
                nextCheck = now + 30.0;
            }
        }

        internal static bool ProcessSnapshot(Snapshot current, bool collectionEnabled)
        {
            string previousMode = SessionState.GetString(ModeKey, string.Empty);
            string previousState = SessionState.GetString(StateKey, string.Empty);
            bool started = SessionState.GetBool(StartedKey, false);
            if (!collectionEnabled)
            {
                // Follow configuration locally while opted out; never replay private transitions.
                SessionState.SetString(ModeKey, current.Mode);
                SessionState.SetString(StateKey, current.PackageState);
                domainReported = false;
                return true;
            }

            string reason = GetTriggerReason(started, domainReported, previousMode, previousState, current);
            if (reason == null)
            {
                return true;
            }
            // Mode transitions belong to the session event; the web-hosted project_config_update
            // is left untouched because the editor has no business_type or device_set values.
            if (!SendEvent(PXR_AppLog.strSessionStart, BuildSessionProperties(current, reason, previousMode)))
            {
                return false;
            }
            SessionState.SetBool(StartedKey, true);
            SessionState.SetString(ModeKey, current.Mode);
            SessionState.SetString(StateKey, current.PackageState);
            domainReported = true;
            return true;
        }

        internal static Dictionary<string, string> BuildSessionProperties(Snapshot current, string reason,
            string previousMode)
        {
            var properties = new Dictionary<string, string>
            {
                ["xr_mode"] = current.Mode,
                ["xr_mode_source"] = current.Source,
                ["xr_package_state"] = current.PackageState,
                ["session_id"] = GetSessionId(),
                ["trigger_reason"] = reason,
                ["sdk_version"] = PXR_Plugin.System.UPxr_GetSDKVersion(),
                ["unity_editor_version"] = Application.unityVersion
            };
            // Only a real migration carries the previous mode; first configuration is excluded.
            if (reason == "mode_switch" && !string.IsNullOrEmpty(previousMode) && previousMode != None)
            {
                properties["xr_mode_prev"] = previousMode;
            }
            return properties;
        }

        internal static Dictionary<string, string> GetPanelProperties(string panel, string page)
        {
            Snapshot current = DetectSnapshot();
            var properties = new Dictionary<string, string>
            {
                ["panel"] = panel == "xr" || panel == "spatial" || panel == "trae" ? panel : "xr",
                ["page"] = page == "portal" || page == "building_blocks" || page == "project_validation" ? page : "other",
                ["xr_mode"] = current.Mode,
                ["session_id"] = GetSessionId()
            };
            return properties;
        }

    }
}
