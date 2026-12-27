using Snap.Hutao.Extended.Web.Hoyolab.Hk4e.Event.GachaInfo;
using System.Collections.Frozen;

namespace Snap.Hutao.Extended.Service.GachaLog;

public static class BeyondGachaLog
{
    public static readonly FrozenSet<GachaType> QueryTypes =
    [
        GachaType.UGCStandard,
        GachaType.UGCAvatarEventWish,
    ];
}
