# InvokyrSkins SDK

The InvokyrSkins SDK is a Unity **6000.3.14f1** (URP 17.3) project for making skins for the **[InvokyrSkins plugin](https://github.com/HallowSL/InvokyrSkins-Plugin)**.

What it does:

- **Skin Creator:** Invokyr ▸ Skin Creator.
- **Create Skin From Model:** with an auto-mapper that guesses the character and parts.
- **Humanoid retargeting:** FollowRig or BakeToGameRig, with metacarpal fix and palm-roll matching.
- **Follow Rig extras:** jiggle chains and extra bone links.
- **Validation:** checks against the real game rigs.
- **Workbench preview:** with a Pose Test.
- **Portrait renderer.**
- **Build:** Build & Install, plus a Thunderstore zip.
- **Reference rigs:** skeleton prefabs, Avatars and optional FBX.
- **Proxy shaders:** with the game's exact shader names and property blocks.

## Quick start

1. Open this folder in Unity 6000.3.14f1 with Windows Build Support. The first open sets Linear colour space and URP.
2. Import your FBX. Right-click it → **Assets ▸ Invokyr ▸ Create Skin From Model**.
3. **Invokyr ▸ Skin Creator** → Validate → Preview in Workbench → Render Portrait → **Build & Install**.

The game data (rigs, shaders, materials) is in `Assets/InvokyrSkinSDK/Data`. No game meshes or textures are included.

See the **wiki** for the full workflow, the Follow Rig, the manifest format and the character rigs.
