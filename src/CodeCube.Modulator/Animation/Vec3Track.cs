namespace CodeCube.Modulator.Animation;

/// <summary>A 3-component value, used for positions.</summary>
public readonly record struct Vec3(double X, double Y, double Z);

/// <summary>One keyframe of a vector track.</summary>
public readonly record struct Vec3Keyframe(double Time, Vec3 Value, Easing Easing = Easing.Linear);

/// <summary>
/// An animated 3-component value: three scalar tracks sharing the keyframe
/// times and easings, evaluated component by component.
/// </summary>
public class Vec3Track
{
    private readonly KeyframeTrack _x;
    private readonly KeyframeTrack _y;
    private readonly KeyframeTrack _z;

    public Vec3Track(IEnumerable<Vec3Keyframe> keyframes)
    {
        ArgumentNullException.ThrowIfNull(keyframes);
        Vec3Keyframe[] frames = keyframes.ToArray();
        _x = new KeyframeTrack(frames.Select(f => new Keyframe(f.Time, f.Value.X, f.Easing)));
        _y = new KeyframeTrack(frames.Select(f => new Keyframe(f.Time, f.Value.Y, f.Easing)));
        _z = new KeyframeTrack(frames.Select(f => new Keyframe(f.Time, f.Value.Z, f.Easing)));
    }

    public Vec3 GetValue(double time)
    {
        return new Vec3(_x.GetValue(time), _y.GetValue(time), _z.GetValue(time));
    }
}
