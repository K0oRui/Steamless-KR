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
    using Avalonia.Interactivity;
    using System;

    /// <summary>
    /// The two-item picker used by the field's Browse and the card's Add. The owner is the
    /// button that opened the flyout, so one control can close the right flyout before it
    /// starts the OS dialog.
    /// </summary>
    public partial class InputPicker : UserControl
    {
        public static readonly StyledProperty<Control?> OwnerProperty =
            AvaloniaProperty.Register<InputPicker, Control?>(nameof(Owner));

        public InputPicker()
        {
            this.InitializeComponent();
        }

        public Control? Owner
        {
            get => this.GetValue(OwnerProperty);
            set => this.SetValue(OwnerProperty, value);
        }

        public event EventHandler? FileRequested;

        public event EventHandler? FolderRequested;

        private void File_Click(object? sender, RoutedEventArgs e)
        {
            this.FileRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Folder_Click(object? sender, RoutedEventArgs e)
        {
            this.FolderRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
