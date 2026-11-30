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

namespace Steamless.Host
{
    using System;
    using System.Buffers.Binary;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// The payload a second launch sends to the running instance. The format is one count and then
    /// a length plus UTF-8 bytes per argument. The reader caps every value so a local client cannot
    /// make the app allocate an unbounded block.
    /// </summary>
    public static class ActivationPayload
    {
        public const int MaxArguments = 4096;
        public const int MaxArgumentBytes = 32768;
        public const int MaxTotalBytes = 1048576;

        public static void Write(Stream stream, IReadOnlyList<string>? args)
        {
            using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
            writer.Write(args?.Count ?? 0);

            if (args != null)
            {
                foreach (var arg in args)
                {
                    var bytes = Encoding.UTF8.GetBytes(arg);
                    writer.Write(bytes.Length);
                    writer.Write(bytes);
                }
            }

            writer.Flush();
        }

        public static async Task<string[]> ReadAsync(Stream stream, CancellationToken token)
        {
            var header = new byte[4];
            await stream.ReadExactlyAsync(header, token).ConfigureAwait(false);

            var count = BinaryPrimitives.ReadInt32LittleEndian(header);
            if (count <= 0)
                return Array.Empty<string>();
            if (count > MaxArguments)
                throw new InvalidDataException($"Activation count {count} is too large.");

            var args = new string[count];
            var total = 0;

            for (var i = 0; i < count; i++)
            {
                await stream.ReadExactlyAsync(header, token).ConfigureAwait(false);

                var length = BinaryPrimitives.ReadInt32LittleEndian(header);
                if (length < 0 || length > MaxArgumentBytes)
                    throw new InvalidDataException($"Activation argument {i} has an invalid length.");

                total += length;
                if (total > MaxTotalBytes)
                    throw new InvalidDataException("Activation payload is too large.");

                var bytes = new byte[length];
                await stream.ReadExactlyAsync(bytes, token).ConfigureAwait(false);
                args[i] = Encoding.UTF8.GetString(bytes);
            }

            return args;
        }
    }
}
