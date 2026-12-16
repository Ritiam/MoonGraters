# Cheese Shop UI (cheese board style)

All sprites are drawn at 2x for crisp edges. Fonts: use Fredoka Bold from the earlier UI pack.

## Import settings (all PNGs)

- Texture Type: **Sprite (2D and UI)**
- Mesh Type: **Full Rect**
- Filter Mode: Bilinear, Compression: None (or High Quality)

## Sliced sprites

Open each one in the **Sprite Editor** and enter the borders below (in pixels).
On the Image component: **Image Type = Sliced**, **Pixels Per Unit Multiplier = 2**, so corners show at the mockup size.

| Sprite | Size | L | R | T | B | Use |
|---|---|---|---|---|---|---|
| Panel | 128x148 | 56 | 56 | 56 | 76 | Shop window (border + bottom shadow) |
| Card_Soft | 96x96 | 40 | 40 | 40 | 40 | Tool line box, upgrade cards |
| Card_White | 96x96 | 40 | 40 | 40 | 40 | Next tool detail card |
| Row_Owned | 72x72 | 28 | 28 | 28 | 28 | Tool row: owned |
| Row_Next | 72x72 | 28 | 28 | 28 | 28 | Tool row: next to buy |
| Row_Locked | 72x72 | 28 | 28 | 28 | 28 | Tool row: locked |
| Button_Big | 96x108 | 40 | 40 | 40 | 52 | Main Buy button |
| Button_Big_Pressed | 96x108 | 40 | 40 | 52 | 40 | Main Buy, pressed |
| Button_Small | 72x80 | 28 | 28 | 28 | 36 | Upgrade Buy button |
| Button_Small_Pressed | 72x80 | 28 | 28 | 36 | 28 | Upgrade Buy, pressed |
| Button_Disabled | 72x72 | 28 | 28 | 28 | 28 | Not enough gold / maxed |
| Button_Close | 72x72 | 28 | 28 | 28 | 28 | Close button background |
| Pill_Gold | 112x96 | 48 | 48 | 48 | 48 | Gold counter background |
| Bar_Track | 40x24 | 12 | 12 | 12 | 12 | Stat bar background |
| Bar_Fill_White | 40x24 | 12 | 12 | 12 | 12 | Stat bar fill (tint it) |
| Pip_White | 36x20 | 10 | 10 | 10 | 10 | Upgrade level pips (tint it) |
| Badge_White | 80x80 | 24 | 24 | 24 | 24 | Tier number / check badge (tint it) |
| Rounded_White_r6 … r28 | — | r×2 on all sides | | | | Spare tintable shapes |

**Buy buttons:** set the Button's Transition to **Sprite Swap**, Pressed Sprite = the `_Pressed` version, Disabled Sprite = `Button_Disabled`. The pressed face sits lower, so the button looks pushed in.

## Icons (128x128)

White stroke icons, tinted with the Image color: Shop, Close, Check, Lock, Backpack, Stack, Arrow.
`Icon_Coin` (gold) and `Icon_Coin_Light` (for the Buy button) are already colored, so leave their tint white.

## Colors

| Name | Hex | Use |
|---|---|---|
| Night | #1B1D2E | Dim behind the shop |
| Cream | #FFF4D6 | Panel fill |
| Cheese Orange | #E8A93B | Panel border, icons in header |
| Shadow Orange | #B97A1C | Button shadows, stat bar current value |
| Cheese Yellow | #FFC93C | Buy buttons, next row |
| Soft Cheese | #FBE7B0 | Cards |
| Pale | #F3DFA8 | Locked rows, bar track |
| Disabled | #E2CD95 | Disabled button, empty pips |
| Brown | #4A2E12 | Main text, gold pill |
| Mid Brown | #7A5530 | Secondary text |
| Locked Text | #6E5634 | Locked text |
| Green | #3F9A5B | Owned badge, upgrade gain, filled pips |
| Dark Green | #2F7A45 | Gain numbers |
| Gold Text | #FFD45C | Number inside gold pill |
