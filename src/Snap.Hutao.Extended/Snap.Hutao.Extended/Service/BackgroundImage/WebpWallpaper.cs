// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using PhotoSauce.MagicScaler;
using PhotoSauce.MagicScaler.Transforms;
using PhotoSauce.NativeCodecs.Libwebp;
using System.IO;

namespace Snap.Hutao.Extended.Service.BackgroundImage;

internal sealed record WebpWallpaper(int Width, int Height, byte[] PremultipliedBgra, byte Red, byte Green, byte Blue, byte Alpha)
{
    private static readonly Lazy<bool> Codec = new(static () =>
    {
        CodecManager.Configure(static codecs => codecs.UseLibwebp());
        return true;
    });

    public static bool HasHeader(Stream input)
    {
        Span<byte> header = stackalloc byte[12];
        if (input.Length < header.Length)
        {
            return false;
        }

        input.Position = 0;
        input.ReadExactly(header);
        input.Position = 0;
        return header[..4].SequenceEqual("RIFF"u8) && header[8..].SequenceEqual("WEBP"u8);
    }

    public static WebpWallpaper Decode(Stream input, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (input.Length > 32 * 1024 * 1024 || !HasHeader(input))
        {
            throw new InvalidDataException();
        }

        _ = Codec.Value;
        ImageFileInfo info = ImageFileInfo.Load(input);
        if (info.Frames.Count != 1)
        {
            throw new InvalidDataException();
        }

        ValidateSize(info.Frames[0].Width, info.Frames[0].Height);
        input.Position = 0;
        using ProcessingPipeline pipeline = MagicImageProcessor.BuildPipeline(input, new ProcessImageSettings { ColorProfileMode = ColorProfileMode.Ignore });
        pipeline.AddTransform(new FormatConversionTransform(PixelFormats.Bgra32bpp));
        IPixelSource source = pipeline.PixelSource;
        ValidateSize(source.Width, source.Height);
        bool opaque = source.Format == PixelFormats.Bgr24bpp;
        if (!opaque && source.Format != PixelFormats.Bgra32bpp)
        {
            throw new InvalidDataException();
        }

        int count = checked(source.Width * source.Height);
        byte[] pixels = GC.AllocateUninitializedArray<byte>(checked(count * 4));
        token.ThrowIfCancellationRequested();
        source.CopyPixels(new(0, 0, source.Width, source.Height), source.Width * (opaque ? 3 : 4), pixels);
        token.ThrowIfCancellationRequested();

        if (opaque)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                int src = i * 3;
                int dest = i * 4;
                pixels[dest + 3] = 255;
                pixels[dest + 2] = pixels[src + 2];
                pixels[dest + 1] = pixels[src + 1];
                pixels[dest] = pixels[src];
            }
        }

        long red = 0, green = 0, blue = 0, alpha = 0;
        for (int i = 0; i < pixels.Length; i += 4)
        {
            int opacity = pixels[i + 3];
            blue += pixels[i];
            green += pixels[i + 1];
            red += pixels[i + 2];
            alpha += opacity;
            if (opacity != 255)
            {
                pixels[i] = (byte)((pixels[i] * opacity + 127) / 255);
                pixels[i + 1] = (byte)((pixels[i + 1] * opacity + 127) / 255);
                pixels[i + 2] = (byte)((pixels[i + 2] * opacity + 127) / 255);
            }
        }

        return new(source.Width, source.Height, pixels, (byte)(red / count), (byte)(green / count), (byte)(blue / count), (byte)(alpha / count));
    }

    internal static void ValidateSize(int width, int height)
    {
        if (width is < 1 or > 8192 || height is < 1 or > 8192 || (long)width * height > 16_777_216)
        {
            throw new InvalidDataException();
        }
    }
}
