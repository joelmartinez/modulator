namespace CodeCube.Modulator.Animation;

/// <summary>One keyframe of a scalar track: a time, a value, and the easing of the segment leaving it.</summary>
public readonly record struct Keyframe(double Time, double Value, Easing Easing = Easing.Linear);

/// <summary>
/// An animated scalar value expressed as keyframes evaluated over time.
/// A track is a modulation source: it answers GetValue(time) like any
/// oscillator, so it can be modulated and bound anywhere a source can.
/// Evaluation clamps outside the keyframe range: at or before the first
/// keyframe the value is the first keyframe's value, and at or after the
/// last keyframe it is the last keyframe's value.
/// </summary>
public class KeyframeTrack : IModulationSource
{
    private readonly Keyframe[] _keyframes;

    public KeyframeTrack(IEnumerable<Keyframe> keyframes)
    {
        ArgumentNullException.ThrowIfNull(keyframes);
        _keyframes = keyframes.ToArray();
        if (_keyframes.Length == 0)
        {
            throw new ArgumentException("A track needs at least one keyframe.", nameof(keyframes));
        }

        for (int i = 1; i < _keyframes.Length; i++)
        {
            if (_keyframes[i].Time <= _keyframes[i - 1].Time)
            {
                throw new ArgumentException("Keyframe times must be strictly increasing.", nameof(keyframes));
            }
        }
    }

    public IReadOnlyList<Keyframe> Keyframes => _keyframes;

    public double Duration => _keyframes[^1].Time;

    public double GetValue(double time)
    {
        if (time <= _keyframes[0].Time)
        {
            return _keyframes[0].Value;
        }

        if (time >= _keyframes[^1].Time)
        {
            return _keyframes[^1].Value;
        }

        for (int i = 0; i < _keyframes.Length - 1; i++)
        {
            Keyframe a = _keyframes[i];
            Keyframe b = _keyframes[i + 1];
            if (time >= a.Time && time < b.Time)
            {
                double u = (time - a.Time) / (b.Time - a.Time);
                return a.Value + (b.Value - a.Value) * EasingFunctions.Apply(a.Easing, u);
            }
        }

        return _keyframes[^1].Value;
    }

    public IModulationSource ApplyModulator(IModulationSource modulator)
    {
        return new ModulatedSource(this, modulator);
    }
}
