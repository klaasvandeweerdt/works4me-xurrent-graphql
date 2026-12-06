using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// The palette color type values.
    /// </summary>
    public enum PaletteColorType
    {
        /// <summary>
        /// Basic.
        /// </summary>
        [XurrentEnum("basic")]
        Basic,

        /// <summary>
        /// Breached.
        /// </summary>
        [XurrentEnum("breached")]
        Breached,

        /// <summary>
        /// 0.
        /// </summary>
        [XurrentEnum("effort_percentage0")]
        EffortPercentage0,

        /// <summary>
        /// 100 110.
        /// </summary>
        [XurrentEnum("effort_percentage100110")]
        EffortPercentage100110,

        /// <summary>
        /// Over 110.
        /// </summary>
        [XurrentEnum("effort_percentage110_plus")]
        EffortPercentage110Plus,

        /// <summary>
        /// 50 or less.
        /// </summary>
        [XurrentEnum("effort_percentage50_minus")]
        EffortPercentage50Minus,

        /// <summary>
        /// 50 90.
        /// </summary>
        [XurrentEnum("effort_percentage5090")]
        EffortPercentage5090,

        /// <summary>
        /// 90 100.
        /// </summary>
        [XurrentEnum("effort_percentage90100")]
        EffortPercentage90100,

        /// <summary>
        /// Daily total.
        /// </summary>
        [XurrentEnum("heatmap_daily_total")]
        HeatmapDailyTotal,

        /// <summary>
        /// Grand total.
        /// </summary>
        [XurrentEnum("heatmap_grand_total")]
        HeatmapGrandTotal,

        /// <summary>
        /// Heat.
        /// </summary>
        [XurrentEnum("heatmap_heat")]
        HeatmapHeat,

        /// <summary>
        /// Hourly total.
        /// </summary>
        [XurrentEnum("heatmap_hourly_total")]
        HeatmapHourlyTotal,

        /// <summary>
        /// High.
        /// </summary>
        [XurrentEnum("impact_high")]
        ImpactHigh,

        /// <summary>
        /// Low.
        /// </summary>
        [XurrentEnum("impact_low")]
        ImpactLow,

        /// <summary>
        /// Medium.
        /// </summary>
        [XurrentEnum("impact_medium")]
        ImpactMedium,

        /// <summary>
        /// None.
        /// </summary>
        [XurrentEnum("impact_none")]
        ImpactNone,

        /// <summary>
        /// Top.
        /// </summary>
        [XurrentEnum("impact_top")]
        ImpactTop,

        /// <summary>
        /// Metric.
        /// </summary>
        [XurrentEnum("metric")]
        Metric,

        /// <summary>
        /// Not breached.
        /// </summary>
        [XurrentEnum("not_breached")]
        NotBreached,

        /// <summary>
        /// Dissatisfied.
        /// </summary>
        [XurrentEnum("satisfaction_dissatisfied")]
        SatisfactionDissatisfied,

        /// <summary>
        /// Satisfied.
        /// </summary>
        [XurrentEnum("satisfaction_satisfied")]
        SatisfactionSatisfied,

        /// <summary>
        /// About due.
        /// </summary>
        [XurrentEnum("target_about_due")]
        TargetAboutDue,

        /// <summary>
        /// Best effort.
        /// </summary>
        [XurrentEnum("target_best_effort")]
        TargetBestEffort,

        /// <summary>
        /// Clock stopped.
        /// </summary>
        [XurrentEnum("target_clock_stopped")]
        TargetClockStopped,

        /// <summary>
        /// Completed breached.
        /// </summary>
        [XurrentEnum("target_completed_breached")]
        TargetCompletedBreached,

        /// <summary>
        /// Completed not breached.
        /// </summary>
        [XurrentEnum("target_completed_not_breached")]
        TargetCompletedNotBreached,

        /// <summary>
        /// Due.
        /// </summary>
        [XurrentEnum("target_due")]
        TargetDue,

        /// <summary>
        /// None.
        /// </summary>
        [XurrentEnum("target_none")]
        TargetNone,

        /// <summary>
        /// Ok.
        /// </summary>
        [XurrentEnum("target_ok")]
        TargetOk,

        /// <summary>
        /// Open breached.
        /// </summary>
        [XurrentEnum("target_open_breached")]
        TargetOpenBreached,

        /// <summary>
        /// Open not breached.
        /// </summary>
        [XurrentEnum("target_open_not_breached")]
        TargetOpenNotBreached,

        /// <summary>
        /// Overdue.
        /// </summary>
        [XurrentEnum("target_overdue")]
        TargetOverdue
    }
}
