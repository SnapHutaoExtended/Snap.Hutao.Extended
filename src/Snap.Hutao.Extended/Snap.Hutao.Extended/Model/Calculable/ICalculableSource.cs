// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Model.Calculable;

public interface ICalculableSource<out TResult>
    where TResult : ICalculable
{
    public TResult ToCalculable();
}