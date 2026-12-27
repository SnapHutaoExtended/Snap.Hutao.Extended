// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Win32.Foundation;
using Snap.Hutao.Extended.Win32.System.Threading;

namespace Snap.Hutao.Extended.Win32;

public struct HutaoNativeProcessStartInfo
{
    public PCWSTR ApplicationName;
    public PCWSTR CommandLine;
    public BOOL InheritHandles;
    public PROCESS_CREATION_FLAGS CreationFlags;
    public PCWSTR CurrentDirectory;
}