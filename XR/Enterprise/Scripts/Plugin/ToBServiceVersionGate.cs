using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ByteDance.PICO.Enterprise
{
    /// <summary>
    /// Gates the ToBService v5.7-v5.9 APIs by the device system version reported
    /// by StateGetDeviceInfo(PUI_VERSION). The gate fails closed: when the
    /// version is missing or unparsable the caller must use its existing
    /// fallback instead of invoking the Java bridge.
    /// </summary>
    internal static class ToBServiceVersionGate
    {
        internal const string V57MinimumVersion = "6.1.0";
        internal const string V58MinimumVersion = "6.2.0";
        internal const string V59MinimumVersion = "6.3.0";

        private const float RetryCooldownSeconds = 2f;

        private static readonly object Sync = new object();
        private static readonly Regex VersionPattern = new Regex(
            @"(\d+)\.(\d+)(?:\.(\d+))?",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly HashSet<string> LoggedWarnings = new HashSet<string>();

        private static Version cachedVersion;
        private static bool hasCachedVersion;
        private static float lastReadAttempt = float.NegativeInfinity;

        /// <summary>Test seam for the raw system version string.</summary>
        internal static Func<string> VersionProvider = ReadSystemVersion;

        /// <summary>Test seam for the retry clock.</summary>
        internal static Func<float> TimeProvider = () => Time.realtimeSinceStartup;

        /// <summary>Test seam for the rate-limited warning sink.</summary>
        internal static Action<string> WarningSink = message => Debug.LogWarning(message);

        internal static bool IsSupported(string apiName, string requiredVersion)
        {
            Version required = ParseVersion(requiredVersion);
            Version actual = GetSystemVersion();
            if (required != null && actual != null && actual >= required)
            {
                lock (Sync)
                {
                    AllowedChecks++;
                }

                return true;
            }

            lock (Sync)
            {
                BlockedChecks++;
            }

            WarnOnce(apiName, requiredVersion, actual);
            return false;
        }

        internal static int AllowedChecks { get; private set; }
        internal static int BlockedChecks { get; private set; }

        internal static Version ParseVersion(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            Match match = VersionPattern.Match(raw);
            if (!match.Success)
            {
                return null;
            }

            int major;
            int minor;
            int patch = 0;
            if (!int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out major)
                || !int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out minor))
            {
                return null;
            }

            if (match.Groups[3].Success
                && !int.TryParse(
                    match.Groups[3].Value,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out patch))
            {
                return null;
            }

            return new Version(major, minor, patch);
        }

        internal static void Reset()
        {
            lock (Sync)
            {
                cachedVersion = null;
                hasCachedVersion = false;
                lastReadAttempt = float.NegativeInfinity;
                AllowedChecks = 0;
                BlockedChecks = 0;
                LoggedWarnings.Clear();
            }
        }

        private static Version GetSystemVersion()
        {
            lock (Sync)
            {
                if (hasCachedVersion)
                {
                    return cachedVersion;
                }

                float now = TimeProvider != null ? TimeProvider() : 0f;
                if (now - lastReadAttempt < RetryCooldownSeconds)
                {
                    return null;
                }

                lastReadAttempt = now;
                string raw = VersionProvider != null ? VersionProvider() : null;
                Version parsed = ParseVersion(raw);
                if (parsed != null)
                {
                    cachedVersion = parsed;
                    hasCachedVersion = true;
                }

                return parsed;
            }
        }

        private static void WarnOnce(string apiName, string requiredVersion, Version actual)
        {
            string actualText = actual == null ? "unreadable" : actual.ToString();
            string key = apiName + "@" + requiredVersion + ":" + actualText;
            lock (Sync)
            {
                if (!LoggedWarnings.Add(key))
                {
                    return;
                }
            }

            WarningSink?.Invoke(
                $"ToBService API '{apiName}' requires system version {requiredVersion} " +
                $"or later; detected {actualText}. The call was blocked.");
        }

        private static string ReadSystemVersion()
        {
            try
            {
                return PXR_EnterprisePlugin.UPxr_StateGetDeviceInfo(
                    SystemInfoEnum.PUI_VERSION,
                    0);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
