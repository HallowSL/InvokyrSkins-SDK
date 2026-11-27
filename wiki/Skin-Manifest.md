# Skin Manifest (.ivskin)

The SDK builder writes this JSON for you. It is stored in the bundle as a TextAsset named `<id>.ivskin`. Field reference: [`API/SkinManifest.cs`](https://github.com/HallowSL/InvokyrSkins-Plugin/blob/main/API/SkinManifest.cs).

## Outfit example

```json
{
  "formatVersion": 1,
  "id": "yourname.red_knight",
  "name": "Knight",
  "description": "Full plate for Red. Pyjama colour tints the tabard.",
  "author": "yourname",
  "version": "1.0.0",
  "character": "Red",
  "alsoFor": ["Specs", "Susan", "Lily"],

  "mode": "Outfit",
  "rigMode": "GameRig",
  "prefab": "Red_Knight",

  "hideParts": ["Body"],
  "hideRenderers": ["SM_glasses-red"],
  "keepRenderers": [],

  "parts": [
    {
      "renderer": "Knight_Armor",
      "part": "Body",
      "mirrorFrom": "SM_Body",
      "materials": [
        { "slot": 0, "shader": "Shader Graphs/SG_VHS_Character" },
        { "slot": 1, "useGameCloth": false,
          "clothVariants": { "RED": "M_Tabard_Red", "BLUE": "M_Tabard_Blue", "GOLD": "M_Tabard_Gold" } },
        { "slot": 2, "shader": "Shader Graphs/SG_VHS_Skin" }
      ]
    },
    { "renderer": "Knight_Helmet", "part": "Accessory", "mirrorFrom": "SM_head-red" }
  ],

  "portrait": "T_RedKnight_Portrait",
  "firstPerson": { "prefab": "FP_Knight_Gauntlets", "hideArms": true },
  "heldItems": [
    { "target": "RH.ItemAnchor", "position": [0.0, 0.01, 0.0], "rotation": [0, 0, 0], "scale": [1, 1, 1] }
  ],
  "hideGameHeadGear": false
}
```

## Follow Rig example

```json
{
  "id": "yourname.agumon",
  "name": "Agumon",
  "description": "Follow-rig example: a short, wide creature that keeps its own proportions.",
  "author": "yourname",
  "character": "Tank",
  "alsoFor": ["Ziggy", "Carl", "Bobby"],
  "mode": "FullBodyReplacement",
  "rigMode": "FollowRig",
  "prefab": "Agumon_IV_Tank",
  "followRig": "Agumon_IV_Tank_followrig",
  "parts": [ { "renderer": "Body", "part": "Body", "mirrorFrom": "SM_Body-Male" } ]
}
```
