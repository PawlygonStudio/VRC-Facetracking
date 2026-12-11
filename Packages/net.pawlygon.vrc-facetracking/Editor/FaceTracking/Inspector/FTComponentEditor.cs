using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VRC.SDK3.Avatars.Components;

namespace Pawlygon.FaceTracking.Editor
{
    /// <summary>
    /// Base inspector for Pawlygon face tracking components: branded header, issues at the top,
    /// the component's own body, and a refresh while the inspector is visible.
    /// </summary>
    internal abstract class FTComponentEditor<T> : UnityEditor.Editor where T : PawlygonFTComponent
    {
        const int RefreshIntervalMs = 1500;

        readonly FTDynamic issuesView = new FTDynamic();
        VisualElement body;
        HashSet<FTMark> lastMarks = new HashSet<FTMark>();

        protected T Component => (T)target;

        protected abstract string Title { get; }
        protected abstract string Subtitle { get; }
        protected abstract string Details { get; }

        /// <summary>Builds the fields and the dynamic parts of the inspector, once.</summary>
        protected abstract void BuildBody(VisualElement body);

        /// <summary>Updates the dynamic parts for the avatar, and adds any issues.</summary>
        protected abstract void Refresh(VRCAvatarDescriptor avatar, FTIssues issues);

        public sealed override VisualElement CreateInspectorGUI()
        {
            var root = FTUI.Root();
            root.Add(FTTitleBar.Create(Title));
            root.Add(FTUI.Intro(Subtitle, Details));

            if (Component.IsTooNew)
            {
                root.Add(FTUI.Issue(FTKind.Error, "Saved by a newer version of Pawlygon Face Tracking.", "Update the package to edit this component.", null));
                return root;
            }

            root.Add(issuesView.Element);
            body = new VisualElement();
            BuildBody(body);
            root.Add(body);

            RefreshNow();
            root.schedule.Execute(RefreshNow).Every(RefreshIntervalMs);
            root.TrackSerializedObjectValue(serializedObject, _ => RefreshNow());
            return root;
        }

        protected void RefreshNow()
        {
            if (target == null || body == null) return;

            var issues = new FTIssues();
            var avatar = FTAvatarUtils.FindAvatar(Component);
            var onAvatar = avatar != null && !FTAvatarUtils.IsEditorOnly(Component.transform, avatar.transform);

            if (avatar == null)
            {
                AddNotOnAvatar(Component.transform, issues);
            }
            else if (!onAvatar)
            {
                issues.Warning("Inside an EditorOnly object, ignored at build.", "EditorOnly objects are removed before the avatar is built.");
            }

            // The settings stay editable in a prefab that isn't on an avatar: that's where a prefab made for others
            // sets them, like the menu names. There's just nothing to preview there.
            body.SetEnabled(onAvatar || (avatar == null && IsPrefabWithoutAvatar(Component.transform)));
            if (onAvatar) Refresh(avatar, issues);

            issuesView.Update(issues.Key, issues.Render);

            // Marks that weren't set again are over
            foreach (var mark in lastMarks)
            {
                if (!issues.Marks.Contains(mark)) mark.Hide();
            }
            lastMarks = issues.Marks;
        }

        /// <summary>
        /// What's missing and where, in the message itself: the object it's inside of has no VRC Avatar Descriptor.
        /// It also says where the scene's avatars are, and names a prefab whose file is gone, since that's often the
        /// avatar. The prefab file on its own isn't a mistake, so that only gets a note.
        /// </summary>
        internal static void AddNotOnAvatar(UnityEngine.Transform component, FTIssues issues)
        {
            const string why = "Face tracking is set up on the avatar this component is inside of: the object with the VRC Avatar Descriptor. " +
                               "None of this object's parents has one.";

            if (IsPrefabWithoutAvatar(component))
            {
                issues.Info("This is a prefab that isn't on an avatar yet. Its settings can be changed here; what it will do shows once it's inside an avatar in a scene.",
                    "Nothing is wrong with it. " + why);
                return;
            }

            var root = component.root;
            if (root == component)
            {
                issues.Error("Not inside an avatar. Move this inside the object that has the VRC Avatar Descriptor.", why);
            }
            else
            {
                issues.Error($"Not inside an avatar: '{root.name}' has no VRC Avatar Descriptor. Move this inside your avatar, " +
                             $"or add a VRC Avatar Descriptor to '{root.name}'.", why, ("Select", () => Select(root.gameObject)));
            }

            var scene = component.gameObject.scene;
            if (!scene.IsValid()) return;

            // Where the avatars are, in case this ended up next to one instead of inside it
            var avatars = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<VRCAvatarDescriptor>(true)).ToList();
            if (avatars.Count == 1)
            {
                var only = avatars[0];
                issues.Info($"The avatar in this scene is '{only.name}'.", "It's the object with the VRC Avatar Descriptor.", ("Select", () => Select(only.gameObject)));
            }
            else if (avatars.Count > 1)
            {
                const int shown = 10;
                issues.Info("The avatars in this scene are " + string.Join(", ", avatars.Take(shown).Select(a => $"'{a.name}'")) +
                            (avatars.Count > shown ? $" and {avatars.Count - shown} more." : "."),
                    "They're the objects with a VRC Avatar Descriptor.");
            }

            foreach (var missing in scene.GetRootGameObjects().Where(PrefabUtility.IsPrefabAssetMissing))
            {
                var broken = missing;
                issues.Warning($"'{broken.name}' in this scene is a missing prefab. If that was your avatar, its prefab file isn't in the project.",
                    "Unity shows it in the Hierarchy as Missing Prefab. Import the file it came from to get the avatar back.",
                    ("Select", () => Select(broken)));
            }
        }

        /// <summary>Selected in the Project window, or opened on its own or inside another prefab that isn't an avatar.</summary>
        static bool IsPrefabWithoutAvatar(UnityEngine.Transform component)
        {
            return EditorUtility.IsPersistent(component) || UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(component.gameObject) != null;
        }

        protected static void Select(UnityEngine.Object target)
        {
            if (target == null) return;
            Selection.activeObject = target;
            EditorGUIUtility.PingObject(target);
        }
    }
}
