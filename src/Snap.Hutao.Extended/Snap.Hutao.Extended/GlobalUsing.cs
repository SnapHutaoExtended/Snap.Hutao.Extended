// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

// CommunityToolkit
global using CommunityToolkit.Mvvm.DependencyInjection;
global using CommunityToolkit.Mvvm.Messaging;

// Microsoft
global using Microsoft;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;

// protobuf-net
global using ProtoBuf;

// Sentry
global using Sentry;

// Snap.Hutao.Extended
global using Snap.Hutao.Extended.Core.Annotation;
global using Snap.Hutao.Extended.Core.DependencyInjection;
global using Snap.Hutao.Extended.Core.DependencyInjection.Annotation;
global using Snap.Hutao.Extended.Core.Threading;
global using Snap.Hutao.Extended.Extension;
global using Snap.Hutao.Extended.Resource.Localization;

// Runtime
global using System;
global using System.Collections.Generic;
global using System.ComponentModel;
global using System.Diagnostics.CodeAnalysis;
global using System.Linq;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Windows.Input;

// Snap.Hutao.Extended
global using FromKeyed = Snap.Hutao.Extended.Core.DependencyInjection.Annotation.FromKeyedServicesAttribute;
global using Void = Snap.Hutao.Extended.Core.Void;