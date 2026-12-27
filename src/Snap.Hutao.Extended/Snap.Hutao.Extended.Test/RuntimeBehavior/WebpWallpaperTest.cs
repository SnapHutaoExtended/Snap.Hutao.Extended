// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.BackgroundImage;
using System.IO;

namespace Snap.Hutao.Extended.Test.RuntimeBehavior;

[TestClass]
public sealed class WebpWallpaperTest
{
    private const string TwoPixels = "UklGRnwAAABXRUJQVlA4WAoAAAAYAAAAAQAAAAAAVlA4TBMAAAAvAQAAEA8w//sfD/wPBxWI6H8AAEVYSUZCAAAASUkqAAgAAAADABoBBQABAAAAMgAAABsBBQABAAAAOgAAACgBAwABAAAAAgAAAAAAAABgAAAAAQAAAGAAAAABAAAA";

    [TestMethod]
    public void DecodesWithoutSystemWebpAndPremultipliesForXaml()
    {
        using MemoryStream stream = new(Convert.FromBase64String(TwoPixels));
        Assert.IsTrue(WebpWallpaper.HasHeader(stream));
        Assert.AreEqual(0, stream.Position);
        WebpWallpaper image = WebpWallpaper.Decode(stream, CancellationToken.None);

        Assert.AreEqual((2, 1), (image.Width, image.Height));
        CollectionAssert.AreEqual(new byte[] { 0, 0, 255, 255, 0, 128, 0, 128 }, image.PremultipliedBgra);
        Assert.AreEqual((127, 127, 0, 191), ((int)image.Red, (int)image.Green, (int)image.Blue, (int)image.Alpha));
    }

    [TestMethod]
    public void ExpandsOpaqueRowsWithoutCorruptingPixelAlignment()
    {
        using MemoryStream stream = new(Convert.FromBase64String("UklGRogAAABXRUJQVlA4WAoAAAAIAAAAAQAAAQAAVlA4TB8AAAAvAUAAAB8gEEjeHzqN+RcQFPwf3fxHZA/gBgwR/Q8BAEVYSUZCAAAASUkqAAgAAAADABoBBQABAAAAMgAAABsBBQABAAAAOgAAACgBAwABAAAAAgAAAAAAAABgAAAAAQAAAGAAAAABAAAA"));
        WebpWallpaper image = WebpWallpaper.Decode(stream, CancellationToken.None);
        Assert.AreEqual((2, 2), (image.Width, image.Height));
        CollectionAssert.AreEqual(new byte[] { 0, 0, 255, 255, 0, 255, 0, 255, 255, 0, 0, 255, 255, 255, 255, 255 }, image.PremultipliedBgra);
        Assert.AreEqual((127, 127, 127, 255), ((int)image.Red, (int)image.Green, (int)image.Blue, (int)image.Alpha));
    }

    [TestMethod]
    public void PreservesSystemDecoderInputAndHonorsCancellation()
    {
        using MemoryStream other = new("RIFF0000WAVE"u8.ToArray());
        Assert.IsFalse(WebpWallpaper.HasHeader(other));
        Assert.AreEqual(0, other.Position);
        Assert.ThrowsExactly<InvalidDataException>(() => WebpWallpaper.Decode(other, CancellationToken.None));
        using MemoryStream valid = new(Convert.FromBase64String(TwoPixels));
        Assert.ThrowsExactly<OperationCanceledException>(() => WebpWallpaper.Decode(valid, new(true)));
    }

    [TestMethod]
    public void RejectsShortOrDamagedInput()
    {
        using MemoryStream shortFile = new("RIFF"u8.ToArray());
        Assert.IsFalse(WebpWallpaper.HasHeader(shortFile));
        using MemoryStream truncated = new("RIFF0000WEBP"u8.ToArray());
        Assert.ThrowsExactly<InvalidDataException>(() => WebpWallpaper.Decode(truncated, CancellationToken.None));
    }

    [TestMethod]
    [DataRow(0, 1440)]
    [DataRow(2560, -1)]
    [DataRow(8193, 1080)]
    [DataRow(8192, 8192)]
    [DataRow(int.MaxValue, int.MaxValue)]
    public void RejectsUnsafeDimensionsBeforeAllocatingPixels(int width, int height)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => WebpWallpaper.ValidateSize(width, height));
    }
}
