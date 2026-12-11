# Changelog

## [2.4.1] - 2026-12-10
- Fixed: the **Level Names** fields in Face Tracking's Visemes Menu and the name fields next to the toggles in Pupil Emulation's Menu Toggles couldn't be typed in. In 2.4.0 they showed the names but didn't take the keyboard. Toggle Name and Menu Name were not affected.
- Fixed: the pointer now turns into the typing cursor over every text and number field in our inspectors. It stayed an arrow, which made small fields like the level names look like they couldn't be edited.

## [2.4.0] - 2026-12-10
- New: the names our components put in the avatar's menu can be changed, for example to translate them. **Toggle Name** in Face Tracking Guards (Disable Gestures), **Menu Name** and **Level Names** in Face Tracking's Visemes Menu (Visemes, and Full, Medium, Low, Off), and a name next to each toggle in Pupil Emulation's Menu Toggles. An empty name uses the default. A prefab that contains the Pawlygon prefab can set them once for everyone who uses it. The order of the controls in the menu stays the same whatever they're called.
- A component that isn't inside an avatar now says what's missing: which object has no VRC Avatar Descriptor, with a button to select it. Before, it only said "Not on an avatar." and the rest was in a tooltip. It also says which objects in the scene are avatars, and points out a prefab whose file is gone, since that's often the avatar. The prefab file selected on its own no longer shows an error, only a note that it isn't on an avatar yet, and its settings can be changed there instead of being greyed out.
- Fixed: on a narrow Inspector, the badges in a card's title no longer run under its checkbox. They go on their own line.

## [2.3.0] - 2026-11-27
- New: **tongue morphs**. Face Tracking now drives `TongueUpRightMorph`, `TongueUpLeftMorph`, `TongueDownRightMorph` and `TongueDownLeftMorph` (or SRanipal's `Tongue_UpRight_Morph` spelling) when the avatar has them. They're the corrections for the tongue pointing two ways at once, and face tracking has no key for them, so each is driven by its two direction keys multiplied: nothing while the tongue points one way, fully on when it points fully both ways. They follow the multipliers of those two keys and are listed under the tongue keys in the Tracking Keys list. **Tongue Morphs** (Auto / Off) only shows on avatars that have them. A manual fix for the same blendshape in Blendshape Fixes keeps driving it.

## [2.2.0] - 2026-11-27
- New: tracking key **multipliers**. Every mapped key in Face Tracking's Tracking Keys list has a multiplier at the end of its row, for blendshapes that look wrong at full strength: 0.8 stops the blendshape at 80%, values above 1 make it reach full sooner (0 to 10). The row above the list sets it for every key shown, so a face region, a search or a filter picks a group. It's the descriptor's own Multiplier column, and it's kept for blendshapes that Blendshape Fixes, Face Tracking Emulation, tongue steps and Pupil Emulation drive.
- Face Tracking: the **Disable Visemes** toggle of 2.1 is now a **Visemes** submenu with four levels, **Full**, **Medium**, **Low** and **Off**, for how much of the visemes plays while face tracking is active. Without a tracker they still always play in full. It's set in Face Tracking's new **Visemes Menu** card, on by default, with **Default Level** in place of Disabled By Default: if you had that on, set Default Level to Off. It uses 2 synced bits instead of 1, and the level picked in game starts over once, since the parameter changed.
- Pupil Emulation: the headset's pupil tracking now plays on top of the emulated pupils instead of replacing them. Its new **Menu Toggles** card adds **Pupil Tracking** and **Pupil Emulation** toggles to the avatar's menu, both on to start with, so either can be turned off in game. 1 synced bit each, and each can be left out.
- Face Tracking inspector: the Tracking Keys list is a table with column names, a filter per face region and a fixed height that scrolls, instead of a foldout per region. Each blendshape shows as a dropdown, and a warning about a single setting also puts an icon next to that setting.
- The **Face Tracking Toggles** component is no longer in the prefab: its settings are the two above. **Settings you changed on it in the prefab are back to their defaults, so check Visemes Menu after updating.** A Toggles component added by hand, or in an unpacked prefab, keeps working: its settings are used until **Move Settings** in its inspector copies them over and removes it. An avatar that had removed the component now gets the Visemes menu and the pupil toggles (up to 4 synced bits): turn them off in Face Tracking and Pupil Emulation to leave them out.
- Upgrade to 2.0 window: the eye gaze step now explains what changed. With 1.x an animator layer turned the eyes; with 2.0 VRChat turns them itself, only as far as the descriptor's Eye Look section allows, which is usually less. It shows how far the eyes turn now and how far they would with the rig's range, with **Use Humanoid Rig** as the main button and **Open Avatar Descriptor** to change the limits there. It only shows on avatars whose eye gaze turns the eye bones, and once Humanoid Rig is picked it's one line with a way back.

## [2.2.0-beta.1] - 2026-11-25
The beta of 2.2.0: everything above except the Upgrade to 2.0 window's eye gaze step.

## [2.1.0] - 2026-11-17
- New: **Face Tracking Toggles** component, in the `!Pawlygon - Face Tracking` prefab. It adds a **Disable Visemes** toggle to the avatar's menu. While the toggle is on, visemes are muted whenever face tracking is active, so they don't play on top of the tracked mouth, and without a tracker they play as usual. The toggle starts off, so nothing changes until it's turned on (**Disabled By Default** makes it start on), and its state is saved. It uses 1 synced bit and needs VRCFury or Modular Avatar. Avatars already using the prefab get the toggle on their next upload; untick **Visemes** in the component to leave it out.
- Pupil Emulation no longer empties 1.x fake pupil layers when the avatar is built, so builds don't edit the merged FX controller anymore. The layers play on top of Pupil Emulation until they're removed: the inspector and the build warn about them, and **Remove Fake Pupils** now works on every fake pupil layer it finds, hand-made ones included. Controllers in packages get a copy the avatar switches to (`<name> (No Fake Pupils).controller`). **If your avatar relied on the automatic removal, click Remove Fake Pupils once.**
- Face Tracking Guards only drives `FacialExpressionsDisabled`, `EyeTrackingActive` and `LipTrackingActive` when a layer reads them. A controller that only declares one of them, like many made for 1.x, doesn't cost a synced bit anymore.
- If a VRChat SDK update changes the blendshape matching this package relies on, the Face Tracking inspector shows an error and the build asks before continuing with exact Unified Expressions names only. Before, that was only a Console warning.
- Removed the 1.x **Threshold Editor** and the OSC config cleanup that ran after every upload. Neither is used with native face tracking. The 1.x prefabs, animators and animations in `Deprecated/` are still included.
- The package is about half the size: the menu icon was stored at 1829 px and used at 256.
- Internal: editor tests for the blendshape matching, the setup plan, parameters, fixes, emulation, guards and toggles, kept in the repository outside the released package.

## [2.0.7] - 2026-11-10
- Fixed: a key with no blendshape could suggest another key's blendshape as a misspelling, like TongueOut for TongueUp. Blendshapes named after a tracking key aren't suggested anymore.

## [2.0.6] - 2026-11-04
- Face Tracking Guards now finds gesture layers in Gesture controllers when VRCFury is installed: the avatar descriptor's Gesture, and the ones a VRCFury Full Controller or Modular Avatar Merge Animator merges into Gesture. VRCFury moves the layers that animate more than bones, like face blendshapes, to FX when it builds the avatar, so they fought face tracking without a guard. Only those layers are listed. One that also poses the hands is kept in Gesture too, and its tooltip says that a guard pauses the hand pose as well. VRChat recommends FX for face animations, so setting those controllers to FX is still cleaner.
- Bake Guards works on every controller with unguarded layers, not only the avatar's own FX: the descriptor's FX or Gesture, and the controllers VRCFury Full Controllers and Modular Avatar Merge Animators merge. Each gets a `(FT Guards)` copy, and the avatar's reference switches to it. Restore Original switches them all back. A controller used through an override controller still can't be baked.
- Fixed: entering play mode could stop with "Can't create asset because path is empty" when a play mode tool built the avatar while Unity's asset editing was paused. Each build now gets its own folder that's never reused. Avatars named like `CON` or `AUX`, which Windows doesn't allow as folder names, build too, and a folder that still can't be created stops the build with a clear message.

## [2.0.5] - 2026-11-02
- AAO Trace And Optimize with Optimize BlendShape on works from Avatar Optimizer 1.9.21, which reads native face tracking from the avatar descriptor and keeps its blendshapes, including the ones Blendshape Fixes, Face Tracking Emulation and tongue steps drive. With older versions the build still stops. Blendshapes that don't move anything, like an empty `vrc.v_sil`, are still removed and cleared from the descriptor, which doesn't change how the avatar looks.

## [2.0.4] - 2026-11-01
- New: **Eyes > Rotation** on the Face Tracking component, for avatars whose eye gaze rotates the eye bones. **Humanoid Rig** sets the uploaded avatar's Looking Up/Down/Left/Right from the rig's humanoid eye limits, times the multipliers 1.x's Eye Rotation layer used (up x2.8, down x3.5, in and out x2), so the eyes turn as far as they did with 1.x. **Keep Existing**, the default, uses the descriptor's own. The inspector shows the range in degrees, and holding the arrows next to it turns the eyes in the Scene view.
- New: the Upgrade to 2.0 window offers **Use Humanoid Rig**, since 1.x usually turned the eyes further than the descriptor does.
- The Face Tracking inspector's Lip Sync & Eyes card is split into **Lip Sync** and **Eyes**. Viseme Dampening is no longer under Advanced: it's **Dampening** in the Lip Sync card, with its amount right below.

## [2.0.3] - 2026-11-01
- Fixed: the 1.x `!Pawlygon - Facetracking Blendshapes Overrides` prefab some Pawlygon avatars come with wasn't detected. It drives the avatar's fix shapes (like `MouthSmileLeft-MouthUpperUpLeft`) from 1.x face tracking parameters, so it played on top of the Blendshape Fixes component. It's now handled like the 1.x Blendshape Fixes: listed in the Upgrade to 2.0 window and the Face Tracking inspector with a Disable button, and each build asks to remove it.
- The Upgrade to 2.0 window no longer offers to build a test copy. Its last step now points to the new components' inspectors.

## [2.0.2] - 2026-10-31
- New: tongue steps. Avatars with two tongue step blendshapes (like SRanipal's `Tongue_LongStep1` and `Tongue_LongStep2`, or `TongueOutStep1` / `TongueOutStep2`) now play both as the tongue comes out: the first step over the first half, the second over the rest. Before, TongueOut drove only one of them. The steps are driven by native face tracking expressions, with no animator or parameters.
- New: **Tongue Mode** on the Face Tracking component, shown for avatars with tongue steps. When the avatar also has a `TongueOut` blendshape, Auto keeps TongueOut, and the inspector offers to switch to the steps.
- Face Tracking Emulation's Tongue Pulled In by Funnel works on tongue steps too.
- Fixed: avatars with both Unified Expressions and ARKit blendshapes got a mix of the two. Keys matched through a shared name picked whichever came first on the mesh, so an avatar with its ARKit shapes listed first smiled with `mouthSmileRight` and lowered its brows with `browDownRight` instead of its Unified Expressions `MouthSmileRight` and `BrowDownRight`, and fix shapes made for the Unified Expressions ones played on top. Unified Expressions now always comes first. ARKit blendshapes only fill in keys with no Unified Expressions match, and not when they'd also move a key that already has one (like `mouthSmileRight` for MouthCornerSlantRight next to `MouthCornerPullRight`): those keys are left unmapped, with a note in the inspector. Mapping an ARKit blendshape by hand still works.

## [2.0.1] - 2026-10-31
- Fixed: the Face Tracking Parameters inspector flagged every closing parenthesis in a manual expression as "Unexpected ')'". Only the inspector was affected: the expressions were uploaded and worked in VRChat.

## [2.0.0] - 2026-10-30
Native face tracking for the VRChat Avatars SDK 3.10.6. Everything is applied to the uploaded copy of the avatar, without changing it in the scene. See the betas below for the details.
- Requires the VRChat Avatars SDK 3.10.6 or newer (the release, no longer the beta). Tested with VRChat Avatars SDK 3.10.6 and VRCFury 1.1436.0.
- The `!Pawlygon - Face Tracking` prefab: Face Tracking, Face Tracking Parameters, Face Tracking Guards, Blendshape Fixes, Pupil Emulation and Face Tracking Emulation.
- Upgrading from 1.x: an Upgrade to 2.0 window and a step by step guide in the README.
- New: the Face Tracking inspector warns when one of the 1.x controllers is set directly in the avatar descriptor's layers, like the Eye Rotation controller in Additive. It hands the eyes over to animation while eye tracking is on, which stops native eye tracking from rotating them. **Clear** sets the layer back to VRChat's default.
- The 1.x OSC prefabs, animators and animations are still included in `Deprecated/` for avatars that keep using VRCFaceTracking.

## [2.0.0-beta.9] - 2026-10-29
- New: the 1.x Blendshape Fixes from Pawlygon Unity Tools is detected like the 1.x face tracking prefab. The Face Tracking and Blendshape Fixes inspectors show it with a Disable button, and builds ask to remove it.
- New: a step by step guide for upgrading from 1.x in the README.
- New: an **Upgrade to 2.0** window opens when a scene with a 1.x setup is open, listing what's left on each avatar: removing the 1.x prefabs, adding the new prefab and building a test copy. It opens once per scene and session, can be turned off for the project, and is also under Tools > !Pawlygon > Face Tracking > Upgrade from 1.x.
- Fixed: an empty **In Menu** in Face Tracking Guards put the Disable Gestures toggle in a Face Tracking submenu anyway. It now goes in the main menu.

## [2.0.0-beta.8] - 2026-10-25
- Works with VRCFury's new rule that a mesh can be configured for face tracking in only one place (the avatar descriptor or one Full Controller). Auto mesh mode leaves meshes a VRCFury Full Controller configures to VRCFury, and the inspector lists them. A Manual mesh that a Full Controller also configures stops the build with a message naming the Full Controller.
- Tested with VRChat Avatars SDK 3.10.6-beta.3 and VRCFury 1.1434.1-beta.13.

## [2.0.0-beta.7] - 2026-10-23
- Fixed Face Tracking Parameters replacing the forwarded parameters of VRCFury Full Controllers. When a Full Controller forwards a face tracking parameter its own animator reads, its expression is kept; manual entries still replace it.
- Internal: one place decides which layers Face Tracking Guards guards, used by Bake Guards and the inspector. No change in behavior.

## [2.0.0-beta.6] - 2026-10-20
- Face Tracking Guards only drives `FacialExpressionsDisabled`, `EyeTrackingActive` and `LipTrackingActive`, like 1.x, and no longer adds guards to the merged FX controller during the build. VRCFury and Modular Avatar don't always clone animators fully, so editing their layers could reach the originals. Guards baked by Unity Tools' FX Gesture Checker or other add-ons keep working, and each parameter is only driven when an animator reads it.
- New **Bake Guards** in the Face Tracking Guards inspector: writes the guards into a copy of the FX controller and makes it the avatar's FX controller, without changing the original. **Restore Original** switches back.
- The **Disable Gestures** menu toggle is always added when gestures are driven, and starts on by default (new **Disabled By Default** option), like 1.x. The Disable Gestures Toggle option is gone.
- The Face Tracking Guards inspector shows which gesture and blink layers are guarded, and warns about the ones that aren't.
- New **Remove Fake Pupils** in the Pupil Emulation inspector: empties the fake pupil layers of Face Tracking Extras and Pawlygon Custom Animations prefabs, which Pupil Emulation replaces.
- The Face Tracking inspector lists what every tracking key is mapped to, with search and filters, and keys can be mapped to another blendshape (or left unmapped) by hand. Unmapped keys with a similarly named blendshape, like a misspelling, get a one-click suggestion.
- Fewer forwarded parameters, which count toward the face tracking performance rank: Face Tracking Parameters only forwards the face tracking parameters an animator layer actually reads (the inspector lists the ones it skips), and Pupil Emulation uses one per eye for real pupil tracking instead of one per pupil blendshape.
- Face Tracking Parameters' manual expressions: the + button opens a searchable list of tracking keys, which also finds them by their ARKit and other names, and inserts at the cursor. A new ƒ button inserts abs(), min(), max(), clamp(), parentheses and operators.
- The VRCFury version that keeps face tracking blendshapes is detected with an assembly version define instead of the Package Manager.

## [2.0.0-beta.5] - 2026-10-19
- The face tracking setup (meshes, blendshape sets, visemes, eyelids, and the Blendshape Fixes and Face Tracking Emulation expressions) is written to the avatar descriptor before Modular Avatar and VRCFury run, so tools running in between can see which blendshapes face tracking uses.
- The FX layers, parameters and menu toggle the components add (Pupil Emulation, the guard drivers, Disable Gestures) are merged by VRCFury as a Full Controller, or by Modular Avatar when VRCFury isn't installed, instead of being written into the merged FX controller afterwards.
- Face Tracking Guards and Pupil Emulation now need VRCFury (1.935.0 or newer) or Modular Avatar (1.9.0 or newer). The avatar's own animators are no longer copied by this package, only edited after one of those tools made build copies of them: copying the controller file could keep references to the originals.
- Face Tracking Guards decides which drivers to add from the controllers that will be merged into FX, the same ones its inspector shows. The guards themselves are still added to the merged gesture and blink layers.
- VRCFury's Blendshape Optimizer is allowed from VRCFury 1.1434.1-beta.2, which keeps the blendshapes native face tracking uses. With older VRCFury versions the build still stops.
- The build stops when AAO Trace And Optimize would remove the face tracking blendshapes (Optimize BlendShape on). AAO doesn't know about native face tracking yet.
- VRCFury's Blendshape Link and Advanced Visemes (1.1434.1-beta.2) see the face tracking setup, since it's written before VRCFury runs.
- Fixed avatars whose FX controller Modular Avatar merges (without VRCFury) failing to build with "stored inside another asset, so it can't be copied".

## [2.0.0-beta.4] - 2026-10-19
- Works with the public VRChat Avatars SDK face tracking beta: requires 3.10.6-beta.1 or newer instead of the closed beta's 3.11.0.

## [2.0.0-beta.3] - 2026-10-14
- New look for the Pawlygon tag in the component inspectors, drawn smoothly at any display scale.

## [2.0.0-beta.2] - 2026-10-10
- New Pupil Emulation component in the `!Pawlygon - Face Tracking` prefab: on headsets without pupil tracking, the pupils drift gently and react to blinks while eye tracking is active, then hand over to real pupil tracking when the headset has it (per eye on avatars with left/right pupil blendshapes).
  - Mood reactions, on by default: wide eyes constrict the pupils, a frown on both sides dilates them.
  - Fake pupil layers already in the avatar's animators (generated by Pawlygon Unity Tools' Face Tracking Extras, or made by hand) are emptied in the uploaded copy and listed in the inspector.
- New Face Tracking Emulation component in the prefab: fills in shapes from related ones for trackers that don't send them, and limits shapes that fight each other. Emulations only add to the tracked value. Driven by native face tracking expressions, without animators or synced parameters.
  - On by default: tongue opens jaw, brows up with wide eyes, brows down with squint, and the 1.x limits (lip funnel relaxed by chin raise, mouth raisers relaxed by a closed mouth, tongue pulled in by the lip funnel).
  - Optional: angry brows, sad brows, and further limits (lips relaxed by the funnel, jaw and frown reduced by sideways mouth movement, lip suck relaxed by a closed mouth).
- Face Tracking Guards drives `EyeTrackingActive` and `LipTrackingActive` whenever an animator reads them (e.g. Face Tracking Extras or 1.x custom animations), even with Blinking off. Blinking now only decides whether blink layers get guards.
- Guards no longer treat this package's own animator layers as blink or gesture layers.
- Inspector notes wrap instead of running off the inspector.

## [2.0.0-beta.1] - 2026-10-10
Native face tracking for the VRChat Avatars SDK face tracking beta. Everything is applied at build time, without changing the avatar in the scene.
- New `!Pawlygon - Face Tracking` prefab with four components:
  - Face Tracking: sets up native face tracking on the avatar descriptor (meshes, blendshape mapping, visemes, eyelids, eye gaze).
  - Face Tracking Parameters: feeds FT/v2 and OSCm/Proxy parameters used by existing animators from native face tracking.
  - Face Tracking Guards: pauses gesture expressions and blink animations while face / eye tracking is active, with a Disable Gestures menu toggle.
  - Blendshape Fixes: drives anti-clipping fix shapes like MouthSmileLeft-EyeClosedLeft.
- Detects the 1.x OSC prefab and offers to remove it from the build.
- Build Test Copy in the Hierarchy context menu (!Pawlygon > Face Tracking).
- Fixed compiler warnings in the Threshold Editor and Clean OSC tools.
- Requires a VRChat Avatars SDK with native face tracking (3.11.0 beta or newer).
- The 1.x OSC prefabs, animators and animations moved to `Deprecated/` and are still included for avatars using VRCFaceTracking. Existing references keep working.

## [1.7.1] - 2025-04-08
- Added Modular Avatar Prefab Vartiants (ZenithVal Contribution).

## [1.7.0] - 2026-02-14
- Complete rework on OSCmooth generation. Should have better performance and Improved smoothing for remote users over 90 fps.

## [1.6.1] - 2025-08-02
- Fix ARKit Prefab VRCFury error.

## [1.6.0] - 2025-08-02
- Initial changes for Azmidi's OSCmooth Multi Driver implementation. This completely removes Binary Encoding on Avatar and uses Binaries directly from VRChat.
- Fixed Local Smoothing and removed remote frame time smoothing, will rework this on future v2.0.


## [1.5.8] - 2025-02-03
- Fix ARKit Smoothing parameters names and prefab.

## [1.5.7] - 2025-01-25
- Include back CleanOSC script since it seems to be still relevant.

## [1.5.6] - 2025-01-23
- Fix CheekSquintLeft/Right Blendtrees to be enabled with LipTrackingActive instead of EyeTrackingActive.

## [1.5.5] - 2025-01-19
- Fix ThresholdEditor to use newer compiled FX.
- Made Unified Expressions prefab to user newer FX/Additive/Parameters
- Removed CleanOSC script since it's not an issue anymore.
- Removed Installer script, coming back later on.

## [1.5.4] - 2025-01-18
- MouthTightenerStretchLeft had a different logic then I was expecting, negative means Stretch, positive means Tightener. It's now correct.
- Added back negative binary from BrowExpressionRight that was missing on 1.5.3

## [1.5.3] - 2025-01-17
- Tightener and Stretch have been merged into a single combined parameter MouthTightenerStretchLeft. 
- CheekSquint Right/Left is now their own parameters, before they were being mapped with Smile Right and Left
- Reworked OSCmooth_Gen layer to only enable smoothing and direct drive when the related Tracking is also active.
- Added [Frame Time Detection](https://vrc.school/docs/Other/Advanced-BlendTrees/#7229acb83ba7465dbd50a2236b134031) on smoothing layer for Local and Remote
- Fixed Empty name animations generated by OSCmooth.
- Merged Local Smoothness controller directly into actual FX/Additive controller.
- Total Parameters used increased from 160 to 162.

## [1.4.4] - 2024-11-02
- Fix commit missing file for 1.4.3.

## [1.4.3] - 2024-11-02
- Add small deadzone from 0 to 0.3 on tongue out.

## [1.4.2] - 2024-08-07
- Remove VRCFury Reorder Menu Item component from prefabs, was causing issues on some scenarios.

## [1.4.0] - 2024-08-07
- Added a new menu to control internal thresholds for all parameters, this is an advanced feature for users. You can find it under the menu Tools> !Pawlygon> Threshold Editor. Please read the Help and Warnings tooltips before using it.

## [1.3.4] - 2024-07-19
- Temporaly remove Gesture State controller layer components.There was an issue that would make the parameter reset to enabed when swapping worlds. I will reimplement this feature in the future. 
- Gesture Disabled is active by default but now should be saved when disabled.

## [1.3.3] - 2024-07-18
- Normalize Eye Brow thresholds.

## [1.3.2] - 2024-06-26
- Add VRCFury Reorder menu Item to force VRCFT menu to be first from the right.

## [1.3.1] - 2024-06-26
- Remove Mouth Closed Limiter based on Jaw open, seemed to be causing issues.

## [1.3.0] - 2024-06-26
- Initial Release