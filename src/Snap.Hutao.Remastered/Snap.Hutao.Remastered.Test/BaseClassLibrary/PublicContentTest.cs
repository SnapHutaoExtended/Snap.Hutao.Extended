// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Web;
using Snap.Hutao.Remastered.Web.Endpoint.Hutao;
using System;

namespace Snap.Hutao.Remastered.Test.BaseClassLibrary;

[TestClass]
public sealed class PublicContentTest
{
    [TestMethod]
    public void StaticEndpointsDoNotReadTheServiceOrigin()
    {
        Endpoints endpoints = new();
        Assert.AreEqual("https://static-hutao.dakang233.com/patch/hutao.json", ((IInfrastructurePatchEndpoints)endpoints).PatchSnapHutao());
        Assert.AreEqual("https://static-hutao.dakang233.com/static/metadata/GenshinMetadata.CHS.hutaobin", ((IInfrastructureMetadataEndpoints)endpoints).MetadataBundle("CHS"));
        Assert.AreEqual("https://static-hutao.dakang233.com/git-repository/all.json", ((IInfrastructureGitRepositoryEndpoints)endpoints).AllGitRepositories());
        Assert.AreEqual("https://static-hutao.dakang233.com/_assets/Snap.Hutao.Extended.appinstaller", PublicContent.Descriptor);
    }

    [TestMethod]
    public void UpgradedImageCacheKeepsItsKeysAndDownloadsFromR2()
    {
        const string oldUrl = "https://hutao.dakang233.com/static/raw/ItemIcon/UI_ItemIcon_106.png";
        const string newUrl = "https://static-hutao.dakang233.com/static/raw/ItemIcon/UI_ItemIcon_106.png";
        Assert.AreEqual(newUrl, PublicContent.ImageDownloadUri(new Uri(oldUrl)).AbsoluteUri);
        Assert.AreEqual(oldUrl, PublicContent.ImageCacheIdentity(newUrl));
        Assert.AreEqual(oldUrl, PublicContent.ImageCacheIdentity(oldUrl));
        foreach (string url in new[] { "https://hutao.dakang233.com/api/web", "https://example.org/static/raw/test.png", newUrl })
        {
            Assert.AreEqual(url, PublicContent.ImageDownloadUri(new Uri(url)).AbsoluteUri);
        }
    }

    [TestMethod]
    public void UpdateNotesUseTheSelectedAppLocale()
    {
        foreach ((string locale, string expected) in new[] { ("CHS", "zh"), ("CHT", "tw"), ("ID", "id"), ("JP", "jp"), ("RU", "ru"), ("EN", "en"), ("DE", "en") })
        {
            Assert.AreEqual($"https://docs.hutao.dakang233.com/{expected}/statements/latest.html", PublicContent.LatestNotes(locale));
        }
    }

    private sealed class Endpoints : IInfrastructureGitRepositoryEndpoints, IInfrastructureMetadataEndpoints, IInfrastructurePatchEndpoints
    {
        public string Root => throw new AssertFailedException("Static requests must never use the API origin.");
    }
}
