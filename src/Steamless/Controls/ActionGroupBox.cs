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
    using Avalonia.Controls.Templates;

    /// <summary>
    /// A group box with one more slot on the header line, opposite the title. The action gets its
    /// own gap in the border, so a button can sit on the line without painting over it.
    /// </summary>
    public class ActionGroupBox : GroupBox
    {
        public static readonly StyledProperty<object?> ActionProperty =
            AvaloniaProperty.Register<ActionGroupBox, object?>(nameof(Action));

        public static readonly StyledProperty<IDataTemplate?> ActionTemplateProperty =
            AvaloniaProperty.Register<ActionGroupBox, IDataTemplate?>(nameof(ActionTemplate));

        /// <summary>The control shown at the right end of the header line.</summary>
        public object? Action
        {
            get => this.GetValue(ActionProperty);
            set => this.SetValue(ActionProperty, value);
        }

        public IDataTemplate? ActionTemplate
        {
            get => this.GetValue(ActionTemplateProperty);
            set => this.SetValue(ActionTemplateProperty, value);
        }
    }
}
