namespace CodeCube.Modulator.Animation;

/// <summary>
/// The easing applied to a segment's progress. The easing named on a keyframe
/// governs the segment leaving that keyframe toward the next one.
/// The formulas are identical in the TypeScript implementation; both are
/// verified against the shared fixture in tests-shared/animation-parity.json.
/// </summary>
public enum Easing
{
    Linear,
    EaseIn,
    EaseOut,
    EaseInOut,
    Step
}

public static class EasingFunctions
{
    public static double Apply(Easing easing, double u)
    {
        return easing switch
        {
            Easing.Linear => u,
            Easing.EaseIn => u * u,
            Easing.EaseOut => 1.0 - (1.0 - u) * (1.0 - u),
            Easing.EaseInOut => u * u * (3.0 - 2.0 * u),
            Easing.Step => 0.0,
            _ => throw new ArgumentOutOfRangeException(nameof(easing))
        };
    }
}
