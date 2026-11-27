# Setup

1. Open this repository folder in **Unity 6000.3.14f1**, which matches the game so bundles load. Install *Windows Build Support*.
   - On first open the project switches to Linear colour space and creates or assigns a URP asset.
   - If that fails, create a "Universal 3D" project and copy `Assets/InvokyrSkinSDK` into it.

2. Get the rig to model against. Use **Invokyr ▸ Reference Rigs**: it writes a skeleton-only prefab and Humanoid Avatar per character, plus an FBX if `com.unity.formats.fbx` is installed. Then you can weight against the real game skeleton without ripping game assets.
   - Alternatively, extract `SK-PlayerFemale-Red-V5` etc. with AssetRipper for reference.
   - Don't redistribute the game's meshes or textures.

## Unity project files

`.meta` files are not committed by this tool. Unity creates them on first open; commit them afterwards so asset GUIDs stay stable.
