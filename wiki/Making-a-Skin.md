# Making a Skin

1. Open this repository folder in **Unity 6000.3.14f1**, which matches the game so bundles load. Install *Windows Build Support*.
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
