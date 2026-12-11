using NUnit.Framework;
using UnityEngine.UIElements;

namespace Pawlygon.FaceTracking.Editor.Tests
{
    /// <summary>The parts of the inspectors that decide where a problem shows.</summary>
    public class InspectorTests
    {
        [Test]
        public void AMarkShowsItsWorstProblemAndGoesAwayWhenItIsNotSetAgain()
        {
            var mark = new FTMark();
            Assert.That(mark.style.display.value, Is.EqualTo(DisplayStyle.None));

            var issues = new FTIssues();
            issues.Mark(mark, FTKind.Warning, "First.");
            issues.Mark(mark, FTKind.Error, "Second.", "Why.");
            issues.Mark(mark, FTKind.Warning, "Third.");
            Assert.That(mark.style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(mark.ClassListContains("ft-mark--error"), Is.True);
            Assert.That(mark.ClassListContains("ft-mark--warning"), Is.False);
            Assert.That(mark.tooltip, Does.Contain("First.").And.Contain("Second.").And.Contain("Why.").And.Contain("Third."));
            Assert.That(issues.Marks, Does.Contain(mark));

            // The next refresh starts the mark over
            var next = new FTIssues();
            next.Mark(mark, FTKind.Warning, "Only this.");
            Assert.That(mark.tooltip, Is.EqualTo("Only this."));
            Assert.That(mark.ClassListContains("ft-mark--error"), Is.False);

            mark.Hide();
            Assert.That(mark.style.display.value, Is.EqualTo(DisplayStyle.None));
            Assert.That(mark.ClassListContains("ft-mark--warning"), Is.False);
        }

        [Test]
        public void OutsideAnAvatarTheMessageSaysWhatIsMissing()
        {
            // The prefab dropped inside a model that has no avatar descriptor
            var model = new UnityEngine.GameObject("Chalo");
            var holder = new UnityEngine.GameObject("Face Tracking");
            holder.transform.SetParent(model.transform, false);
            try
            {
                var issues = new FTIssues();
                FTComponentEditor<PawlygonFaceTracking>.AddNotOnAvatar(holder.transform, issues);
                Assert.That(issues.Key, Does.Contain("VRC Avatar Descriptor").And.Contain("'Chalo'"));

                // At the top of the scene there's no parent to name
                var alone = new FTIssues();
                FTComponentEditor<PawlygonFaceTracking>.AddNotOnAvatar(model.transform, alone);
                Assert.That(alone.Key, Does.Contain("VRC Avatar Descriptor").And.Not.Contain("'Chalo'"));

                // An avatar elsewhere in the scene is pointed out
                using (var avatar = new TestAvatar("The Real Avatar"))
                {
                    var withAvatar = new FTIssues();
                    FTComponentEditor<PawlygonFaceTracking>.AddNotOnAvatar(holder.transform, withAvatar);
                    Assert.That(withAvatar.Key, Does.Contain("'The Real Avatar'"));
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(model);
            }
        }

        [Test]
        public void APrefabFileThatIsNotOnAnAvatarIsNotAnError()
        {
            // The package's own prefab, as it is when selected in the Project window
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(
                UnityEditor.AssetDatabase.GUIDToAssetPath("42420136500449ad84ede7b1284015ac"));
            Assert.That(prefab, Is.Not.Null, "the Pawlygon Face Tracking prefab");
            var component = prefab.GetComponentInChildren<PawlygonFaceTracking>(true);
            Assert.That(component, Is.Not.Null);

            var issues = new FTIssues();
            FTComponentEditor<PawlygonFaceTracking>.AddNotOnAvatar(component.transform, issues);
            Assert.That(issues.Key, Does.Contain("prefab that isn't on an avatar yet").And.Not.Contain("Not inside an avatar"));
        }

        [Test]
        public void FieldsInALabeledRowCanBeTypedIn()
        {
            // The menu name fields sit in these rows. In 2.4.0 the row refused keyboard focus, and its fields with it.
            var row = FTUI.LabeledRow("Level Names", "What each level is called.", out var content);
            var name = new UnityEngine.UIElements.TextField();
            var toggle = new UnityEngine.UIElements.Toggle();
            content.Add(toggle);
            content.Add(name);

            Assert.That(name.canGrabFocus, Is.True);
            Assert.That(toggle.canGrabFocus, Is.True);
            Assert.That(UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Label>(row).text, Is.EqualTo("Level Names"));
        }

        [Test]
        public void SetupWarningsSayWhichSettingTheyAreAbout()
        {
            using (var avatar = new TestAvatar())
            {
                avatar.AddMesh("Body", "JawOpen");
                var component = avatar.Add<PawlygonFaceTracking>();
                component.visemeDampenMode = FTVisemeDampenMode.DampenTracking;
                component.keyOverrides.Add(new FTKeyOverride { key = "JawOpen", blendshape = "Gone" });
                var plan = FaceTrackingSetupPlan.Resolve(component, avatar.Descriptor);

                FTSetupArea Area(string part) => plan.AreaOf(plan.Warnings.Find(w => w.Contains(part)));
                Assert.That(Area("dampening"), Is.EqualTo(FTSetupArea.Dampening));
                Assert.That(Area("Gone"), Is.EqualTo(FTSetupArea.Keys));
                Assert.That(Area("viseme blendshapes"), Is.EqualTo(FTSetupArea.LipSync));
                Assert.That(Area("EyeClosedLeft"), Is.EqualTo(FTSetupArea.Eyelids));
                Assert.That(plan.AreaOf("not one of its warnings"), Is.EqualTo(FTSetupArea.General));
            }
        }
    }
}
