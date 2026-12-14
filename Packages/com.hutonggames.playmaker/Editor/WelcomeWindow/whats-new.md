# :star: What's New

For a full list of changes, see the ChangeLog.

## [2.0.2f1] - 2026-11-23

### CHANGED

- The **Project query** and **Create custom action** AI skills now use fewer editor calls to find asset references and test new actions.
- Made Save System warnings for object references easier to read.
- Made GamepadCheckButton actions Every Frame by default. 

### FIXED

- Fixed saving and loading registered asset references in Data Tables (e.g., prefabs).
- [DataComponentSetValues](action:DataComponentSetValues), [GameObjectSetData](action:GameObjectSetData), and [DataTableSetRowValues](action:DataTableSetRowValues) now preserve existing field values when the input is set to **None**.
- Data Table cells with null values now consistently show `None (Type)`, such as `None (Sprite)`.
- [InputActionSimpleLook](action:InputActionSimpleLook) and [PlayerInputSimpleLook](action:PlayerInputSimpleLook) now turn at a consistent speed with gamepad sticks across frame rates.

