using System.Runtime.InteropServices;

namespace BundleArchive.Compression;

internal static unsafe partial class Lzma1900
{
    private const string Library = "lzma1900";

    [LibraryImport(Library, EntryPoint = "LzmaCompress")]
    internal static partial int Compress(
        byte* dest,
        ref nuint destLen,
        byte* src,
        nuint srcLen,
        byte* outProps,
        ref nuint outPropsSize,
        int level,
        uint dictSize,
        int lc,
        int lp,
        int pb,
        int fb,
        int numThreads
    );

    [LibraryImport(Library, EntryPoint = "LzmaUncompress")]
    internal static partial int Decompress(
        byte* dest,
        ref nuint destLen,
        byte* src,
        ref nuint srcLen,
        byte* props,
        nuint propsSize
    );

    [LibraryImport(Library, EntryPoint = "UnityLzmaCompress")]
    internal static partial int CompressUnity(
        byte* src,
        nuint srcLen,
        byte* dest,
        ref nuint destLen
    );
}