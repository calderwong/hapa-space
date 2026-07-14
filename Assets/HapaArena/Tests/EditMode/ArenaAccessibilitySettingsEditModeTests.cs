using NUnit.Framework;
using Hapa.Arena.Presentation;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaAccessibilitySettingsEditModeTests
    {
        [Test] public void SafeDefaultsPreserveCriticalInformationWithoutMotionOrAudioDependency()
        {
            var profile=ArenaAccessibilityProfile.SafeDefault();profile.Normalize();
            Assert.That(profile.subtitles,Is.True);Assert.That(profile.meaningfulAudioCaptions,Is.True);
            Assert.That(profile.reducedMotion,Is.True);Assert.That(profile.noFlash,Is.True);
            Assert.That(profile.cameraMotion,Is.Zero);Assert.That(profile.grayscaleSafe,Is.True);
            Assert.That(profile.textScale,Is.GreaterThanOrEqualTo(1.5f));
        }

        [Test] public void ValuesNormalizeToSupportedComfortEnvelope()
        {
            var profile=new ArenaAccessibilityProfile{textScale=9f,hudScale=-1f,cameraMotion=7f,masterVolume=-3f,reducedMotion=true,inputPreset=""};profile.Normalize();
            Assert.That(profile.textScale,Is.EqualTo(2f));Assert.That(profile.hudScale,Is.EqualTo(1f));
            Assert.That(profile.cameraMotion,Is.Zero);Assert.That(profile.masterVolume,Is.Zero);
            Assert.That(profile.inputPreset,Is.EqualTo("keyboard-controller-remappable"));
        }
    }
}
