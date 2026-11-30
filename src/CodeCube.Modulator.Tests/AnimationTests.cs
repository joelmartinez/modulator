using System.Text.Json;
using CodeCube.Modulator.Animation;

namespace CodeCube.Modulator.Tests;

/// <summary>
/// Parity tests: the C# and TypeScript animation implementations evaluate the
/// same definitions to the same values. The definitions, sample times, and
/// expected values live in the shared fixture
/// tests-shared/animation-parity.json, whose expected values were produced by
/// an independent reference calculation. The TypeScript suite asserts against
/// the same fixture.
/// </summary>
public class AnimationTests
{
    private sealed class FixtureKey
    {
        public double time { get; set; }
        public double value { get; set; }
        public string easing { get; set; } = "linear";
    }

    private sealed class FixtureVecKey
    {
        public double time { get; set; }
        public double[] value { get; set; } = Array.Empty<double>();
        public string easing { get; set; } = "linear";
    }

    private sealed class FixtureSample
    {
        public double time { get; set; }
        public double scalar { get; set; }
        public double[] position { get; set; } = Array.Empty<double>();
        public double yaw { get; set; }
        public double pitch { get; set; }
        public double[] direction { get; set; } = Array.Empty<double>();
    }

    private sealed class Fixture
    {
        public TrackDef scalarTrack { get; set; } = new();
        public VecTrackDef positionTrack { get; set; } = new();
        public TrackDef yawTrack { get; set; } = new();
        public TrackDef pitchTrack { get; set; } = new();
        public List<FixtureSample> samples { get; set; } = new();
    }

    private sealed class TrackDef
    {
        public List<FixtureKey> keyframes { get; set; } = new();
    }

    private sealed class VecTrackDef
    {
        public List<FixtureVecKey> keyframes { get; set; } = new();
    }

    private static Easing ParseEasing(string name)
    {
        return name switch
        {
            "linear" => Easing.Linear,
            "easeIn" => Easing.EaseIn,
            "easeOut" => Easing.EaseOut,
            "easeInOut" => Easing.EaseInOut,
            "step" => Easing.Step,
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown easing in fixture.")
        };
    }

    private static Fixture LoadFixture()
    {
        string? dir = AppContext.BaseDirectory;
        while (dir != null)
        {
            string candidate = Path.Combine(dir, "tests-shared", "animation-parity.json");
            if (File.Exists(candidate))
            {
                return JsonSerializer.Deserialize<Fixture>(File.ReadAllText(candidate))!;
            }

            dir = Directory.GetParent(dir)?.FullName;
        }

        throw new FileNotFoundException("tests-shared/animation-parity.json not found above the test output directory.");
    }

    private static KeyframeTrack ToTrack(TrackDef def)
    {
        return new KeyframeTrack(def.keyframes.Select(k => new Keyframe(k.time, k.value, ParseEasing(k.easing))));
    }

    [Fact]
    public void ParityFixture_ScalarTrack_MatchesExpectedValues()
    {
        Fixture fixture = LoadFixture();
        KeyframeTrack track = ToTrack(fixture.scalarTrack);

        foreach (FixtureSample sample in fixture.samples)
        {
            Assert.Equal(sample.scalar, track.GetValue(sample.time), precision: 9);
        }
    }

    [Fact]
    public void ParityFixture_CameraRig_MatchesExpectedValues()
    {
        Fixture fixture = LoadFixture();
        var position = new Vec3Track(fixture.positionTrack.keyframes.Select(
            k => new Vec3Keyframe(k.time, new Vec3(k.value[0], k.value[1], k.value[2]), ParseEasing(k.easing))));
        var rig = new CameraRig(position, ToTrack(fixture.yawTrack), ToTrack(fixture.pitchTrack));

        foreach (FixtureSample sample in fixture.samples)
        {
            CameraPose pose = rig.GetPose(sample.time);
            Assert.Equal(sample.position[0], pose.Position.X, precision: 9);
            Assert.Equal(sample.position[1], pose.Position.Y, precision: 9);
            Assert.Equal(sample.position[2], pose.Position.Z, precision: 9);
            Assert.Equal(sample.yaw, pose.YawDegrees, precision: 9);
            Assert.Equal(sample.pitch, pose.PitchDegrees, precision: 9);
            Assert.Equal(sample.direction[0], pose.Direction.X, precision: 9);
            Assert.Equal(sample.direction[1], pose.Direction.Y, precision: 9);
            Assert.Equal(sample.direction[2], pose.Direction.Z, precision: 9);
        }
    }

    [Fact]
    public void Track_IsAModulationSource_AndCanBeModulated()
    {
        var track = new KeyframeTrack(new[] { new Keyframe(0, 1.0), new Keyframe(1, 3.0) });
        IModulationSource modulated = track.ApplyModulator(new SinOscillator(0.0, 0.5));

        Assert.Equal(2.0, track.GetValue(0.5), precision: 10);
        Assert.Equal(2.0, modulated.GetValue(0.5), precision: 10);
    }

    [Fact]
    public void Constructor_RejectsEmptyAndUnorderedKeyframes()
    {
        Assert.Throws<ArgumentException>(() => new KeyframeTrack(Array.Empty<Keyframe>()));
        Assert.Throws<ArgumentException>(() => new KeyframeTrack(new[]
        {
            new Keyframe(1, 0.0),
            new Keyframe(1, 1.0)
        }));
    }

    [Fact]
    public void SingleKeyframe_IsConstant()
    {
        var track = new KeyframeTrack(new[] { new Keyframe(2, 4.5) });

        Assert.Equal(4.5, track.GetValue(0), precision: 10);
        Assert.Equal(4.5, track.GetValue(99), precision: 10);
    }
}
