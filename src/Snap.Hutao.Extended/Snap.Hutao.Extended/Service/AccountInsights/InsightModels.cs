// Copyright (c) Snap Hutao RP. All rights reserved.
using Snap.Hutao.Extended.Model.Entity;

namespace Snap.Hutao.Extended.Service.AccountInsights;

internal enum InsightDirection
{
    Neutral,
    HigherIsBetter,
    LowerIsBetter,
}

internal sealed record InsightLoadResult(List<InsightSeries> Series, List<InsightLoadFailure> Failures, List<GachaItem> GachaItems, List<BeyondGachaItem> BydMaterials);

internal sealed record InsightLoadFailure(string Source, Exception Error);

internal sealed record InsightPoint(string Period, double Value);

internal sealed record InsightSeries(
    string Title,
    string Metric,
    string Unit,
    List<InsightPoint> Points,
    InsightDirection Direction,
    bool IsTimeSeries = true,
    int? Difficulty = null);
