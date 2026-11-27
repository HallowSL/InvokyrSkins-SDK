# Characters and Rigs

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
