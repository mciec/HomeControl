namespace LedStripeWithSensors.AnimationManager;

internal sealed class AnimationManagerConfig
{
    public int FrameDurationMs { get; set; } = 100;
    public int SwitchOffDelaySec { get; set; } = 20;
    public bool DontRunAtDaylight { get; set; } = true;
    /// <summary>While no animation runs, an "all off" frame is re-sent this often (0 disables it).</summary>
    public int IdleBlankIntervalSec { get; set; } = 5;
}
