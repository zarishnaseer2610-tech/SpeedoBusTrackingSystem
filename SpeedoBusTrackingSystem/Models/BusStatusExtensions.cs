namespace SpeedoBusTrackingSystem.Models
{
    // One place for how a status is worded and coloured on every screen.
    public static class BusStatusExtensions
    {
        public static string Label(this BusStatus? status) =>
            status == BusStatus.NotInService ? "Not in service" : status?.ToString() ?? "Unknown";

        public static string CssClass(this BusStatus? status) =>
            "sb-status-" + (status?.ToString().ToLowerInvariant() ?? "notinservice");
    }
}