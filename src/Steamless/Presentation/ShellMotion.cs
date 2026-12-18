#nullable enable

/**
 * Steamless - Copyright (c) 2015 - 2024 atom0s [atom0s@live.com]
 *
 * This work is licensed under the Creative Commons Attribution-NonCommercial-NoDerivatives 4.0 International License.
 * To view a copy of this license, visit http://creativecommons.org/licenses/by-nc-nd/4.0/ or send a letter to
 * Creative Commons, PO Box 1866, Mountain View, CA 94042, USA.
 *
 * By using Steamless, you agree to the above license and its terms.
 *
 *      Attribution - You must give appropriate credit, provide a link to the license and indicate if changes were
 *                    made. You must do so in any reasonable manner, but not in any way that suggests the licensor
 *                    endorses you or your use.
 *
 *   Non-Commercial - You may not use the material (Steamless) for commercial purposes.
 *
 *   No-Derivatives - If you remix, transform, or build upon the material (Steamless), you may not distribute the
 *                    modified material. You are, however, allowed to submit the modified works back to the original
 *                    Steamless project in attempt to have it added to the original project.
 *
 * You may not apply legal terms or technological measures that legally restrict others
 * from doing anything the license permits.
 *
 * No warranties are given.
 */

namespace Steamless.Presentation
{
    using Avalonia.Animation.Easings;
    using System;
    using System.Runtime.InteropServices;

    public static class ShellMotion
    {
        public static bool Enabled => AnimationSetting.Enabled;

        public static readonly TimeSpan Hover = Duration(140);

        public static readonly TimeSpan Fade = Duration(160);

        public static readonly TimeSpan Slow = Duration(220);

        public static readonly TimeSpan Check = Duration(240);

        public static readonly TimeSpan Collapse = Duration(260);

        public static readonly TimeSpan CollapseFade = Duration(180);

        public static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

        public static readonly Easing EaseOut = new CubicEaseOut();

        public static double ChevronAngle(bool open)
        {
            return open ? 180 : 0;
        }

        private static TimeSpan Duration(int milliseconds)
        {
            return Enabled ? TimeSpan.FromMilliseconds(milliseconds) : TimeSpan.Zero;
        }

        private static class AnimationSetting
        {
            public static readonly bool Enabled = Read();

            private const uint GetClientAreaAnimation = 0x1042;

            private static bool Read()
            {
                if (!OperatingSystem.IsWindows())
                    return true;

                var enabled = 1;
                return !SystemParametersInfo(GetClientAreaAnimation, 0, ref enabled, 0) || enabled != 0;
            }

            [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
            private static extern bool SystemParametersInfo(uint action, uint param, ref int value, uint flags);
        }
    }
}
