// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity.Abstraction;

namespace Snap.Hutao.Extended.Core.Database.Abstraction;

public interface ISelectable : IAppDbEntity
{
    bool IsSelected { get; set; }
}