# Cheese Asset Sheet – 5 Styles for Unity

All objects from the reference sheet are built procedurally from code: 4 astronauts,
3 robots, the cheese planet, 7 cheese textures, 5 cheese shapes, the environment
(cliffs, crystals, habitat, dish, tower, plant, crate), 3 vehicles and 5 tools.
A style preset sets proportions, colours, shading, outline and light.

## Setup (2 minutes)
1. Copy the `CheeseAssetSheet` folder into `Assets/` of your project.
2. Create an empty GameObject in a new scene and add the `CheeseAssetSheet` component.
3. Press Play. **Keys 1–5** switch the style.
   In edit mode: click the ⋮ menu of the component → **Generate**.

Works in the **Built-in pipeline and in URP** (Unity 2021.3+). HDRP is not supported.

## The 5 styles
| Key | Style | What changes |
|---|---|---|
| 1 | Storybook Gouache | head-to-body 1:4, 3 soft shading steps, paper grain, thin violet outline, muted colours |
| 2 | Lived-in Cel-Shading | 1:5, hard two-tone shading, thick outline, LED faces on the robots, patches, pouches, stickers |
| 3 | Soft 3D Clay | 1:4, smooth shading, no outline, soft highlights, bokeh stars |
| 4 | Twilight Anime | 1:6 (most grown-up), low orange side light, violet shadows, strong warm rim light |
| 5 | Retro Graphic | 1:5, flat shading, 6-colour palette, print grain, offset outline, fins and chrome, starbursts |

Fine-tune: all values are in `Scripts/CheeseStyle.cs` → `StylePresets.Create()`.

## Using the objects in the game
Menu **Tools → Cheese Asset Sheet → Save all 5 styles as prefabs**
→ creates `Assets/CheeseAssets/<Style>/Prefabs/...` (one prefab per object, materials and meshes as assets).
In scenes without the generator: add the **`CheeseStyleGlobals`** component (sets the style lighting).

## Notes
- Glowing parts look even better with bloom (post-processing / URP volume).
- For builds: the generator keeps references to the 3 shaders. If you only use exported prefabs,
  add the shaders to *Project Settings → Graphics → Always Included Shaders*.
- The objects are made from simple shapes (blockout / prototype quality) – good as a style
  reference, placeholder and starting point for the 3D artists.

## Files
- `Shaders/` toon, outline, glass shaders
- `Scripts/CheeseStyle.cs` style presets and palettes
- `Scripts/CheeseAssetSheet.cs` generator and sheet layout
- `Scripts/*Builder.cs` characters, cheese, environment, vehicles, tools
- `Scripts/CheeseMeshes.cs`, `CheeseMaterials.cs`, `ShapeKit.cs` building blocks
- `Editor/CheeseAssetExporter.cs` prefab export
