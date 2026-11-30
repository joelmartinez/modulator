namespace CodeCube.Modulator.Animation;

/// <summary>A camera pose at one moment: position, yaw and pitch in degrees, and the look direction.</summary>
public readonly record struct CameraPose(Vec3 Position, double YawDegrees, double PitchDegrees, Vec3 Direction);

/// <summary>
/// The animation layer's first consumer: a camera whose position is a vector
/// track and whose orientation is two scalar tracks (yaw and pitch, degrees).
/// Convention: yaw 0 looks along -Z, positive yaw turns toward +X, positive
/// pitch looks up; the direction is
/// (cos(pitch)·sin(yaw), sin(pitch), -cos(pitch)·cos(yaw)).
/// </summary>
public class CameraRig
{
    private readonly Vec3Track _position;
    private readonly KeyframeTrack _yaw;
    private readonly KeyframeTrack _pitch;

    public CameraRig(Vec3Track position, KeyframeTrack yawDegrees, KeyframeTrack pitchDegrees)
    {
        _position = position ?? throw new ArgumentNullException(nameof(position));
        _yaw = yawDegrees ?? throw new ArgumentNullException(nameof(yawDegrees));
        _pitch = pitchDegrees ?? throw new ArgumentNullException(nameof(pitchDegrees));
    }

    public CameraPose GetPose(double time)
    {
        double yawDegrees = _yaw.GetValue(time);
        double pitchDegrees = _pitch.GetValue(time);
        double yaw = yawDegrees * Math.PI / 180.0;
        double pitch = pitchDegrees * Math.PI / 180.0;
        var direction = new Vec3(
            Math.Cos(pitch) * Math.Sin(yaw),
            Math.Sin(pitch),
            -Math.Cos(pitch) * Math.Cos(yaw));
        return new CameraPose(_position.GetValue(time), yawDegrees, pitchDegrees, direction);
    }
}
