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

namespace Steamless.Controls
{
    using Avalonia;
    using Avalonia.Controls;
    using Avalonia.Controls.Primitives;
    using Avalonia.Input;
    using Avalonia.Interactivity;
    using Avalonia.VisualTree;

    /// <summary>
    /// Keeps a scroll bar expanded while its thumb is dragged, so the bar does not shrink when
    /// the pointer leaves it mid-drag.
    /// </summary>
    public sealed class ScrollBarDragPin
    {
        private ScrollBar? m_Pinned;

        private ScrollBarDragPin()
        {
        }

        public static void Attach(Control root)
        {
            var pin = new ScrollBarDragPin();
            root.AddHandler(InputElement.PointerPressedEvent, pin.OnPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
            root.AddHandler(InputElement.PointerReleasedEvent, pin.OnReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
            root.AddHandler(InputElement.PointerCaptureLostEvent, pin.OnCaptureLost, RoutingStrategies.Bubble, handledEventsToo: true);
        }

        private void OnPressed(object? sender, PointerPressedEventArgs e)
        {
            if ((e.Source as Visual)?.FindAncestorOfType<Thumb>(true) is not { } thumb)
                return;

            var bar = thumb.FindAncestorOfType<ScrollBar>(true);
            if (bar == null || bar == this.m_Pinned)
                return;

            this.Release();
            this.m_Pinned = bar;
            bar.SetValue(ScrollBar.AllowAutoHideProperty, true);
        }

        private void OnReleased(object? sender, PointerReleasedEventArgs e)
        {
            this.Release();
        }

        private void OnCaptureLost(object? sender, PointerCaptureLostEventArgs e)
        {
            this.Release();
        }

        private void Release()
        {
            if (this.m_Pinned is { } bar)
            {
                bar.ClearValue(ScrollBar.AllowAutoHideProperty);
                this.m_Pinned = null;
            }
        }
    }
}
