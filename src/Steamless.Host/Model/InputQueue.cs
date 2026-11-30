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
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using System.ComponentModel;
    using System.IO;

    /// <summary>
    /// The paths queued for a run, in the order they were added.
    /// </summary>
    public sealed class InputQueue
    {
        private static readonly StringComparer KeyComparer = OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

        private readonly BulkObservableCollection<InputItem> m_Items = new BulkObservableCollection<InputItem>();
        private readonly HashSet<string> m_Keys = new HashSet<string>(InputQueue.KeyComparer);
        private int m_FolderCount;

        public InputQueue()
        {
            this.Items = new ReadOnlyObservableCollection<InputItem>(this.m_Items);
        }

        public ReadOnlyObservableCollection<InputItem> Items { get; }

        public int Count => this.m_Items.Count;

        public bool IsMulti => this.m_Items.Count > 1;

        public string CountText => $"{this.m_Items.Count} items selected";

        public string Label
        {
            get
            {
                var count = this.m_Items.Count;

                if (count == 0)
                    return "Unpack File";

                if (count == 1)
                    return this.m_Items[0].IsFolder ? "Unpack Folder" : "Unpack File";

                return this.m_FolderCount > 0 ? $"Unpack {count} Items" : $"Unpack {count} Files";
            }
        }

        public bool Add(string path, bool isFolder)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            var key = InputQueue.KeyFor(path);
            if (!this.m_Keys.Add(key))
                return false;

            this.m_Items.Add(new InputItem(path, isFolder));

            if (isFolder)
                this.m_FolderCount++;

            return true;
        }

        public int AddRange(IEnumerable<(string Path, bool IsFolder)> paths)
        {
            if (paths == null)
                return 0;

            var added = new List<InputItem>();

            foreach (var (path, isFolder) in paths)
            {
                if (string.IsNullOrWhiteSpace(path))
                    continue;

                var key = InputQueue.KeyFor(path);
                if (!this.m_Keys.Add(key))
                    continue;

                added.Add(new InputItem(path, isFolder));

                if (isFolder)
                    this.m_FolderCount++;
            }

            if (added.Count > 0)
                this.m_Items.AddRange(added);

            return added.Count;
        }

        public void ReplaceSingle(InputItem item)
        {
            if (item == null)
                return;

            if (this.m_Items.Count == 1)
            {
                var old = this.m_Items[0];
                this.m_Keys.Remove(InputQueue.KeyFor(old.Path));

                if (old.IsFolder)
                    this.m_FolderCount--;

                this.m_Items[0] = item;
            }
            else
            {
                this.m_Keys.Clear();
                this.m_FolderCount = 0;
                this.m_Items.Clear();
                this.m_Items.Add(item);
            }

            this.m_Keys.Add(InputQueue.KeyFor(item.Path));

            if (item.IsFolder)
                this.m_FolderCount++;
        }

        public void Remove(InputItem item)
        {
            if (item == null || !this.m_Items.Remove(item))
                return;

            this.m_Keys.Remove(InputQueue.KeyFor(item.Path));

            if (item.IsFolder)
                this.m_FolderCount--;
        }

        public void Clear()
        {
            this.m_Keys.Clear();
            this.m_FolderCount = 0;
            this.m_Items.Clear();
        }

        private static string KeyFor(string path)
        {
            try
            {
                return System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(path));
            }
            catch (Exception)
            {
                return path;
            }
        }

        private sealed class BulkObservableCollection<T> : ObservableCollection<T>
        {
            private bool m_Bulk;

            public void AddRange(IEnumerable<T> items)
            {
                this.m_Bulk = true;

                try
                {
                    foreach (var item in items)
                        this.Add(item);
                }
                finally
                {
                    this.m_Bulk = false;
                }

                this.OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.Count)));
                this.OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
                this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            }

            protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
            {
                if (!this.m_Bulk)
                    base.OnCollectionChanged(e);
            }

            protected override void OnPropertyChanged(PropertyChangedEventArgs e)
            {
                if (!this.m_Bulk)
                    base.OnPropertyChanged(e);
            }
        }
    }
}
