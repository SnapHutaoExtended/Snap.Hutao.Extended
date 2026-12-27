// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Model.Calculable;

public interface ICalculableSkill : ICalculableMinMaxLevel
{
    SkillGroupId GroupId { get; }
}