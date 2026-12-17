using System.Diagnostics;
using System.Security.Cryptography;
using NativeLzma = BundleArchive.Compression.Lzma1900;

const string inputPath = "workspace/input/block_0000.bin";
const string originalPath = "workspace/input/block_0000.lzma";
const string outputPath = "workspace/output/native.lzma";

byte[] input = File.ReadAllBytes(inputPath);
byte[] original = File.ReadAllBytes(originalPath);

byte[] output = new byte[
    input.Length + input.Length / 3 + 65536
];

nuint outputSize = (nuint)output.Length;

Console.WriteLine("LZMA SDK 19.00 - Native Encoder");
Console.WriteLine("--------------------------------");
Console.WriteLine($"Input size:     {input.Length:N0}");
Console.WriteLine($"Original size:  {original.Length:N0}");

var timer = Stopwatch.StartNew();

unsafe
{
    fixed (byte* src = input)
    fixed (byte* dest = output)
    {
        int result = NativeLzma.CompressUnity(
            src,
            (nuint)input.Length,
            dest,
            ref outputSize
        );

        if (result != 0)
            throw new Exception($"LZMA error: {result}");
    }
}

timer.Stop();

Array.Resize(ref output, (int)outputSize);

Directory.CreateDirectory("workspace/output");
File.WriteAllBytes(outputPath, output);

Console.WriteLine($"Native size:    {output.Length:N0}");
Console.WriteLine($"Elapsed:        {timer.Elapsed.TotalSeconds:F3}s");

Console.WriteLine();
Console.WriteLine($"Original SHA256: {Convert.ToHexString(SHA256.HashData(original))}");
Console.WriteLine($"Native SHA256:   {Convert.ToHexString(SHA256.HashData(output))}");

Console.WriteLine();
Console.WriteLine($"BYTE PERFECT: {original.AsSpan().SequenceEqual(output)}");
