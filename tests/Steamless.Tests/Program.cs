namespace Steamless.Tests
{
    using System;
    using System.Collections.Generic;

    internal static class Program
    {
        private static int Main()
        {
            var checks = new (string Name, Action Body)[]
            {
                ("PE reader loads PE32 and PE32+", PeImageTests.LoadsBothFlavours),
                ("PE reader rejects broken layouts", PeImageTests.RejectsBrokenFiles),
                ("PE reader accepts a bodyless section at offset zero", PeImageTests.AcceptsBodylessSectionAtOffsetZero),
                ("PE writer keeps a bodyless last section out of the overlay", PeImageTests.SaveTreatsABodylessLastSectionAsTheEndOfTheSections),
                ("PE writer repairs the import and certificate entries", PeImageTests.RepairsHeaderPointersAfterSectionRemoval),
                ("PE writer reproduces the file it read", PeImageTests.SaveReproducesTheFile),
                ("PE writer replaces one section body", PeImageTests.SaveReplacesOneSection),
                ("PE writer computes and clears the checksum", PeImageTests.SaveComputesAndClearsTheChecksum),
                ("PE writer checksums a file larger than one read", PeImageTests.SaveChecksumsAFileLargerThanOneRead),
                ("PE writer drops a removed section", PeImageTests.SaveDropsARemovedSection),
                ("Detection report keys stay stable", DetectionReportTests.TheKeysStayStable),
                ("Image size covers a last section with no virtual size", PeImageTests.ImageSizeCoversALastSectionWithNoVirtualSize),
                ("A .bind with sections after it is kept", PeImageTests.BindIsKeptWhenSectionsFollowIt),
                ("PE writer pads a realigned section that ends the file", PeImageTests.SaveHandlesARealignedSectionAtTheEndOfTheFile),
                ("PE section edits need an explicit replace", PeImageTests.AChangedBodyReachesTheFileOnlyAfterReplace),
                ("A read after a replace returns the replacement", PeImageTests.AReadAfterReplaceReturnsTheReplacement),
                ("PE writer rejects a foreign or oversized body", PeImageTests.ReplaceSectionRejectsAForeignOrOversizedBody),
                ("Pattern scan handles wildcards", PeHelpersTests.FindPatternHandlesWildcards),
                ("The default claim looks for the bind prologue", StubUnpackerTests.TheDefaultClaimLooksForThePrologue),
                ("The default claim rejects 64-bit files", StubUnpackerTests.TheDefaultClaimRejects64BitFiles),
                ("SecuROM stops the unpack only when it wraps the stub", StubUnpackerTests.SecuRomStopsTheUnpackOnlyOnTopOfTheStub),
                ("A WinLicense wrapper stops the unpack", StubUnpackerTests.AWinLicenseWrapperStopsTheUnpack),
                ("A header window outside the file is rejected", StubUnpackerTests.AHeaderWindowOutsideTheFileIsRejected),
                ("The header magic sits before the entry point", StubUnpackerTests.TheHeaderMagicSitsBeforeTheEntryPoint),
                ("A 2.0 header sets the code-section bit when encrypted", StubDrmFlagsTests.A20HeaderSetsTheBitWhenEncrypted),
                ("A 2.1 header clears the code-section bit when encrypted", StubDrmFlagsTests.A21HeaderClearsTheBitWhenEncrypted),
                ("Range check rejects bad ranges", PeHelpersTests.IsValidRangeRejectsNegativeAndOverflowingRanges),
                ("The 2.1 disassembly reader takes the key from the lea and the IV from the add", Stub21OffsetsTests.TheDisassemblyReaderTakesTheKeyFromTheLeaAndTheIvFromTheAdd),
                ("Rolling XOR decrypts with a given key", StubCryptoTests.XorDecryptsWithAGivenKey),
                ("Rolling XOR uses the first word as its key", StubCryptoTests.XorUsesTheFirstWordWhenNoKeyIsGiven),
                ("Code section AES restores the stolen block", AesHelperTests.DecryptRestoresTheStolenBlockAndChunkedInput),
                ("Code section AES rejects a partial block", AesHelperTests.DecryptRejectsAMisalignedSource),
                ("Code section decrypt puts the stolen block back in front", CodeSectionDecryptorTests.DecryptsTheSection),
                ("The 2.1 decrypt leaves the bytes after the encrypted data alone", CodeSectionDecryptorTests.TheV21FlowKeepsTheBytesAfterTheEncryptedData),
                ("The full import table is chosen over an outdated one", OriginalImportTableTests.TheFullTableIsChosenOverAnOutdatedOne),
                (".bind is kept when the original import table is missing", OriginalImportTableTests.BindIsKeptWhenTheOriginalTableIsMissing),
                ("The 3.x flow accepts a code section without data", CodeSectionDecryptorTests.TheV3FlowAcceptsACodeSectionWithoutData),
                ("The 3.x flow reports a missing code section", CodeSectionDecryptorTests.TheV3FlowReportsAMissingCodeSection),
                ("Folder input finds upper-case executables", UnpackSessionTests.FolderInputFindsUpperCaseExecutables),
                ("The output keeps the input extension", UnpackSessionTests.TheOutputKeepsTheInputExtension),
                ("Run report counts every outcome", UnpackSessionTests.ReportCountsEveryOutcome),
                ("Session runs the plugin that claims", UnpackSessionPluginTests.AutomaticModeRunsThePluginThatClaims),
                ("Session skips a plugin that does not claim", UnpackSessionPluginTests.AutomaticModeSkipsAPluginThatDoesNotClaim),
                ("Session reports a claim that fails", UnpackSessionPluginTests.AutomaticModeReportsAClaimThatFails),
                ("Session hands the next plugin a clean file", UnpackSessionPluginTests.AFailedClaimLeavesTheNextPluginACleanFile),
                ("Session contains a claim that throws", UnpackSessionPluginTests.AutomaticModeContainsAPluginThatThrowsOnClaim),
                ("An errored claim lets the next plugin try", UnpackSessionPluginTests.AnErroredClaimLetsTheNextPluginTry),
                ("Session contains an unpack that throws", UnpackSessionPluginTests.AutomaticModeContainsAPluginThatThrowsOnProcess),
                ("Session runs only the chosen plugin", UnpackSessionPluginTests.ExplicitSelectionRunsOnlyTheChosenPlugin),
                ("Picker lists every variant of a plugin", UnpackSessionPluginTests.PickerListsEveryVariantOfAPlugin),
                ("An explicit variant rejects another layout", UnpackSessionPluginTests.ExplicitVariantRejectsAnotherVariant),
                ("An explicit variant runs its own layout", UnpackSessionPluginTests.ExplicitVariantRunsTheMatchingFile),
                ("Session stops on cancellation", UnpackSessionPluginTests.CancellationStopsTheRun),
                ("Session disposes its plugins", UnpackSessionPluginTests.DisposeDisposesEveryPlugin),
                ("Session rejects a run after dispose", UnpackSessionPluginTests.RunAfterDisposeThrows),
                ("Detection lists the claiming plugins", UnpackSessionPluginTests.DetectListsTheClaimingPlugins),
                ("Detection uses the plugin variant name", UnpackSessionPluginTests.DetectionUsesThePluginsVariantName),
                ("Detection marks an empty bind section", UnpackSessionPluginTests.DetectMarksAnEmptyBindSection),
                ("Input queue dedupes a path", InputQueueTests.AddsAndDedupesTheSamePath),
                ("Input queue counts different paths", InputQueueTests.AddsDifferentPaths),
                ("Input queue labels file, folder and mix", InputQueueTests.LabelsSingleFileFolderAndMixed),
                ("Input queue clears", InputQueueTests.ClearEmptiesTheQueue),
                ("Input queue removes one item", InputQueueTests.RemoveDropsOneItem),
                ("Input queue skips blank paths", InputQueueTests.AddRangeSkipsBlankPaths),
                ("Input queue normalizes a trailing separator", InputQueueTests.NormalizesATrailingSeparator),
                ("Input item shows its name and folder", InputItemTests.AFileShowsItsNameAndFolder),
                ("Input item drops a trailing separator", InputItemTests.AFolderWithATrailingSeparatorDropsIt),
                ("Input item keeps a relative path", InputItemTests.ARelativePathHasNoFolder),
                ("Input item keeps a root path", InputItemTests.ARootKeepsItsPath),
                ("Input item keeps a UNC path", InputItemTests.AUncPathKeepsTheServerAndShare),
                ("Input item stores the folder flag", InputItemTests.TheFolderFlagIsStored),
                ("Launch inputs keep existing paths", LaunchInputsTests.KeepsOnlyExistingPaths),
                ("Launch inputs skip blanks and switches", LaunchInputsTests.SkipsNullAndBlank),
                ("Activation payload round-trips", ActivationPayloadTests.RoundTripsArguments),
                ("Activation payload writes empty", ActivationPayloadTests.WritesAnEmptyPayload),
                ("Activation payload rejects a large count", ActivationPayloadTests.RejectsAnOversizeCount),
                ("Activation payload rejects a large argument", ActivationPayloadTests.RejectsAnOversizeArgument),
                ("Activation payload rejects a short read", ActivationPayloadTests.RejectsATruncatedPayload),
                ("Run returns the report", SessionRunTests.ARunReturnsItsReport),
                ("Cancelling a run stops it", SessionRunTests.CancellingARunStopsIt),
                ("Run starts only once", SessionRunTests.ARunStartsOnce),
                ("A run returns its report", UnpackRunnerTests.ARunReturnsItsReport),
                ("A multi-file run ends with one total", UnpackRunnerTests.AMultiFileRunEndsWithOneTotal),
                ("A cancelled run is logged and released", UnpackRunnerTests.ACancelledRunIsLogged),
                ("A run on a disposed session is contained", UnpackRunnerTests.ARunOnADisposedSessionIsContained),
                ("A second run is refused while one is in flight", UnpackRunnerTests.ASecondRunIsRefusedWhileOneIsInFlight),
                ("Log feed hides debug lines until verbose", LogFeedTests.DebugLinesAreHiddenUntilVerbose),
                ("Log line names its source", LogFeedTests.ALineNamesItsSource),
                ("Log feed keeps an empty line empty", LogFeedTests.AnEmptyMessageKeepsAnEmptyLine),
                ("Log feed drops its oldest fifth", LogFeedTests.ACapacityDropsTheOldestFifth),
                ("Log feed without a capacity keeps everything", LogFeedTests.AnUnboundedFeedKeepsEveryEntry),
                ("Clearing the log feed empties it", LogFeedTests.ClearEmptiesTheFeed),
                ("Disposing the log feed stops it", LogFeedTests.DisposeStopsTheFeed),
                ("Log list follows the feed", LogLinesTests.AListFollowsTheFeed),
                ("Log list batches a burst", LogLinesTests.AListBatchesQueuedChanges),
                ("Log list drops what the feed dropped", LogLinesTests.AListDropsTheEntriesTheFeedDropped),
                ("Log list clears with the feed", LogLinesTests.AListClearsWithTheFeed),
                ("Log list waits for the host thread", LogLinesTests.AListWaitsForTheHostThread),
                ("Log list drops a queued change after dispose", LogLinesTests.DisposeDropsAQueuedChange),
            };

            var failures = new List<string>();

            foreach (var check in checks)
            {
                try
                {
                    check.Body();
                    Console.WriteLine($"  pass  {check.Name}");
                }
                catch (Exception ex)
                {
                    failures.Add(check.Name);
                    Console.WriteLine($"  FAIL  {check.Name}");
                    Console.WriteLine($"        {ex.Message}");
                }
            }

            Console.WriteLine();
            Console.WriteLine(failures.Count == 0
                ? $"{checks.Length} checks passed."
                : $"{failures.Count} of {checks.Length} checks failed.");

            return failures.Count == 0 ? 0 : 1;
        }
    }
}
