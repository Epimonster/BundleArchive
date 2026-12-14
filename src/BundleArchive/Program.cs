using System.Text;
using BundleArchive.Compression;

unsafe
{
    byte[] input = Encoding.UTF8.GetBytes(
        string.Concat(Enumerable.Repeat("Hello LZMA!", 1000))
    );

    byte[] output = new byte[input.Length + 4096];
    byte[] properties = new byte[5];

    nuint outputSize = (nuint)output.Length;
    nuint propertiesSize = 5;

    fixed (byte* src = input,
                 dst = output,
                 props = properties)
    {
        int result = Lzma1900.Compress(
            dst,
            ref outputSize,
            src,
            (nuint)input.Length,
            props,
            ref propertiesSize,
            5,          // Level
            1 << 23,    // Dictionary size
            3,          // lc
            0,          // lp
            2,          // pb
            32,         // Fast bytes
            2           // Threads
        );

        Console.WriteLine($"Result: {result}");
    }

    Console.WriteLine($"Original size: {input.Length}");
    Console.WriteLine($"Compressed size: {outputSize}");
    Console.WriteLine($"Properties: {Convert.ToHexString(properties)}");
}