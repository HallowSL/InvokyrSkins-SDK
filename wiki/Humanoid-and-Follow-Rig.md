# Humanoid models and the Follow Rig

Any model Unity imports as **Humanoid** works: Mixamo, VRoid/VRM, Blender rigs with any bone names, creatures.

1. Set **Rig ▸ Animation Type = Humanoid ▸ Apply**.
2. **Create Skin From Model** retargets automatically. Alternatively, set **Humanoid Source** and click **Retarget Humanoid → <Character> game rig**.
3. **Retarget Settings:**
   - **Rig Mode:**
     - `FollowRig` (default) keeps the model's own skeleton and proportions. Use it for creatures and anything not shaped like the cast; Agumon is the example ([digimon.fandom](https://digimon.fandom.com/wiki/Agumon)).
     - `BakeToGameRig` re-skins the mesh onto the game skeleton. It's best for human-proportioned outfits.
   - **Mode:** `FullBodyReplacement` (default) replaces every game renderer. `Outfit` keeps the character's own head and hair; set `hideParts`.
     - Invokyr hides the whole third-person rig from its owner and has no hand-cutting, so unlike HANDS OVER there's no head/hand mesh split.
   - **Pose Match:** `MuscleSpace` (HumanPoseHandler game → source, then an exact per-limb direction pass), `BoneDirections`, or `None`.
   - **Scale By:** `HeadHeight` (default), `HipHeight`, or `None`, times **Scale Multiplier**.
   - **Fit To Rig** (bake mode only): moves vertices with their joints onto the game joints.
   - **Include Static Meshes:** turns bone-parented props into single-bone skinned meshes.
4. The result is `<Model>_IV_<Character>.prefab`.
   - In `FollowRig` mode a `_followrig.asset` is also written. It's exported to the bundle as JSON (`followRig`).
   - At runtime, each model bone copies its game bone's world rotation times a rest offset (`model = game × offset`). The hips follow `root.x`. Model bones that hang off a root outside the hips are anchored to `root.x`.
   - **Arm IK:** two-bone IK pulls the model hands onto the game hands when they're in front of the chest. That's where `RH/LH/2H.ItemAnchor` hold dice, flashlights and gadgets. Relaxed arms are left alone.
   - The Workbench and Pose Test run the same solver in the editor (`IVFollowSolver`, a copy of the plugin's `FollowRigRuntime`).
   - **Invokyr ▸ Create Test Humanoid Clip** makes a Pose Test clip with rest, hold-in-front, hands-up, crouch and walk poses.

**How it works.** The SDK rebuilds each character's real skeleton from the extracted rest pose in `Data/character_rigs.json`. It builds a Humanoid Avatar for it (`Hips=root.x`, `Spine=spine_01.x`, `Chest=spine_03.x`, `UpperChest=spine_05.x`, `Neck=neck.x`, `LeftUpperArm=arm_stretch.l`, `LeftLowerArm=forearm_stretch.l`, `LeftUpperLeg=thigh_stretch.l`, fingers `thumb1–3`/`index1–3`/…; see `IVHumanoidMap`). It poses your model into the game rig's rest pose, then either writes the links (FollowRig) or bakes and re-weights source bone → Humanoid bone → game bone (Bake).

Hands and fingers are handled automatically; check the retarget log:

- **Metacarpals:** on Unreal-style skeletons Unity often maps the palm bone (`index_metacarpal_l`) as Proximal. The retargeter shifts the finger onto its real joints and logs `Fixed Left Index: …`.
- **Palm roll:** the hand is turned about its own axis until the palm faces like the game character's palm. If the model has a forearm twist bone, half of the roll goes on it. The log line is `Palm roll matched …`.
- Finger muscles are kept from the source during muscle posing, then lined up by direction.

**Extra links and jiggle:**

- **Extra Links:** make any model bone copy a game bone. Eyelids named like `eyelid`/`lid` + `upper`/`top`/`lower`/`bot` + side are linked automatically to `c_eyelid_top/bot(.dupli_001).l/.r`, so they blink.
- **Jiggle Chains:** **Find Jiggle Bones** searches by name (hair, tail, ear, breast, skirt, cape, tie). Presets are Soft, Bouncy, Stiff and Floppy, and you can set stiffness, damping and gravity per chain. The simulation runs at a fixed 60 Hz, resets on teleports and has no colliders. In game it's controlled by `Follow Rig.Jiggle`.

**Held items:** set offsets for `RH.ItemAnchor`, `LH.ItemAnchor`, `2H.ItemAnchor`, `FlashlightAnchor`, `HeadAnchor` or `TetherTransform`. Use **Edit Held Items in Scene** for handles. They're applied in game while the skin is worn.

**Shaders:** pick a game shader in each material slot: `VHSCharacter`, `VHSSkin`, `CharacterHair`, `VHSDefault`, `URPLit`, or `Custom` plus a name. You can also assign a proxy from `InvokyrSkinSDK/Shaders` directly. The proxies have the game's names and property blocks, with defaults copied from real game materials, and render an approximation in the editor. URP/Lit works as is.

**After a game update:** set `Developer.DumpGameData=true` and start a match, then in the Skin Creator click **Import Rig Data From Game Dump**. You can also re-run the `Tools/` scripts.
