# Contributing to Snap Hutao Extended

Use the [source repository guide](https://docs.hutao.dakang233.com/en/development/repositories) to find the component you want to change. This repository contains the Windows client, plugin SDK and client build tools. The [installer and deployment examples](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Deployment), [public API](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.API), [Passport and cloud services](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Server) and [documentation](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs) each have their own repository.

## Change the client

1. Fork [Snap.Hutao.Extended](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended), clone your fork and create a branch from `main`.
2. Follow the [client build guide](https://docs.hutao.dakang233.com/en/development/build) to set up Windows x64, the .NET 11 SDK, the Windows SDK and the Visual Studio C++ tools. Open the [client solution](src/Snap.Hutao.Extended/Snap.Hutao.Extended.slnx) in Visual Studio.
3. Run the relevant build and tests locally. For a signed release, use the [download page](https://docs.hutao.dakang233.com/en/download).
4. Open a pull request against `main` in the repository you changed. Describe the change, link any related issues and list the checks you ran. For a change spanning multiple repositories, link the corresponding pull requests.

## Report a problem

Search [existing issues](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended/issues) first. Read the [reporting guide](https://docs.hutao.dakang233.com/en/statements/bug-report) before [opening an issue](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended/issues/new). Include the client and Windows versions, steps to reproduce, expected behavior and actual result.

Issues are public. Remove device IDs, account details and personal information from screenshots and log excerpts. Never attach login credentials, databases, backups or complete logs.

## Edit the documentation

Send documentation and translation changes to [Snap.Hutao.Extended.Docs](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs). Edit the Markdown in the relevant `docs/<locale>/` folder and follow the [Docs README](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs/blob/main/README.md) to preview and build the site with pnpm. The [Pages repository](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Pages) contains the generated site.
