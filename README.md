# Pawlygon VRC Facetracking
Face tracking for avatars with Unified Expressions blendshapes, using VRChat's native face tracking.

[![Build Release](https://github.com/PawlygonStudio/VRC-Facetracking/actions/workflows/release.yml/badge.svg)](https://github.com/PawlygonStudio/VRC-Facetracking/actions/workflows/release.yml)

## Requisites
* Unity 2022.3 with the VRChat Avatars SDK 3.10.6 or newer, which has native face tracking
* Avatar with [Unified Expression Blendshapes](https://docs.vrcft.io/docs/tutorial-avatars/tutorial-avatars-extras/unified-blendshapes) (ARKit names are matched too)  
  → See the full list of [Supported UE Blendshapes](./UEBlendshapes.md)
* [VRCFury](https://vrcfury.com) (1.935.0 or newer) or [Modular Avatar](https://modular-avatar.nadena.dev) (1.9.0 or newer) for Face Tracking Guards, the Visemes menu and Pupil Emulation: they merge the animator layers, parameters and menu toggles those components add. The rest works without either.

## How to use it
Coming from 1.x? Follow [Upgrading from 1.x](#upgrading-from-1x).

1. Import Pawlygon VRC Facetracking using [VRChat Creator Companion](https://vcc.pawlygon.net/) or import the [unity package manually](https://github.com/PawlygonStudio/VRC-Facetracking/releases/latest).
2. Drag `Packages/Pawlygon - VRC Facetracking/Prefabs/!Pawlygon - Face Tracking` anywhere inside your avatar.
3. Upload. That's it.

Everything is applied to the copy of the avatar the SDK uploads, the same way VRCFury works: your avatar, its descriptor and its animators in the scene aren't changed. To see the result without uploading, right-click the avatar in the Hierarchy and choose **!Pawlygon > Face Tracking > Build Test Copy**.

The prefab contains these components. Each one shows what it will do in its inspector, and they're described in detail under [Components](#components):

| Component | What it does |
|---|---|
| **Face Tracking** | Sets up native face tracking on the avatar descriptor: meshes, blendshape mapping, visemes, eyelids and eye gaze. Adds a **Visemes** menu to turn visemes down while face tracking is active. |
| **Face Tracking Parameters** | Keeps animators made for OSC face tracking working by feeding their `FT/v2/...` parameters from native face tracking. |
| **Face Tracking Guards** | Pauses gesture expressions and blink animations while face / eye tracking is active, with a **Disable Gestures** menu toggle. |
| **Blendshape Fixes** | Drives the fix shapes that prevent clipping when two shapes combine, like `MouthSmileLeft-EyeClosedLeft`. |
| **Pupil Emulation** | Pupils that move on their own, with the headset's pupil tracking on top when it has it, and a menu toggle for each. |
| **Face Tracking Emulation** | Fills in shapes some trackers don't send (e.g. brows from the eyelids), and relaxes shapes that fight each other. |

### Upgrading from 1.x
1.x drove face tracking over OSC with VRCFaceTracking. 2.0 uses VRChat's native face tracking instead, so the 1.x prefabs come off and one new prefab goes on. Most of your other Pawlygon setup keeps working.

1. **Update your packages** in the VRChat Creator Companion: the VRChat Avatars SDK (with native face tracking), Pawlygon VRC Facetracking 2.x, VRCFury or Modular Avatar, and Pawlygon Unity Tools if you use it.
2. **Remove the 1.x face tracking prefab**, `!Pawlygon - VF Facetracking Controller - …` or `!Pawlygon - MA Facetracking Controller - …`. It can't run together with native face tracking.
3. **Remove the 1.x Blendshape Fixes prefab**, `!Pawlygon - Blendshape Fixes` or the avatar's own `!Pawlygon - Facetracking Blendshapes Overrides`, if the avatar has one. The [Blendshape Fixes](#blendshape-fixes) component replaces it.
4. **Add** `Packages/Pawlygon - VRC Facetracking/Prefabs/!Pawlygon - Face Tracking` anywhere inside the avatar.
5. **Check the inspectors** of the new prefab's components. Each one tells you what's left to do:
   * **Face Tracking**: the Tracking Keys list shows what every key is mapped to. Fix any key that's mapped wrong or missing.
   * **Eye gaze**: with 1.x an animator layer turned the eyes. With 2.0 VRChat turns them itself, only as far as the descriptor's Eye Look section allows, which is usually less. Set Face Tracking's **Eyes > Rotation** to **Humanoid Rig** to get the range 1.x had, or change Looking Up, Down, Left and Right in the descriptor.
   * **Face Tracking Guards**: FX controllers already guarded with Unity Tools' FX Gesture Checker keep working as they are. For layers without guards, use [Bake Guards](#face-tracking-guards).
   * **Pupil Emulation**: Face Tracking Extras and Pawlygon Custom Animations prefabs bring fake pupil layers it replaces. They play on top of Pupil Emulation until they're removed: click **Remove Fake Pupils**, and untick Fake Pupil Dilation in Face Tracking Extras before generating it again.
6. **Upload.** Everything is applied to the uploaded copy, so the avatar in the scene doesn't change.

When a scene with a 1.x setup is opened after updating, an **Upgrade to 2.0** window opens with these steps for each avatar in it, with buttons for each one (also under **Tools > !Pawlygon > Face Tracking > Upgrade from 1.x**).

Steps 2 and 3 don't have to be done by hand: while either 1.x prefab is still on the avatar, the Face Tracking inspector lists it with a **Disable** button (it's tagged EditorOnly, undoable), and each build asks whether to remove it from that upload.

**What keeps working:** Face Tracking Extras (ears, tail and the rest), Pawlygon Custom Animations, and your own animations made for 1.x. [Face Tracking Parameters](#face-tracking-parameters) feeds their `FT/v2/...` parameters from native face tracking, and Face Tracking Guards keeps driving `EyeTrackingActive` and `LipTrackingActive` for them.

**If you set up 1.x by hand** instead of with the prefab, also remove the `FT/v2/...` parameters from your avatar's Expression Parameters: native face tracking doesn't need them, and they use synced bits.

### Generated files
Builds save the assets they generate (the animator layers, menu and parameters the components add) in a `Packages/net.pawlygon.facetracking.temp` package in your project. It's safe to delete, and you can leave it out of version control.

Controllers made by **Bake Guards** (`<name> (FT Guards).controller`) and by **Remove Fake Pupils** (`<name> (No Fake Pupils).controller`) aren't build files: they're saved next to the original controller, or in `Assets/Pawlygon Face Tracking` when the original is in a package, and used by the avatar, so keep them.

## Components

### Face Tracking
Sets up native face tracking on the avatar descriptor when the avatar is built: which meshes are tracked, which blendshape each tracking key drives, lip sync, eyelids and eye gaze. It replaces any face tracking setup already on the descriptor. The inspector shows what every tracking key is mapped to, and lets you change it (see below). Warnings are listed at the top, and one about a single setting also shows as an icon next to it.

| Setting | Default | What it does |
|---|---|---|
| Mesh Mode | Auto | **Auto** picks every mesh with face tracking blendshapes, except the ones a VRCFury Full Controller configures for face tracking, which VRCFury sets up itself. **Manual** uses the Meshes list (up to 16). |
| All Tracking Keys | On | Maps every tracking key. Off limits the avatar to eye look and eyelids. Pupil Emulation's pupil tracking and mood reactions, and Face Tracking Emulation, need it. |
| Tongue Mode | Auto | Only shown for avatars with tongue step blendshapes, like `Tongue_LongStep1` and `Tongue_LongStep2`. **Steps** plays them one after the other as the tongue comes out: the first step over the first half, the second over the rest. **TongueOut** maps a single `TongueOut` blendshape. **Auto** uses TongueOut when the avatar has that blendshape, and the steps otherwise. |
| Tongue Morphs | Auto | Only shown for avatars with tongue morph blendshapes: `TongueUpRightMorph`, `TongueUpLeftMorph`, `TongueDownRightMorph`, `TongueDownLeftMorph` (or SRanipal's `Tongue_UpRight_Morph` spelling). They correct the tongue pointing two ways at once, and face tracking has no key for them. **Auto** drives each by its two direction keys multiplied, like `TongueUp * TongueRight`, following those keys' multipliers. **Off** leaves them alone. A manual fix for the same blendshape in Blendshape Fixes keeps driving it. |
| Lip Sync > Mode | Face Tracking Visemes | **Face Tracking Visemes** switches lip sync to the face tracking viseme mode, reusing the avatar's viseme blendshapes. **Keep Existing** leaves lip sync as it is. |
| Lip Sync > Dampening | None | How visemes and mouth tracking are blended: **Dampen Tracking** lets active visemes dampen mouth tracking, **Dampen Visemes** the other way round. **Amount** sets how much. Needs face tracking visemes and All Tracking Keys. |
| Visemes Menu | On | Adds a **Visemes** submenu to the avatar's menu, see below. Needs lip sync set to face tracking visemes, and VRCFury or Modular Avatar. |
| Visemes Menu > Default Level | Full | The level the menu starts on. The pick is saved. |
| Visemes Menu > In Menu | `Face Tracking` | Submenu of the avatar's main menu that gets the Visemes submenu. Created if missing. Leave empty to put it in the main menu. |
| Visemes Menu > Menu Name | `Visemes` | What the submenu is called in the menu. Empty uses the default. |
| Visemes Menu > Level Names | `Full`, `Medium`, `Low`, `Off` | What each level is called in the submenu, for example to translate them. An empty one uses its default. |
| Eyes > Eyelids | Face Tracking | **Face Tracking** drives the eyelids with the `EyeClosed` blendshapes. **Keep Existing** leaves the descriptor's eyelid setup. |
| Eyes > Gaze | Auto | **Auto** uses **Both** with `EyeLook` blendshapes and eye bones set up in the descriptor's Eye Look, **Face Tracking** with only the blendshapes, **Bone Rotation** with only the bones, and leaves it unchanged with neither. |
| Eyes > Rotation | Keep Existing | How far the eye bones turn, when Gaze rotates them. **Keep Existing** uses the Looking Up/Down/Left/Right from the descriptor's Eye Look section. **Humanoid Rig** works them out from the rig's humanoid eye limits, times the multipliers 1.x used (up x2.8, down x3.5, in and out x2), so the eyes turn as far as they did with 1.x. Only the uploaded avatar gets them. It also changes how far the eyes turn for people without eye tracking. Hold the arrows next to it to preview either one in the Scene view. |

Blendshapes are matched by their Unified Expressions names, and by the ARKit and other aliases the VRChat SDK knows. The **Tracking Keys** list is a table of every key with its blendshape and multiplier. It has a search, an All / Unmapped / Edited filter and a filter per face region, and scrolls inside a fixed height. Click a key's blendshape to pick another one, or None to leave it unmapped; the reset button goes back to the automatic match. When an unmapped key has a blendshape with almost the same name (e.g. a misspelled `EyeContsrictLeft`), it's suggested next to the key.

Each mapped key has a **multiplier** at the end of its row, for blendshapes that look wrong at full strength: 1 is full, 0.8 stops the blendshape at 80%, and values above 1 (up to 10) make it reach full sooner. It's the Multiplier column of the descriptor's blendshapes set, and it's kept for blendshapes that Blendshape Fixes, Face Tracking Emulation, tongue steps and Pupil Emulation drive instead of the set. The row above the list sets the multiplier of every key shown, so pick a face region, search or filter first. Keys with a multiplier other than 1 count as Edited.

**Visemes menu.** The submenu has four levels: **Full**, **Medium** (67%), **Low** (33%) and **Off**. The level applies while face tracking is active, so visemes don't play at full strength on top of the tracked mouth. Without a tracker they always play in full, whatever the level, so the avatar never ends up with a mouth that doesn't move. Turning a level's toggle off goes back to Full.

When the avatar is built, the visemes get a blendshapes set of their own (`Pawlygon Visemes`), and an animator layer changes that set's weight with VRChat's blendshapes set weight. The rest of the face tracking setup isn't touched, and with Visemes Menu off the avatar builds with the single base set. The level picked in the menu isn't synced. The level in effect is worked out on the owner's side and synced, 2 bits.

### Face Tracking Parameters
Keeps animators made for OSC face tracking working, such as Pawlygon Unity Tools' Face Tracking Extras or your own custom animations: their face tracking parameters are fed from native face tracking instead of VRCFaceTracking.

| Setting | Default | What it does |
|---|---|---|
| Auto-detect | On | Forwards every known face tracking parameter (`FT/v2/...`, `OSCm/Proxy/FT/v2/...`) an animator layer reads, including in the controllers VRCFury and Modular Avatar merge. Parameters a controller declares but never uses aren't forwarded; the inspector lists them. |
| Manual | Empty | Extra parameters to forward: an animator parameter and an expression of tracking keys, combined with `+ - * /`, `abs()`, `min()`, `max()` and `clamp()` (e.g. `JawRight - JawLeft`). The result is clamped to -1..1. An entry with the same name as a detected parameter replaces it. The **+** button inserts a tracking key at the cursor: type to search, also by ARKit and other names (e.g. `MouthSmile` finds `MouthCornerPull`). **ƒ** inserts a function or operator. |

Each forwarded parameter counts toward the avatar's face tracking performance; the inspector shows a rank (Excellent up to 10, Good up to 20, Medium up to 30, Poor up to 40). No synced parameters are added.

### Face Tracking Guards
Stops hand gestures and blink animations in the FX controller from fighting face tracking, the same way 1.x did. Guards in the FX controller pause gesture-driven expression layers while `FacialExpressionsDisabled` is on, and blink layers while `EyeTrackingActive` is on. This component drives those parameters from native face tracking and the **Disable Gestures** toggle. Building the avatar never changes its animators.

The guards themselves are part of the controller. Avatars set up with Pawlygon Unity Tools' FX Gesture Checker, or with face tracking add-ons using the same parameters, already have them. The inspector lists the gesture and blink layers it finds and whether each one is guarded. For the ones that aren't, **Bake Guards** writes the guards into a copy of each controller that has them (`<name> (FT Guards).controller`) and makes the avatar use the copy: in its descriptor, or in the VRCFury Full Controller or Modular Avatar Merge Animator that merges it. The original files aren't changed, and **Restore Original** switches back to them. A controller used through an override controller can't be copied, so it needs guards added by hand.

With VRCFury, gesture layers in a Gesture controller count too when they animate the face: VRCFury moves layers that animate more than bones to FX when it builds the avatar. VRChat recommends FX for face animations, so setting those controllers to FX is cleaner. A layer that also poses the hands is kept in Gesture as well, and its guard pauses the hand pose while face tracking is on.

| Setting | Default | What it does |
|---|---|---|
| Gestures | On | Drives `FacialExpressionsDisabled` to pause guarded gesture layers. |
| Disable With Face Tracking | On | Also pauses gestures while VRChat's `UserFaceTracking` is on, whatever the toggle says. |
| Disabled By Default | On | The **Disable Gestures** menu toggle starts on, so gestures stay paused until it's turned off, like 1.x. Its state is saved. |
| Toggle Name | `Disable Gestures` | What the toggle is called in the menu, for example to translate it. Empty uses the default. |
| In Menu | `Face Tracking` | Submenu of the avatar's main menu that gets the **Disable Gestures** toggle. Created if missing. Leave empty to put the toggle in the main menu. |
| Blinking | On | Includes blink layers when baking guards. |
| Layer lists | Empty | Which layers Bake Guards guards: expression layers left out, gesture layers added anyway, and blink layers left out or added, by name. Set from the inspector's layer list. |

Each parameter is only driven when a layer of an animator reads it, so avatars don't pay for unused synced bits: `FacialExpressionsDisabled`, `EyeTrackingActive` and `LipTrackingActive` (e.g. for Face Tracking Extras or 1.x custom animations). A controller that only declares one of them doesn't count. They're set by the avatar's owner and synced, 1 bit each.

### Blendshape Fixes
Drives fix shapes: helper blendshapes that prevent clipping while two face tracking shapes are active together, like `MouthSmileLeft-EyeClosedLeft`. Each fix follows the same tracking keys as the shapes it fixes, straight from face tracking, without animators.

| Setting | Default | What it does |
|---|---|---|
| Auto-detect | On | Drives every blendshape named after the face tracking shapes it fixes, joined with `-` (e.g. `MouthSmileLeft-EyeClosedLeft`, `LipFunnel-LipPucker`). |
| Combine | Average | How the fixed shapes are combined into the fix shape's value: **Average**, **Minimum**, **Multiply** or **Maximum**. |
| Excluded | Empty | Detected fixes left undriven, by blendshape name. |
| Manual | Empty | Extra fixes: a fix blendshape and the blendshapes it fixes, separated by commas. An entry with the same blendshape as a detected fix replaces it. |

### Pupil Emulation
Gives the pupils life, with or without pupil tracking. While eye tracking is active, the pupils drift gently and react to every blink: they reopen wide, tighten, then settle. When the headset tracks pupils, that plays on top, per eye when the avatar has left/right pupil blendshapes. The menu gets a **Pupil Tracking** and a **Pupil Emulation** toggle, both on to start with, so either can be turned off in game.

When the avatar is built, the `EyeDilation` / `EyeConstrict` blendshapes are taken over from native face tracking and driven by an FX layer. Remove the component to keep native pupil tracking only.

| Setting | Default | What it does |
|---|---|---|
| Idle Drift: Dilation Min / Max | 0 / 10 | Range of `EyeDilation` during the idle drift. |
| Blink Reflex: Peak Dilation | 70 | `EyeDilation` right after the eyes reopen from a blink. |
| Blink Reflex: Constriction | 50 | `EyeConstrict` at the tightest point of the reflex. |
| Blink Reflex: Duration | 1.8 s | Time for the reflex to settle back to the idle drift. |
| Blink Reflex: Closed Below / Reopened Above | 0.15 / 0.35 | Eyelid values (0 closed, 0.75 normally open) that count as a blink and as reopened. The gap stops noisy tracking from triggering false reflexes. |
| Mood Reactions | On | Wide eyes constrict the emulated pupils and a frown on both sides dilates them. |
| Mood Reactions: Wide Eyes Constrict / Frown Dilation | 70 / 70 | How much each adds. |
| Menu Toggles: Pupil Tracking | On | Adds the **Pupil Tracking** toggle. Off in the menu ignores the pupil size the headset reports. Needs All Tracking Keys. |
| Menu Toggles: Pupil Emulation | On | Adds the **Pupil Emulation** toggle. Off in the menu stops the emulated pupil movement. |
| Menu Toggles: names | `Pupil Tracking`, `Pupil Emulation` | The field next to each toggle is what it's called in the menu. Empty uses the default. |
| Menu Toggles: In Menu | `Face Tracking` | Submenu of the avatar's main menu that gets the toggles. Created if missing. Leave empty to put them in the main menu. |

Pupil tracking and mood reactions need All Tracking Keys. Each menu toggle is synced, 1 bit. The layer is gated by `EyeTrackingActive`, which is shared with Face Tracking Guards (1 synced bit), and adds a few forwarded parameters: the eyelids, one per eye for pupil tracking (one in all when both eyes share their pupil blendshapes), and two for mood reactions.

Fake pupil layers avatars bring from 1.x, the one Face Tracking Extras generated or one made by hand, animate the same pupil blendshapes, so they play on top of Pupil Emulation until they're removed. A layer counts when it animates nothing but pupil blendshapes, reads face or eye tracking parameters, and doesn't react to hand gestures. Building the avatar doesn't change its animators, so the inspector lists them under **Fake Pupil Layers** with a warning, and the build logs one too. **Remove Fake Pupils** empties them: in their controller (with undo) when it's in `Assets`, or in a copy the avatar switches to (`<name> (No Fake Pupils).controller`) when it's in a package. Untick Fake Pupil Dilation in Face Tracking Extras before generating again, or it comes back.

### Face Tracking Emulation
Fills in face tracking shapes from related ones, for trackers that don't send them (e.g. brows from the eyelids on eye-only trackers), and relaxes shapes that fight each other. Emulations only ever add to the tracked value, so they never override real tracking. When the avatar is built, each affected blendshape is driven by one native face tracking expression instead of its plain mapping, without animators or synced parameters. The inspector lists every rewritten blendshape; hover a row to see its expression.

Emulations, each with an amount:

| Emulation | Default | Amount | What it does |
|---|---|---|---|
| Tongue Opens Jaw | On | 0.25 | Sticking the tongue out opens the jaw a little. |
| Brows Up With Wide Eyes | On | 0.33 | Opening the eyes wide raises the brows. |
| Brows Down With Squint | On | 0.67 | Squinting lowers the brows. |
| Angry Brows | Off | 1 | Sneering or raising the chin lowers the brows. |
| Sad Brows | Off | 1 | Frowning with both mouth corners raises the inner brows, less while the mouth is closed. |

Limits:

| Limit | Default | What it does |
|---|---|---|
| Funnel Relaxed by Chin Raise | On | Raising the chin relaxes the lip funnel. |
| Raisers Relaxed by Closed Mouth | On | A closed mouth relaxes the upper and lower mouth raisers. |
| Tongue Pulled In by Funnel | On | Funneling the lips pulls the tongue back in. Avoids false tongue out on some trackers. |
| Lips Relaxed by Funnel | Off | Funneling relaxes the upper lip raise, lower lip down and pucker. |
| Jaw Reduced by Mouth Sideways | Off | Moving the mouth sideways reduces the jaw's sideways movement. |
| Frown Reduced by Mouth Sideways | Off | Moving the mouth sideways reduces the frown on that side. |
| Lip Suck Relaxed by Closed Mouth | Off | A closed mouth relaxes the lip suck. |

Rules whose blendshapes the avatar doesn't have are skipped. Needs All Tracking Keys. The expressions count toward VRChat's per-avatar face tracking expression budget; with every rule on it stays within it.

## Known issues
* **Blendshape optimizers** that don't know about native face tracking would remove its blendshapes, so the build stops when one is on the avatar:
  * VRCFury's Blendshape Optimizer needs VRCFury 1.1434.1 or newer, which keeps them.
  * AAO Trace And Optimize with Optimize BlendShape on needs Avatar Optimizer 1.9.21 or newer, which keeps them. It still removes blendshapes that don't move anything, like an empty `vrc.v_sil`, and clears them from the descriptor.
* **VRCFury Full Controllers with face tracking** (VRCFury 1.1434.1 or newer): VRCFury allows a mesh to be configured for face tracking in only one place, on the avatar descriptor or in one Full Controller. Auto mesh mode leaves those meshes to VRCFury; a mesh in the Manual list that a Full Controller also configures stops the build with a message naming it.

## Legacy (1.x, OSC face tracking with VRCFaceTracking)
The 1.x prefabs are still included for avatars that keep using [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking) over OSC. They need VRCFT v5 or newer, VRCFury or Modular Avatar, and the face mesh named `Body`. Add the prefab from `Packages/Pawlygon - VRC Facetracking/Deprecated/Prefabs` that matches your avatar's blendshapes (_"VF" is VRCFury and "MA" is Modular Avatar_).

## Support
Join our discord on [Pawlygon](https://discord.com/invite/pZew3JGpjb)

## Credits
* [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking)
* [regzo2 - OSCmooth](https://github.com/regzo2/OSCmooth)
* [Adjerry91 - FaceTracking Template](https://github.com/Adjerry91/VRCFaceTracking-Templates) - Face Tracking Emulation's angry and sad brows and optional limits, and Pupil Emulation's mood reactions, follow the emulations and limits of his templates
* [Hai-vr - fuck-osc-config](https://github.com/hai-vr/fuck-osc-config)
* [VRCFury](https://vrcfury.com) - inspiration for the non-destructive component approach
