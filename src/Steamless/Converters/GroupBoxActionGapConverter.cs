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

namespace Steamless.Converters
{
    using Avalonia;
    using Avalonia.Controls;
    using Avalonia.Controls.Shapes;
    using Avalonia.Data.Converters;
    using Avalonia.Media;
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    /// <summary>
    /// Builds the opacity mask for <see cref="Controls.ActionGroupBox"/>: the group border is kept
    /// everywhere except the top half of the title column and the top half of the action column.
    /// The two side columns stay at full height so the rounded corners survive the cut.
    /// </summary>
    public class GroupBoxActionGapConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values == null || values.Count != 4
                || values[0] is not double headerWidth
                || values[1] is not double actionWidth
                || values[2] is not double borderWidth
                || values[3] is not double borderHeight)
                return AvaloniaProperty.UnsetValue;

            if (borderWidth <= 0 || borderHeight <= 0)
                return null;

            var line = parameter is string text
                && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : 6;

            var grid = new Grid
            {
                Width = borderWidth,
                Height = borderHeight
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition(line, GridUnitType.Pixel));
            grid.ColumnDefinitions.Add(new ColumnDefinition(headerWidth, GridUnitType.Pixel));
            grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(actionWidth, GridUnitType.Pixel));
            grid.ColumnDefinitions.Add(new ColumnDefinition(line, GridUnitType.Pixel));

            grid.RowDefinitions.Add(new RowDefinition(borderHeight / 2, GridUnitType.Pixel));
            grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));

            GroupBoxActionGapConverter.AddBand(grid, 0, 0, 2);
            GroupBoxActionGapConverter.AddBand(grid, 1, 1, 1);
            GroupBoxActionGapConverter.AddBand(grid, 2, 0, 2);
            GroupBoxActionGapConverter.AddBand(grid, 3, 1, 1);
            GroupBoxActionGapConverter.AddBand(grid, 4, 0, 2);

            return new VisualBrush(grid);
        }

        private static void AddBand(Grid grid, int column, int row, int rowSpan)
        {
            var band = new Rectangle
            {
                Fill = Brushes.Black
            };

            Grid.SetColumn(band, column);
            Grid.SetRow(band, row);
            Grid.SetRowSpan(band, rowSpan);
            grid.Children.Add(band);
        }
    }
}
