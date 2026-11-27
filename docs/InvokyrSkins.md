# InvokyrSkins: custom skins for Invokyr

InvokyrSkins has three parts: a BepInEx 6 (IL2CPP) plugin, a public API, and a Unity SDK project. Together they let you put custom skins on each of Invokyr's eight playable characters, either as a full-body replacement or as individual outfit pieces. A skin can be:

- made for the game's own skeleton, or
- any Humanoid model (Mixamo, VRoid, custom creatures) driven by a **Follow Rig**.

Skins render with the game's own shaders, follow the pyjama-colour system, and sync to other players who have the mod. Players without a skin installed see the default character.

```
InvokyrSkins/
├─ Plugin/        BepInEx plugin + API (C#, net6.0, Il2CppInterop)
│  ├─ API/        SkinAPI, CustomSkin, SkinManifest (the .ivskin JSON contract), FollowRigData
│  ├─ Core/       bundle loader, applier, follow rig, shader binding, Mirror sync, selection, menu, data dumper
│  ├─ Patches/    Harmony patches (rig connect/disconnect, cloth, portraits, Steam lobby flag)
│  └─ Examples/   example manifests (outfit + follow rig) + example dependent plugin
├─ SDK/           Unity 6000.3.14f1 URP project
│  └─ Assets/InvokyrSkinSDK/
│     ├─ Runtime/ IVSkinDefinition, IVSkinPack, IVFollowRigAsset, IVSkinWorkbench, IVFollowSolver
│     ├─ Editor/  Skin Creator window, auto-mapper, Humanoid retargeter, validator, portrait renderer,
│     │           bundle builder, Thunderstore packager, reference rigs, test clip, held-item tool
│     ├─ Scenes/  IVSkinWorkbench.unity (created on first "Preview in Workbench")
│     ├─ Shaders/ proxy shaders with the game's exact names and property blocks
│     └─ Data/    character_rigs.json, game_shaders.json, game_materials.json, game_characters.json
└─ Tools/         Python readers for global-metadata v39, GameAssembly, the Addressables binary catalog, UnityFS bundles
```

---

## 1. What the game does (from parsing the install)

Invokyr (by Ludogram) is built with:

- **Unity 6000.3.14f1**, **IL2CPP** (`global-metadata.dat` v39), **URP 17.3**, D3D12;
- **Addressables 2.x**: 874 bundles in `StreamingAssets/aa`, with a *binary* `catalog.bin`;
- **Mirror** networking over FizzySteamworks (Steam) or EpicOnlineTransport (Epic), Dissonance voice, FMOD audio and I2 Localization.

The game code is **`vhs.dll`** (2,809 types), not `Assembly-CSharp.dll`.

**There is no skin, cosmetic or wardrobe system.** You can only change appearance in two ways:

- the **character** you pick at the lobby portraits;
- the **pyjama colour**, set by `CharacterConsumableChangeCloth` items.

So the plugin adds its own skin layer on top of the rigs the game spawns. It does not inject into an existing provider.

| Type | Role |
|---|---|
| `User.UserInstancesManager` | `List<FPlayerCharacterInfo> playerCharacterInfos`, `SrvGetWorldRigPrefab/SrvGetLocalRigPrefab(EPlayerCharacter)`, `NextCharacter/PreviousCharacter`. |
| `UserInstancesManager.FPlayerCharacterInfo` | `playerCharacter`, `playerGender`, `characterName`, `localRigPrefab`, `worldRigPrefab`, `portraitMaterial`, `deadPortraitMaterial`, `mirrorPortraitMaterial`. |
| `UserInstancesManager.EPlayerCharacter` | `None=-1, Red, Specs, Tank, Ziggy, Carl, Bobby, Susan, Lily` (0–7). |
| `UserInstancesManager.EPlayerGender` | `None, Female, Male, Other` |
| `Entities.Player.PlayerEntity` | 435 methods. The rig lifecycle is `SrvSpawnCharacterPrefabs(swapSource, character)` → `CliConnectWorldCharacterObjects(PlayerRigConfigWorld, ECharacterSwapSource)` / `CliConnectLocalCharacterObjects(PlayerRigConfigLocal, …)` / `CliDisconnect…`, plus `CmdSwapCharacter`, `SyncVar playerCharacter` (hook `OnPlayerCharacterChangedSync`), `DisplayThirdPersonRigState(rig, display)`. |
| `Entities.Player.Behaviours.PlayerRigConfig` (`…Local`, `…World`) | A networked rig with `_bodySkinnedMeshRenderer`, `_baseBodyMaterial`, `rigAnchor` (`FRigAnchor`: item 1H R/L, 2H, flashlight, head anchors), `_clothColor` (SyncVar), `_clothConfig`, `_clothCharacter`, `SrvSetCloth`, `CliApplyCloth` → `ChangeCloth(Material)`. |
| `SOClothConfig` / `ClothColor` | `PURPLE, DARKBLUE, BLUE, GREEN, YELLOW, RED, PINK, WHITE, GOLD`. `_womanClothData` / `_manClothData` → `M_PJ_Female/Male_Clothing_<COLOR>`. |
| `PlayerRigConfigWorld` | `deadRagDollControllerUpgraded` (the corpse is the same rig turned ragdoll), `headGearGearConfig` (GameMaster mask / X-ray goggles on `HeadAnchor`), `animatorHook`. |
| `_200_Dev.Portrait.PlayerPortrait` | Lobby portrait. `portraitRenderer`, `CliUpdateCharacterPortrait(EPlayerCharacter)`, `CurrentPortraitOwner`. Uses the `SG_Portrait` material with the texture in `_BaseMap`. |
| `_200_Dev.Networking.SteamLobby` (static) | `OnLobbyCreated(LobbyCreated_t)`, `OnLobbyEnter(LobbyEnter_t)`. Used to advertise the mod. |
| `EnvironmentElements.GameRoomSkin*`, `SkinSelector` | Room/environment skins bought in the hub. These are **not** character skins. |

**Characters and rigs.** These were extracted from the `WR_Player.<Gender>.<Name>.prefab` / `LR_Player.Male.prefab` Addressables and are listed in `SDK/.../Data/character_rigs.json`. All rigs are Auto-Rig Pro exports (`Armature/c_traj/root.x/spine_01.x…05.x/neck.x/head.x`, `shoulder.l/arm_stretch.l/forearm_stretch.l/hand.l`, `index1_base.l/index1.l…`, `thigh_stretch.l/leg_stretch.l/foot.l/toes_01.l`, twist bones).

| Character | Gender | Bones | Renderers (part) |
|---|---|---|---|
| Red | F | 229 | SM_Body (Body), SM_head-red (Head), SM_hair-red (Hair), SM_glasses-red (Glasses), SM_Teeth, SM_tongue (Mouth) |
| Specs | F | 229 | SM_Body, SM_Head-Specs, SM_Hair-Specs, SM_Eyes-Specs (Face), SM_glasses-red, SM_Teeth, SM_tongue |
| Susan | F | 229 | SM_Body, Susan_Head, Susan_Hair |
| Lily | F | 229 | SM_Body, Lily_Game_Head, Lily_Ball_Hair |
| Tank | M | 161 | SM_Body-Male, SM_Head-Tank, SM_Hair-Tank, SM_Head-Tank.001/.002/.004 (Face), SM_Teeth.001 |
| Ziggy | M | 161 | SM_Body-Male, SM_Head-Ziggy, SM_hair-Ziggy |
| Carl | M | 161 | SM_Body-Male, SM_Head-Carl, SM_Hair-Carl, SM_Head-Carl.001/.002 |
| Bobby | M | 161 | SM_Body-Male, Bobby_Head, Bobby_Hair |
| *(first person)* | – | 55 | `LR_Player.Male`/SM_Body: **one** arms rig shared by all eight |

- The female rigs share body bone names, and so do the male rigs. Their face bones differ: the female ones carry `_dupli_001` suffixes. So an outfit made for one character usually fits the rest of its gender group (`alsoFor`).
- Held items and gadgets attach to game transforms: `RH.ItemAnchor`, `LH.ItemAnchor`, `2H.ItemAnchor`, `FlashlightAnchor`, `HeadAnchor`, `TetherTransform`.
- World-rig Animators have **no Avatar** (Generic, controller `PlayerAnimator.V6-Male` for the men). The SDK builds a Humanoid Avatar itself.

**Shaders.** The extracted property blocks are in `Data/game_shaders.json`.

| Shader | Used for |
|---|---|
| `Shader Graphs/SG_VHS_Skin` | Skin, teeth, tongue (`_BaseColor` is a **texture**, `_NAOS`, `_DamageTint`, `_ShrinkId`) |
| `Shader Graphs/SG_CharacterHair` | Hair (`_Albedo`, `_NAOS`, wind, dither) |
| `Shader Graphs/SG_VHS_Character` | `_BaseMap`, `_AlbedoColor`, `_MaskMap`, wind, cocoon clip |
| *(name inferred)* `Shader Graphs/SG_VHS_Default` | Pyjamas, eyes, glasses (`_BaseMap`, `_DamageFeedback`, `_ShrinkId`, bevel decals) |
| `Universal Render Pipeline/Lit` | Some props |

Portrait materials (`M_<Name>_portrait`, `_mirror`) use the texture in `_BaseMap` plus `_Greyed`, `_SpeakPower` and `_ENABLEDEAD`.

## 2. How the plugin works

1. **Loading.** At startup the plugin scans `BepInEx/plugins/**` (plus `Developer.ExtraSkinFolder`) for `*.ivskin` AssetBundles.
   - Each bundle holds one or more JSON manifests as TextAssets named `<id>.ivskin`, plus plain Unity assets: the prefab, materials, textures, portrait, and the follow-rig JSON.
   - Bundles can't carry custom scripts, because IL2CPP can't load them.
2. **Applying.** The plugin postfixes `PlayerEntity.CliConnectWorldCharacterObjects` and `CliConnectLocalCharacterObjects`, which run on every client for every player, including after a character swap. It works out which skin that player wears for its current character, then:
   - **GameRig skins:** instantiates the prefab under the rig's `SK-*` model root and re-binds every SkinnedMeshRenderer's bones and root bone **by name** to the live game skeleton. Bones not in the game rig fall back to the nearest mapped parent and are logged.
   - **FollowRig skins:** keeps the prefab's own skeleton and drives it from the game skeleton every `LateUpdate` (see §4a).
   - **Hiding parts:** `FullBodyReplacement` hides every game renderer except `keepRenderers`. `Outfit` hides only `hideParts` and `hideRenderers`.
     - Hidden renderers get an **empty `sharedMaterials` array**, because `Renderer.forceRenderingOff`'s setter is stripped in this build.
     - The game re-assigns materials (for example on a cloth change), so hidden renderers are re-hidden every frame.
   - **Mirroring state:** each skin renderer copies `enabled`, `shadowCastingMode` and layer from the game renderer it replaces (`mirrorFrom`, or the same part, or the body). That way the game's own logic for "hide my third-person rig in first person" (`DisplayThirdPersonRigState`), spectating, mirrors and death keeps working. The ragdoll corpse is the same rig, so the skin stays on the corpse.
   - **Held-item offsets:** applied to the game anchors while the skin is worn and restored afterwards.
3. **Shaders.** Materials are re-bound to the game's own shader with the same name. The game's shaders are harvested from the live rig materials because they load through Addressables, with `Shader.Find` as a fallback. The SDK's proxy shaders carry the exact names and property blocks, so the values you set carry over.
4. **Pyjama colour.** A postfix on `PlayerRigConfig.ChangeCloth(Material)` passes the game's current cloth material and the `_clothColor` name to the skin. Each material slot can:
   - use the game's cloth material (`useGameCloth`), or
   - pick a per-colour variant from the bundle (`clothVariants: {"RED": "...", "GOLD": "..."}`).
5. **First person.** All characters share one first-person arms rig (`LR_Player.Male`). A skin can ship a `firstPerson` prefab skinned to those 55 bones, and the game's arms are hidden while it's worn.
6. **Portraits.** If the portrait owner wears a skin with a `portrait` texture, `PlayerPortrait.CliUpdateCharacterPortrait` gets a per-renderer copy of the portrait material with `_BaseMap` replaced. The greyed, dead and speaking floats keep working.
7. **Choosing a skin.** Invokyr has no wardrobe UI, so the plugin adds:
   - **F8:** an IMGUI menu with a tab per character, "Default look" and the skin list. It runs on the Input System's `Keyboard.current`.
   - **F7:** cycles skins for the character you're playing.
   - Choices are saved per character in the config (`[Selection] Red = yourname.red_knight`), so swapping characters swaps skins.
8. **Network sync** (`Core/SkinSync.cs`).
   - **Messages.** The plugin registers its own Mirror message id straight into `NetworkClient.handlers` and `NetworkServer.handlers` (a `Dictionary<ushort, NetworkMessageDelegate>`). It can't use `RegisterHandler<T>`, because IL2CPP can't instantiate it for a new type. It sends raw segments via `NetworkConnection.Send(ArraySegment<byte>, 0)`.
   - **Payloads** are strings: `H|1` (hello), `S|<playerNetId>|0:id;3:id` (my choices), `T|netId=char:id,…/…` (server table).
   - **Safety.** Mirror disconnects a peer on an unknown message id, so nothing is sent to a peer that hasn't proven it has the mod:
     - the server only answers clients that sent `H`;
     - clients only send `H` when the host advertised the mod. A modded host writes `invokyrskins=<version>` into its Steam lobby data in `SteamLobby.OnLobbyCreated`; joiners read it in `OnLobbyEnter`.
     - With `Network.Sync=On`, clients always send `H`, so everyone needs the mod. With `Off`, skins are local only.
   - **Ownership.** The server only accepts a selection for a `PlayerEntity` owned by the sending connection (`StrictOwnership`).
   - **Missing skins.** If someone wears a skin you don't have, you see their default character (logged once).
   - **Ids.** Skin ids are strings. `SkinAPI.ComputeSkinKey(id)` gives a deterministic FNV-1a key for other mods.

### Config (`BepInEx/config/com.invokyr.customskins.cfg`)

| Key | Default | |
|---|---|---|
| `Selection.<Character>` | `""` | Skin id worn on that character (set by the F8 menu) |
| `Network.Sync` | `Auto` | `Auto` (only with a host that advertises the mod), `On` (always, everyone needs the mod), `Off` (local only) |
| `Network.StrictOwnership` | true | The server only accepts selections for the sender's own PlayerEntity |
| `UI.MenuKey` / `UI.CycleKey` | `F8` / `F7` | Input System key names |
| `Skins.ApplyFirstPerson` | true | Use a skin's first-person arms |
| `Skins.ApplyPortraits` | true | Use a skin's portrait texture in the lobby |
| `Follow Rig.ArmIK` | true | Two-bone arm IK onto the game hands when they're in front of the chest (held items) |
| `Follow Rig.ArmIKForwardStart/End` | 0.10 / 0.25 | Hand distance in front of the chest (m) where IK blends in |
| `Follow Rig.Jiggle` | true | Spring-bone chains |
| `Developer.DumpGameData` | false | Writes `rig_<Character>.json` and `shaders.json` (with property lists) to `BepInEx/InvokyrSkins_Dump` |
| `Developer.ExtraSkinFolder` | | Extra folder to scan, e.g. your SDK `Builds/` |
| `Developer.VerboseLog` | false | Logs every remap, hide and sync message |

## 3. Install / build the plugin

1. Install **BepInEx 6 Bleeding Edge, `BepInEx-Unity.IL2CPP-win-x64`** into `D:\SteamGames\steamapps\common\Invokyr`.
2. Start the game once so BepInEx generates `BepInEx/interop/*.dll`. That includes `vhs.dll`, `Mirror.dll` and `com.rlabrecque.steamworks.net.dll`.
3. Run `cd Plugin && dotnet build -c Release`. Add `-p:GameDir="…"` if the game is somewhere else. The DLL is copied to `BepInEx/plugins/InvokyrSkins/`.
4. Put `.ivskin` files anywhere under `BepInEx/plugins/`. The SDK installs to `plugins/InvokyrSkins_Custom/`.

## 4. Making a skin with the SDK

1. Open `SDK/` in **Unity 6000.3.14f1**, which matches the game so bundles load. Install *Windows Build Support*.
   - On first open the project switches to Linear colour space and creates or assigns a URP asset.
   - If that fails, create a "Universal 3D" project and copy `Assets/InvokyrSkinSDK` into it.
2. Get the rig to model against. Use **Invokyr ▸ Reference Rigs**: it writes a skeleton-only prefab and Humanoid Avatar per character, plus an FBX if `com.unity.formats.fbx` is installed. Then you can weight against the real game skeleton without ripping game assets.
   - Alternatively, extract `SK-PlayerFemale-Red-V5` etc. with AssetRipper for reference.
   - Don't redistribute the game's meshes or textures.
3. Model your outfit and weight it to that armature, keeping the bone names. Export an FBX with the armature.
4. Import the FBX, right-click it and choose **Assets ▸ Invokyr ▸ Create Skin From Model**. This:
   - creates an `IVSkinDefinition` and guesses the character from the file name;
   - picks GameRig mode if at least 70% of the bones are the game's, or retargets if the model is Humanoid;
   - maps renderers to parts by name: `hair` → Hair, `glass` → Glasses, `teeth`/`tongue` → Mouth, `eye`/`brow` → Face, `head`/`face` → Head, `hat`/`helmet` → Accessory, everything else → Body.
5. In **Invokyr ▸ Skin Creator**:
   - Fill in the id (`yourname.red_knight`), name, description, `alsoFor`, mode, parts, hide lists, cloth variants and the shader per material slot.
   - **Validate.** It checks:
     - bones against each target rig;
     - that there are no custom scripts;
     - shaders, portrait and first-person bones.
   - **Preview in Workbench**, then **Render Portrait**. That renders a 512×512 PNG and assigns it.
   - **Build & Install** copies `<id>.ivskin` to `BepInEx/plugins/InvokyrSkins_Custom/`. **Build Thunderstore Zip** creates `manifest.json`, `README.md`, `icon.png` and `plugins/`.
6. Several skins can share one bundle through a **Skin Pack**.

### 4a. Humanoid models (Unity Avatar system)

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

## 5. API for other mods

```csharp
[BepInDependency(InvokyrSkins.Plugin.Guid)]                 // "com.invokyr.customskins"
SkinAPI.LoadSkinBundle(path);                               // explicit bundle
SkinAPI.RegisterSkin(new CustomSkin{ Id=…, Character=GameCharacter.Red, Prefab=… });
SkinAPI.TryGetSkin("yourname.red_knight", out var s);
SkinAPI.GetSkins(GameCharacter.Tank);
SkinAPI.GetLocalSelection(c) / SetLocalSelection(c, id);
SkinAPI.GetWornSkin(playerNetId); SkinAPI.ComputeSkinKey(id);
SkinAPI.SkinRegistered += …; SkinAPI.SkinApplied += (netId, ch, skin) => …; SkinAPI.LocalSelectionChanged += …;
```

`Plugin/Examples/` has an example dependent plugin, `example.ivskin.json` (an outfit with cloth variants, first-person arms and held items) and `example_followrig.ivskin.json`.

## 6. Status / what to verify first

**Engine-code stripping (important when extending the plugin).** Invokyr's IL2CPP build strips Unity methods the game never calls. Il2CppInterop still generates them, but they fail at runtime. The plugin only calls members that exist in this `GameAssembly.dll` (checked with `Tools/meta.py`).

| Stripped in Invokyr | Used instead |
|---|---|
| `AssetBundle.LoadFromFile`, `LoadFromMemory(Async)`, `LoadAsset`, `LoadAllAssets`, `GetAllAssetNames` | `LoadFromFileAsync(path).assetBundle`, `LoadAllAssetsAsync(type).allAssets`, `LoadAssetAsync(name, type).asset` (completed synchronously) |
| `Renderer.forceRenderingOff` setter | empty `sharedMaterials` array, re-applied every frame |
| `Cursor.visible` getter | the setter only |
| `HumanPoseHandler` (absent from this build) | muscle posing is editor-only (SDK); the runtime follow rig is plain maths (`QMath`) |
| `SteamMatchmaking.SetLobbyMemberData` | lobby-wide `SetLobbyData` by the host |
| `NetworkBehaviour.netId` getter | `GetComponent<NetworkIdentity>().netId` |

Present, unlike in HANDS OVER: `Shader.GetPropertyCount/Name/Type` (the dumper writes property lists), `Material.renderQueue`, `Renderer.renderingLayerMask`, and IMGUI `GUILayout`.

This was written against the game's IL2CPP metadata and asset files. It has **not been compiled or run**: this workspace has no .NET SDK, no Unity editor, and none of the game's generated interop assemblies. Check these on first run:

1. **Build.**
   - **Interop names** are the most likely friction:
     - global-namespace game types (e.g. `SOClothConfig`) may land in the `Il2Cpp` namespace;
     - private fields are exposed as same-named properties (`_clothColor`);
     - the Harmony targets take `PlayerRigConfigWorld/Local`, not `GameObject`.
   - **IL2CPP arrays and dictionaries:** check the `Il2CppReferenceArray` / `Il2CppSystem.Collections.Generic.Dictionary` usage in `SkinSync` (`handlers`, `spawned`, `connections`).
2. **Apply.** The log should say `Applied '<id>' to <Character> (world rig, netId N)`.
   - Watch for `bone(s) not in the game rig` warnings.
   - Check the skin follows the animation, shows on the corpse after death, and that your own third-person body stays hidden in first person (renderer-state mirroring).
3. **Hiding.** Check that hiding by empty `sharedMaterials` survives the game's alteration effects, such as invisibility and shrink. Those may drive `_bodySkinnedMeshRenderer` materials directly.
   - **Known limitation:** effects the game applies only to its own body renderer (damage tint, shrink id, scanner) won't show on custom renderers unless the game sets them globally.
4. **Cloth colours.** Check `ChangeCloth` fires on spawn and on colour change, and that `_clothColor.ToString()` gives `RED`, `GOLD`, etc.
5. **Sync.**
   - Host with the mod: check the log says `Advertised InvokyrSkins in the Steam lobby data`; a modded joiner should see `Host runs InvokyrSkins`.
   - Then confirm both see each other's skins.
   - **Test with an unmodded friend before trusting `Sync=On`.** An unknown Mirror message id disconnects the receiver.
   - Epic or direct (KCP) sessions don't advertise, so they're local-only unless `Sync=On`.
6. **Follow rig.**
   - The direction of the rest offsets depends on the extracted rest pose matching the in-game bind pose. Try `example_followrig` with a Mixamo character first.
   - If arms twist, toggle `Follow Rig.ArmIK`. Turn on `VerboseLog` and report.
7. **Unverified data.**
   - The `SG_VHS_Default` shader name is inferred from the catalog.
   - The portrait texture size (the SDK default is 512×512) isn't confirmed.
   - The `SG_VHS_Eyes` / `SG_Glass` property blocks weren't extracted.
   - `Developer.DumpGameData` writes the real values.
