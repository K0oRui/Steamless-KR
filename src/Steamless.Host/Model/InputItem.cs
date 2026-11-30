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

namespace Steamless.Host.Model
{
    using System;
    using System.IO;

    /// <summary>
    /// One path queued for a run, plus the pieces the input card shows.
    /// </summary>
    public sealed class InputItem
    {
        public InputItem(string path, bool isFolder)
        {
            this.Path = path;
            this.IsFolder = isFolder;

            var trimmed = path.TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
            var name = System.IO.Path.GetFileName(trimmed);

            this.Name = string.IsNullOrEmpty(name) ? path : name;
            this.Folder = InputItem.ParentOf(trimmed);
        }

        /// <summary>The path as given, which is what a run is handed.</summary>
        public string Path { get; }

        /// <summary>The last segment of the path, shown as the row title.</summary>
        public string Name { get; }

        /// <summary>The directory the path sits in, shown muted next to the name.</summary>
        public string Folder { get; }

        /// <summary>Whether the path is a directory.</summary>
        public bool IsFolder { get; }

        private static string ParentOf(string trimmed)
        {
            try
            {
                return System.IO.Path.GetDirectoryName(trimmed) ?? string.Empty;
            }
            catch (ArgumentException)
            {
                return string.Empty;
            }
        }
    }
}
