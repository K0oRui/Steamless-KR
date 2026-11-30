namespace Steamless.Tests
{
    using Steamless.Host.Model;
    using System;
    using System.IO;

    internal static class InputQueueTests
    {
        public static void AddsAndDedupesTheSamePath()
        {
            var queue = new InputQueue();

            Assert.True(queue.Add(@"C:\Games\A.exe", false), "first add");
            Assert.False(queue.Add(@"C:\Games\A.exe", false), "duplicate add");
            Assert.Equal(1, queue.Count, "one item");
        }

        public static void AddsDifferentPaths()
        {
            var queue = new InputQueue();

            queue.Add(@"C:\Games\A.exe", false);
            queue.Add(@"C:\Games\B.exe", false);

            Assert.Equal(2, queue.Count, "two items");
            Assert.True(queue.IsMulti, "multi");
        }

        public static void LabelsSingleFileFolderAndMixed()
        {
            var queue = new InputQueue();

            Assert.Equal("Unpack File", queue.Label, "empty label");

            queue.Add(@"C:\Games\A.exe", false);
            Assert.Equal("Unpack File", queue.Label, "single file");

            queue.Clear();
            queue.Add(@"C:\Games", true);
            Assert.Equal("Unpack Folder", queue.Label, "single folder");

            queue.Add(@"C:\Games\A.exe", false);
            Assert.Equal("Unpack 2 Items", queue.Label, "mixed");

            queue.Clear();
            queue.Add(@"C:\Games\A.exe", false);
            queue.Add(@"C:\Games\B.exe", false);
            Assert.Equal("Unpack 2 Files", queue.Label, "files only");
        }

        public static void ClearEmptiesTheQueue()
        {
            var queue = new InputQueue();

            queue.Add(@"C:\Games\A.exe", false);
            queue.Add(@"C:\Games", true);
            queue.Clear();

            Assert.Equal(0, queue.Count, "empty count");
            Assert.False(queue.IsMulti, "not multi");
        }

        public static void RemoveDropsOneItem()
        {
            var queue = new InputQueue();

            queue.Add(@"C:\Games\A.exe", false);
            queue.Add(@"C:\Games\B.exe", false);
            queue.Remove(queue.Items[0]);

            Assert.Equal(1, queue.Count, "one left");
            Assert.Equal(@"C:\Games\B.exe", queue.Items[0].Path, "the other item");
        }

        public static void AddRangeSkipsBlankPaths()
        {
            var queue = new InputQueue();

            queue.AddRange(new[] { ("", false), ("   ", true), (@"C:\Games\A.exe", false) });

            Assert.Equal(1, queue.Count, "blank paths skipped");
        }

        public static void NormalizesATrailingSeparator()
        {
            var queue = new InputQueue();
            var folder = Path.Combine("games");

            queue.Add(folder, true);
            queue.Add(folder + Path.DirectorySeparatorChar, true);

            Assert.Equal(1, queue.Count, "one folder");
        }
    }
}
