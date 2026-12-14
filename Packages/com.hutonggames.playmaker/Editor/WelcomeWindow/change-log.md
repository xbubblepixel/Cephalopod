# :feather: Changelog

A running log of recent changes.  
See the package CHANGELOG for a full list of changes.

## [2.0.1f1] - 2026-11-20

### ADDED

- Added [XR Interaction Toolkit](addon:xr-interaction-toolkit) actions to get and set interaction layers.
- The Action Browser now matches the start of consecutive words in action names. For example, `se pos` finds **Set Position**.
- In Unity 6.6 and newer, the **PlayMaker Icon** column shows which GameObjects have FSMs. Click the Icon to open the FSM Editor.

### FIXED

- Fixed a "Missing GameObject" error when entering Play Mode with an FSM template instance open in the FSM Editor.
- Fixed transition arrows ending short of their destination when crossing the boundary of a composite state.
- InputAction action descriptions now clarify that the InputAction must be enabled to receive input, with guidance on enabling it.
- Fixed in-place editing of FSM Node name not updating FSM Component inspector.
- Fixed errors in Unity 7 alpha when opening Action Browser.
- Fixed Debug FSM text shrinking on high-DPI displays.
- Fixed Finder scrolling to the owning object when selecting an Action result.
- Fixed stale save system data when entering Play Mode with domain reload disabled.
- Fixed URP materials in a few sample scenes.

## [2.0.0f4] - 2026-11-15

### FIXED

- Fixed playmode stutters in editor (performance regression in f3).
- Fixed Action search results disappearing from Finder after clicking results.
- Suspended automatic scene tracking during Play mode when no PlayMaker Project or Finder views are open.
- Fixed state descriptions wrapping at a fixed width instead of fitting the state width.

## [2.0.0f3] - 2026-11-14

### CHANGED

- Use HDR color picker for Colors.

### ADDED

- [ListGetRandomItem](action:List Get Random Item) can optionally store the index of the retrieved item.

### FIXED

- Fixed editor freezes and stuttering when moving, rotating, or scaling objects in scenes with many GameObjects and FSMs.
- Don't truncate FsmComponent debug labels.

## [2.0.0f2] - 2026-11-4

### ADDED

- Added **Search in Addons** to the [Action Browser](menu:PlayMaker/Action Browser). This shows actions in an addon that you can import.
- Added [DataTableSaveAll](action:DataTableSaveAll) and [DataTableLoadAll](action:DataTableLoadAll) for saving or loading all eligible Data Tables.
- Added [GetRegionState](action:GetRegionState) and [GetFsmRegionState](action:GetFsmRegionState) to read a Region's active state from the current or another FSM.

### FIXED

- Fixed mouse position and left-button actions, including [InputMousePickEvent](action:InputMousePickEvent), on iOS and Android with the new Input System.
- Fixed lo-res icons in Action Browser rows.
- [DataTableSave](action:DataTableSave) and [DataTableLoad](action:DataTableLoad) now affect only the selected Data Table. Use the new All actions for the previous all-table behavior.
- Automatic Data Table saves now preserve Manual tables previously saved with [DataTableSave](action:DataTableSave).
- SaveOnly variables and Data Tables can now be restored with explicit Load actions. FSM Components with only SaveOnly variables now save them on disable.
- Removed BETA label from PlayMaker logos.

## [2.0.0f1] - 2026-11-2

### IMPROVED

- Wrap long color names in the color picker.
- Allow re-ordering of Custom Colors in [Settings](menu:PlayMaker/Settings).
- Automatically increase ProjectDatabase max-size if needed.

### FIXED

- Fixed transition "Sent By FSM Component" values for events sent from FSM Template components.
- Fixed [ForEachChild](action:ForEachChild) refreshing its children after Reset Loop or a reset on state exit.
- Fixed mouse position and left-button actions, including [InputMousePickEvent](action:InputMousePickEvent), on iOS and Android with the new Input System.
- Moved Localize Property support to main install so it doesn't need the [Localization](addon:localization) addon.
- Fixed Ctrl-clicking a variable or event opening its tab in the wrong FSM Editor window.
- Refresh stale action rows when switching states and prevent wrong-state deletion.
- Fixed RID errors when ProjectDatabase was resized.

## [2.0.0 beta 92] - 2026-10-24

### IMPROVED

- Improved tooltips in Interactable system actions and components.
- Allow selection of nodes in prefab instance locked mode. Note, inspecting an outdated prefab may update its instance data and create an override; update the prefab asset to resolve this.
- Optimized first time opening of Type selector.

### ADDED

- Added custom Node Colors to [Settings](menu:PlayMaker/Settings) with an option to show names.
- Added an auto-tint setting for node titles so bright node colors use dark text.
- Added Node Descriptions [settings](menu:PlayMaker/Settings) for FSM and region frames, states, and global transitions in the graph view. Node descriptions show text up to the first --- divider; use this to show less text on the canvas than in the inspector.
- Double-click state descriptions in the graph view to edit them in the inspector.
- Added [WaitForAnimatorEnterState](action:WaitForAnimatorEnterState) and [WaitForAnimatorExitState](action:WaitForAnimatorExitState) actions.
- Added optional Rotation Target to [GameObjectDockWithInteractable](action:GameObjectDockWithInteractable) action. This allows you to translate one object and rotate a different one. For example if you have a character setup where the root translates, and a child model rotates.
- Added interaction state to [ThirdPerson Samples](addon:samples.third-person) AnimatedCharacter sample.
- Added Delete Unused Events to Events settings menu.

### FIXED

- Fixed [Localization](addon:localization) and [Networking](addon:networking) addons missing their custom editors.
- Fixed Localize Property to work with FSM Components and GameObjectLocalizer.
- Fixed runtime-only variable types, including Scene, missing a value row. It now shows a read-only value while playing.
- Fixed FSM description edits sometimes not updating the Graph View.
- Fixed Markdown edits not committing when focus leaves the text field.
- Fixed [DataTableWidgetGetSelection](action:DataTableWidgetGetSelection) row key with Use Name as Key.
- Fixed Markdown checklists so they only show the checkbox (not the bullet).
- Fixed graph view description checkboxes not updating the source Markdown.
- Fixed state and transition highlights missing from the graph view when entering Play Mode.

## [2.0.0 beta 91] - 2026-10-18

### CHANGED

- FSM Outputs now show values in the Inspector without assigning an output variable.
- Changed `__XY` and `__XYZ` position, velocity, movement, rotation, force, and torque actions to ignore axes set to None.
- [AnimatorCheckIsPlaying](action:AnimatorCheckIsPlaying) now accepts either a state name (Idle_Loop) or its full path (Base Layer.Idle_Loop). It also has optional Debug Info to show the current state.
- Improved animated character sample in [ThirdPerson Samples](addon:samples.third-person).

### ADDED

- Added [ResetLoop](action:ResetLoop) action. Works like the Reset Flag in PM1 loop actions.
- Added a [Unity Localization](addon:localization) addon with actions to select locales, load localized strings and assets, and respond to locale changes.
- Added an [XR Interaction Toolkit](addon:xr-interaction-toolkit) addon with [XRUIInputModulePointerEvent](action:XRUIInputModulePointerEvent) to detect UI pointer down and click events with an optional Canvas filter.
- Added Reset Variables Icon to FSM Node when Reset Variables is true.
- Added [RectTransformMoveTowards](action:RectTransformMoveTowardsAnchoredPosition) actions.

### FIXED

- Fixed compilation in Unity 6.5 projects without the built-in Tilemap and Video modules enabled.
- Fixed the PlayMaker editor exiting Prefab Mode when selecting a GameObject with an FSM Template component or opening an asset.
- Improved action dragging in states by preventing unexpected drag cancellation and list refreshes.
- Fixed Finder and Usages rows losing their expanded state while editing FSMs, changing filters, or after a project data refresh.
- Fixed editing a global transition or state moving other regions when the parent region does not grow, and widening the gap when it does grow.
- Fixed Move actions not moving when Smooth Time was greater than 0 and Max Speed was 0.
- Fixed Fit Contents not including Links. Note: This might change the layout of some graphs.
- Fixed Finder selection not always selecting the corresponding GameObject.
- Fixed [NavGridAgentGetDirection](action:NavGridAgentGetDirection) reporting Is Moving as true when the agent is stopped against a wall.
- Fixed Loop icon overlapping Fit Contents icon in parent states.
- Fixed HelpURL in AnimatedList component.

## [2.0.0 beta 90] - 2026-10-13

### CHANGED

- Made Separator optional in [BuildString](action:BuildString) and [StringJoin](action:StringJoin) actions.
- Action categories that used generic asset icon now use parent category icon instead.
- Made FSM Info window header style consistent with FSM Inspector.
- API: Changed `FsmComponent.SetState(string statePath)` signature so it shows in the UnityEvent method list. If you need the bool return, use `TrySetState` instead.
- Tweaked **Custom action skill** (beta). Enable in *Preferences > AI > Skills*.
- Removed incorrect WriteOnly attributes from some action inputs, allowing variable conversion options in the editor (e.g. [TweenRectTransformAnchoredPosition](action:TweenRectTransformAnchoredPosition)).

### ADDED

- Added Edit Prefab Instance Mode. Can be turned off in settings.
- Added ability to set name, icon, and description in FSM Template Component inspectors.
- Added an optional FSM Name to Get/Set FSM Variable actions when targeting a GameObject variable, so they can select a specific FSM on that GameObject.
- Added Paste FSM Template to GraphView context menus.
- Added [GameObjectAddDataTable](action:GameObjectAddDataTable) action
- Added [Collider2DSetEnabled](action:Collider2DSetEnabled) action.
- Added [ListResize](action:ListResize) action.
- Added [PlayableDirectorSetSpeed](action:PlayableDirectorSetSpeed) action.
- Added finished event to [AudioSourcePlay](action:AudioSourcePlay) actions.
- Added Use Variable Tokens option to [BuildString](action:BuildString) and [StringJoin](action:StringJoin) actions.
- Added **Project query skill** (beta). Enable in *Preferences > AI > Skills*.

### FIXED

- Fixed Exclude Self in Broadcast Event actions.
- Fixed re-enabled FSMs receiving global events that were broadcast while they were disabled earlier in the same frame.
- Allowed [ListSetItem](action:ListSetItem) to set an item to null or empty (for example, to clear a GameObject list entry).
- Fixed [Get FSM Variable](action:GetFsmVariable) actions sometimes getting the variable value before Inputs were applied.
- Fixed Tween actions when easing mode should allow overshooting.
- Fixed action usages sometimes not updating in Action Browser.
- Fixed selecting None in DataFieldBinding

## [2.0.0 beta 89] - 2026-10-2

### ADDED

- Added Animated Character sample to [ThirdPerson Samples](addon:samples.third-person).
- Added [AnimatorGetCurrentStateTime](action:AnimatorGetCurrentStateTime) action to read elapsed time.
- Added [TweenCameraFov](action:TweenCameraFov) action for easy zoom effects.
- Added [GameObjectGetParent](action:GameObjectGetParent) and [GameObjectSetParent](action:GameObjectSetParent) actions for GameObject hierarchy workflows.
- Added **Notes** in Finder to collect Comments, Descriptions, Notes, and Documentation, making that text searchable. E.g., find "TODO" notes.
- Added **Sort By** in Finder: Type (default), and Project (uses project hierarchy).
- Added **Create custom action skill** (beta). Enable in *Preferences > AI > Skills*.
- Action Browser: Press Escape twice or Home to return to the root category list.
- Added setting for vertical offset used when adding a global transition to a state.
- Added scope filter to Events/Variables list views (All, Region, Group, State).
- Show FSM Template description in Unity Selectors.
- Added Ctrl-F to focus search fields.
- Added Ctrl-click Open in FsmTemplate inspector to open in new window.
- Added Custom Code settings used by Wizards and AI Skills (Namespace, output paths...)
- API: Added FsmComponent.SetState(string statePath) for direct transitions using state paths.

### FIXED

- Fixed Debug Step so it works more like PM1.
- Fixed debug values while stepping.
- Fixed missing link style options in GraphView.
- Fixed parameter browse button in Animator actions targeting an Animator on another GameObject.
- Fixed [CharacterControllerMoveInAir](action:CharacterControllerMoveInAir) acceleration air motion mode.

## [2.0.0 beta 88] - 2026-9-26

### ADDED

- Added Tag option to 2D Physics event actions.
- Added optional StoreGameObject to Physics and 2D Physics event actions.
- Added [DataTableGetRandomWeightedRecord](action:DataTableGetRandomWeightedRecord) action for randomly selecting rows in a table with a weights column.
- Added xml documentation for PlayMaker dlls. Useful for Intellisense and coding agents.
- Added upgrade checks to warn when PlayMaker needs to be re-imported after changing Unity versions.
- Added Name Width options in Variables list view, from Default (30%) to Maximum (60%).
- Added Show/Hide FSM Header option to secondary FSM windows menu (e.g. Variables Window).
- Added *Open in New Window* in Events and Variables menus.

### FIXED

- Fixed Debug Step not advancing FSMs.
- Fixed creating new variables/events inside existing groups.
- Fixed ProjectDatabase sometimes becoming very big and slowing down finding usages.

## [2.0.0 beta 87] - 2026-9-20

### API

- FSM owner references are no longer serialized. Custom tools that access deserialized FsmNode data directly should restore the owner via SetOwner(...) before initialization or traversal.
- Added GlobalEventAsset.Broadcast(object eventData, Component sender)

### ADDED

- Added GameObject child hierarchy actions: [GameObjectGetChild](action:GameObjectGetChild), [GameObjectGetChildren](action:GameObjectGetChildren), [GameObjectGetChildCount](action:GameObjectGetChildCount), [GameObjectFindChild](action:GameObjectFindChild), and [GameObjectFindChildWithTag](action:GameObjectFindChildWithTag).
- Added [GameObjectFindFirstChildMatch](action:GameObjectFindFirstChildMatch) and [GameObjectFindChildMatches](action:GameObjectFindChildMatches) actions to search a GameObject hierarchy with Condition Tests.
- Added [ParticleSystemCollisionSetPlane](action:ParticleSystemCollisionSetPlane ) action.
- Added + button to DataTableComponent inspector to quickly make a new DataTable.
- Added Diagnostic setting for extra logging to find slowdowns etc.

### FIXED

- Allow scene objects in Play Mode global value fields.
- Fixed FSM Templates not responding to some local events in Unity 6.6 player builds, including events sent from UnityEvents.
- Fixed asset browser sorting so assets without a Group appear at the top of the list, and improved list refresh performance.
- Fixed player build warnings for unused editor-only fields in some components.
- Fixed Variables tooltips on Watch button and Used Count.
- Fixed list equality tests in [CheckVariableEquals](action:CheckVariableEquals), [AssertAreEqual](action:AssertAreEqual), and [AssertAreNotEqual](action:AssertAreNotEqual)

## [2.0.0 beta 86] - 2026-9-9

### ADDED

- Added GlobalVariableRef for use in Monobehaviours that want to send events to FSMs.

### FIXED

- Fixed actions in copied states or regions sometimes changing when the original action was edited.
- Fixed NonAlloc actions not updating List results (e.g., PhysicsOverlapBoxNonAlloc).
- Fixed variable Object fields allowing scene object selection in assets.

## [2.0.0 beta 85] - 2026-9-4

### CHANGED

- Enum Definitions now generate next to their `.asset` by default instead of under a separate generated enums folder.

### ADDED

- Added LayerMask filter to [GameObjectFindClosest](action:GameObjectFindClosest) actions.

### FIXED

- Fixed Enum Definition editor error when selecting Flags option.
- Fixed Transform-to-GameObject variable conversion for GameObject fields.
- Fixed alignment of Enum flag fields in action editors.
- Fixed Markdown inline code rendering adding extra lines.
- Fixed internal _assetGuid migration issue in beta 84.
- Fixed warnings in Unity 6.6.

## [2.0.0 beta 84] - 2026-9-1

### CHANGED

- [ApplicationQuit](action:ApplicationQuit) action now exits play mode in the editor.
- [IntegerOperator](action:IntegerOperator) summary now uses mathematical symbols (+ instead of Add).

### ADDED

- Added [DisableRegion](action:DisableRegion), [EnableRegion](action:EnableRegion), and [SetRegionEnabled](action:SetRegionEnabled) actions.
- Added parameters and changed [ListGetNextItem](action:ListGetNextItem) and [ListGetPreviousItem](action:ListGetPreviousItem) so they work more like they did in PM1. Note: CurrentIndex now sets the starting point for the navigation.
- Added [LoopStop](action:LoopStop) variants to check float, integer, string, etc.
- Added [AnimatorTransitionInfo](action:AnimatorGetCurrentTransitionInfo) actions.
- Added [GameObjectFindAncestorWithTag](action:GameObjectFindAncestorWithTag) action.
- Added [ConvertIntegerToFloat](action:ConvertIntegerToFloat) action.
- Added UseVariableTokens option to [StringSelectValue](action:StringSelectValue) action.
- Added gravity options to [TransformFastProjectile](action:TransformFastProjectile) action.
- Added Show Active State setting in Debug toolbar menu.

### FIXED

- Fixed Group foldouts not working in FSM Inputs and Outputs.
- Fixed null error when using global variables in [CallComponentMethod](action:CallComponentMethod) action.
- Fixed loop bug in [AnimatorCheckIsPlaying](action:AnimatorCheckIsPlaying) action.
- Fixed an issue where using an Integer variable via automatic conversion in Float fields could read as 0 instead of the variable’s actual value.
- Fixed EveryFrame mode for [SceneManagerLoadSceneAsync](action:SceneManagerLoadSceneAsyncByName) actions.
- Fixed FsmTemplateComponent Edit button to View the running FSM while playing.
- Fixed [Flappy](addon:samples.flappy) sample. Wasn't using Realtime in Wait actions.

## [2.0.0 beta 83] - 2026-8-25

### ADDED

- Added network syncing of variables. Use a PlayMaker Network Variable Sync component on the same GameObject as the FSM you want to sync.
- Added more networking actions. Update the [Networking](addon:networking) addon and then the [Netcode for GameObjects](addon:netcode-for-gameobjects) addon.
- Added more [networking samples scenes](addon:samples.networking).
- Added optional name field to [GameObjectFindWithTag](action:GameObjectFindWithTag) action.
- Added [ListAddItems](action:ListAddItems) action so you can add multiple variables to a list.
- Added *Add Global Transition* to Parent State context menu.
- Added image drag and drop onto the graph view to create a new Image node.
- Added *Select Icon* to Image nodes to make it easier to select built-in icons.
- Added Size control to Image nodes to size the node using the native image size.
- Added an installer warning for Unity versions 6.3.0 - 6.3.4 that had compatibility issues with third party tools.
- Added some colors to the node colors palette.

### FIXED

- Fixed [String Split](action:StringSplit) errors when selecting Options: Everything.
- Fixed math functions in [ExpressionEvaluatorEvaluate](action:ExpressionEvaluatorEvaluate) actions.
- Fixed an issue where nested event transitions could leave a parallel region with no active state.
- Fixed duplicate OnMouseXXX system events when only the new Input System is enabled.
- Fixed Animate Variable actions sometimes entering an infinite transition loop when short-duration animations completed immediately on the first frame after entering Play Mode.
- Fixed InputShim compile errors with Input System package versions earlier than 1.14.0.
- Fixed a null reference error when checking unused events in prefab FSMs.
- Fixed [SpaceShooter](addon:samples.space-shooter) InputSystem requirement when importing.

## [2.0.0 beta 82] - 2026-8-19

### CHANGED

- Updated the FSM data version. Existing FSMs are upgraded automatically when scenes are opened, which may mark those scenes as dirty.

### ADDED

- ALPHA RELEASE of [Networking](addon:networking) addon. It currently supports [Netcode for GameObjects](addon:netcode-for-gameobjects) but is extensible to other networking solutions. NOTE: This is an ALPHA RELEASE and is not yet ready for production use. There is no automatic variable syncing yet.
- Added parameter browsing support to Animator actions.
- Added Space option to [RigidbodyGetVelocity](action:RigidbodyGetVelocity) actions.
- Added HitEvent, NotHitEvent, and DidHit to [Physics2DRaycast](action:Physics2DRaycast), [Physics2DLinecast](action:Physics2DLinecast), and [PhysicsLinecast](action:PhysicsLinecast) actions.
- Added Exclude Root option to [GameObjectGetComponentsInChildren](action:GameObjectGetComponentsInChildren) and [GameObjectGetComponentsInParent](action:GameObjectGetComponentsInParent) actions.
- Added (Hold) to [InputGetKey](action:InputGetKey), [InputGetAnyKey](action:InputGetAnyKey), and [InputGetButton](action:InputGetButton) names
- Added [GameObjectGetAncestor](action:GameObjectGetAncestor) and [GameObjectGetAncestors](action:GameObjectGetAncestors) actions.

### FIXED

- Fixed Get FSM list actions sharing source list.
- Fixed FSM Input/Output settings not always updating.
- Fixed first-field as key sometimes not working in builds.
- Fixed selected FSM in an additively loaded scene getting "lost" when exiting play mode.
- Fixed EnumList fields in DataDefinitions and DataComponents.

## [2.0.0 beta 81] - 2026-8-11

### CHANGED

- Zoom with right-click drag instead of Alt middle/right click drag.

### IMPROVED

- Improved performance when editing graphs with many regions.

### ADDED

- Added InputSystem binding actions.
- Added [PlayerInputButtonEvents](action:PlayerInputButtonEvents) action.
- Added FSM Input/Output support for InputSystem variables.
- Added [Export/Import CSV](docs:guides/data-tables/data-table-csv/) support for [DataTableComponents](docs:components/data-table/).
- Added Ctrl/Cmd + Alt Click on variable toggles to make a new variable and keep the current value.

### FIXED

- Fixed occasional console errors while editing templates.
- Fixed RunTemplate update timing, especially for physics actions in templates.
- Fixed empty Addons list if there are any empty json files (or read errors).
- Fixed [editor crashes on Linux](https://hutonggames.com/playmakerforum/index.php?topic=26922.0).

## [2.0.0 beta 80] - 2026-8-7

### Added

- Added Copy/Paste support in quaternion action fields.
- Added alt-drag middle or right mouse button to zoom the graph view (useful for wacom support).
- Added Recursive option to [ForEachChild](action:ForEachChild) action.
- Added optional output variable to [FloatRemap](action:FloatRemap) action.
- Added [TweenTransformLocalRotation](action:TweenTransformLocalRotation) action.

### Fixed

- Fixed debug values for input variables.
- Fixed NullReferenceException when selecting a list variable in actions like List Remove.
- Fixed the occasional NullReferenceException when deleting states in prefabs.
- Fixed AnimationCurve and Gradient values not always saving when creating variables in the new variable dialog from an action field.
- Fixed auto-selection of new Result variable in [GameObjectGetComponentsInChildren](action:GameObjectGetComponentsInChildren) action.
- Fixed [CheckGameObject](action:CheckGameObject) and [LoopSkip__CheckGameObject](action:LoopSkip__CheckGameObject) to allow checking against null.
- Fixed Comment Node checkboxes not updating the Markdown source.
- Fixed [TransformSetLocalRotation](action:TransformSetLocalRotation) so you can enter a constant value.
- Hide WorldUp in [TransformLookAtDirection](action:TransformLookAtDirection) when not used.

## [2.0.0 beta 79] - 2026-8-4

### Added

- Added Runtime Errors for actions that report runtime errors or throw exceptions. These errors are shown on actions and in the error finders.
- Added [LoadGameFromString](action:LoadGameFromString) and [SaveGameToString](action:SaveGameToString) actions.
- Added [EncryptString](action:EncryptString) and [DecryptString](action:DecryptString) actions.
- Added [UnityWebRequest](addon:unity-web-request) addon.
- Added [AssetBundle](addon:asset-bundle) addon.
- Added [Tools > Custom Action Wizard](menu:PlayMaker/Tools/Custom Action Wizard...). This is a 1.0 version that makes the outline of an action; you still need to implement the Execute method.
- Added Smooth Time and Max Speed options to [TransformAlignToDirection](action:TransformAlignToDirection) and [TransformAlignToDirection2D](action:TransformAlignToDirection2D) actions.
- Added Space setting and debug gizmos to [AimCanShootAtPoint](action:AimCanShootAtPoint) action.
- Added API to set [custom action category icons](docs:api/custom-actions/action-category-icons/).

## [2.0.0 beta 78] - 2026-8-1

### Changed

- Added [PlayerInput](category:InputSystem/PlayerInput) and [InputAction](category:InputSystem/InputAction) actions to base install (instead of an Addon).
- Optimized textures in [Space Shooter](addon:space-shooter) sample to reduce install package size.

### Added

- Added a note to InputAction actions about enabling the InputAction.
- Added [PlayerInputSimpleLook](action:PlayerInputSimpleLook) and [InputActionSimpleLook](action:InputActionSimpleLook) actions.
- Ctrl+click Edit buttons in FSM Component inspectors to open the FSM in a new window.

### Fixed

- Fixed [OnBecameInvisible](docs:guides/system-events/) system event.
- Fixed list view focus when switching tabs so delete, ctrl+c, ctrl+v, and ctrl+x work as expected.
- Fixed [GameObject Tag actions re-entry bug](https://hutonggames.com/playmakerforum/index.php?topic=26897.0).
- Fixed Scene GUI errors in [TransformClampRotation](action:TransformClampRotation) and [TransformMoveTowardsPosition](action:TransformMoveTowardsPosition) actions when using variables.
- Fixed [TransformCheckIsVisible](action:TransformCheckIsVisible) missing description.
- Fixed FSM log errors not added before Error Pause breaks.
- Fixed console errors when hovering variable selectors in the Action Browser preview.
- Fixed auto-selection of new FSMs when multiple FSM Editors are open.

## [2.0.0 beta 77] - 2026-7-26

### Improved

- Improved performance when running many FSMs.

### Added

- Added PlayerInputGetMoveVector2/Vector3 actions in [PlayerInput Addon](addon:input-system.player-input).
- Added InputActionGetMoveVector2/Vector3 actions in [InputAction Addon](addon:input-system.input-action).
- Added CHANGELOG.md to install package.

### Fixed

- Fixed [Global Variables occasionally losing their type](https://hutonggames.com/playmakerforum/index.php?topic=26887.0).
- Fixed [variable selection errors after deleting global variables](https://hutonggames.com/playmakerforum/index.php?topic=26887.0).
- Fixed an infinite loop when a DataRecord had a field using the same DataDefinition as the record itself.
- Fixed [CharacterControllerMoveOnGround](action:CharacterControllerMoveOnGround) [downward velocity bug](https://hutonggames.com/playmakerforum/index.php?topic=26886.0).
- Fixed [NextFrameEvent](action:NextFrameEvent) update mode (it requires EveryFrame).
- Fixed [SetObjectProperty](action:SetObjectProperty) not selecting the GameObject Active (Bool) property.
- Fixed property setter dropdowns showing read-only instance properties.
- Fixed [namespace conflict](https://hutonggames.com/playmakerforum/index.php?topic=26883.msg114590) with StateMachine.
- Fixed [LoadSceneByIndex needing a Result variable](https://hutonggames.com/playmakerforum/index.php?topic=26888.0).
- Fixed optional fields being required in some actions.
- Fixed Auto Process Prefabs setting when updating samples to URP.

## [2.0.0 beta 76] - 2026-7-10

### Fixed

- Fixed Bool Is True summary.
- Fixed alignment of Enum Flags fields.

## [2.0.0 beta 75] - 2026-7-7

## Added

- Added [WaitForFrames](action:WaitForFrames) action.
- Added DidHit output to Raycast actions.

### Fixed

- Fixed null ref error when removing DataDefinition from a DataComponent.
- Fixed new state name when dragging some actions (e.g., Loop State or Tween actions) into the graph view.

## [2.0.0 beta 74] - 2026-7-4

### Changed

- Show relative path in search result action category headers.
- Allow IntegerRef and FloatRef write conversions in actions.

### Added

- Added [TransformMoveAwayFromPosition](action:TransformMoveAwayFromPosition) action.
- Added [FloatSpring](action:FloatSpring), [Vector2Spring](action:Vector2Spring), [Vector3Spring](action:Vector3Spring) for spring like oscillations.
- Added [TransformSquashAndStretch](action:TransformSquashAndStretch) and [TransformSquashAndStretch2D](action:TransformSquashAndStretch2D) actions. [FloatSpring](action:FloatSpring) is a good input to control these if you want bouncy reactions.
- Added [RandomGetGaussian](action:RandomGetGaussian), [RandomGetGaussianVector2](action:RandomGetGaussianVector2), [RandomGetGaussianVector3](action:RandomGetGaussianVector3) and actions.
- Added [PostProcessStackV2 Addon](addon:post-processing-stack-v2) and [URP Volumes Addons](addon:universal-render-pipeline-volumes) for post-processing control.
- Added a Hide button to [Addons Browser](menu:PlayMaker/Addons) to hide tags you're not interested in.
- Added experimental [Sketch Addon](addon:sketch) and [Sketch Samples](addon:samples.sketch) for [Processing](https://processing.org/) style sketching.
- Added experimental [Image Processing Addon](addon:image-processing) for performant image processing.
- Added dotted lines to show [GotoState](action:GotoState) connections in the Graph View.
- Added a Restore On Exit option to Flicker actions.

### Fixed

- Fixed undo/redo when swapping an action with the convert menu.
- Fixed editor performance when selecting a state that rapidly enters/exits while playing, such as a tight loop between two states.
- Fixed editor performance when many visible variable values change rapidly while playing.
- Fixed dropping actions into manually resized parent states so the new state is in the parent state.
- Fixed expanding parent state sometimes overlapping other states.
- Fixed rendering artifacts when pasting text into a Markdown edit field.
- Fixed URP shader errors in samples when URP was not enabled.

## [2.0.0 beta 73] - 2026-6-23

### Changed

- Removed private beta information from the Welcome Window in preparation for public release.
- Tweaked category list view headers:
  - The main header and sticky header are now separate.
  - The main header always shows the selected category and has clickable breadcrumbs. This makes it clearer which category you're searching inside.
  - The sticky header shows the last category that scrolled offscreen.

### Improved

- Better summaries for [DataTableAddRow](action:DataTableAddRow) and [DataTableSetRowValues](action:DataTableSetRowValues) actions.

### Fixed

- Fixed shortened string values disappearing in action summaries.

## [2.0.0 beta 72] - 2026-6-19

### Changed

- Improved [Global Variable Text Binding](https://hutonggames.com/playmaker/docs/guides/ui-widgets/helpers/global-variable-text-binding/) UI.

### Added

- Added an Orange and Blue color to the node color picker.

### Fixed

- Fixed errors in Unity 6.5 (use the new 6.5 unitypackage)
- Fixed missing Sent By section in Transition inspector.

## [2.0.0 beta 71] - 2026-6-16

### Added

- Added raycast outputs to [InputMousePickEvent](action:InputMousePickEvent) action.
- Added [NavMeshPathDebugDraw](action:NavMeshDebugDraw) action to debug NavMeshPaths.
- Added [NavMeshPathGetNextCorner](action:NavMeshPathGetNextCorner) action to more easily use a NavMeshPath without a NavMeshAgent.
- Added documentation for [Global Variable Text Binding](https://hutonggames.com/playmaker/docs/guides/ui-widgets/helpers/global-variable-text-binding/).
- Added a few more controls to  [UIToolkit Samples](addon:samples.ui-toolkit).
- Added screenshots for all samples in [Addons](menu:PlayMaker/Addons).

### Fixed

- Fixed null exception errors [NavMeshCalculatePath](action:NavMeshCalculatePath) actions.
- Fixed disabling [Debug FSM](docs:components/debug-fsm/) while playing.
- Fixed missing UI Tag in [UGUI Samples](addon:ui).
- Fixed NavMeshPath variable icon.

## [2.0.0 beta 70] - 2026-6-13

### Changed

- Removed some internal PlayMaker methods from [CallComponentMethod](action:CallComponentMethod) method selectors.
- Tweaked formatting of method return type in CallMethod actions.
- Improved the Save System Settings inspector.

### Added

- Added [TouchEvent](action:TouchEvent) and [TouchObjectEvent](action:TouchObjectEvent) actions for the new Input System.
- Added [InputTouchEvent](action:InputTouchEvent) and [InputTouchObjectEvent](action:InputTouchObjectEvent) actions for the legacy input system.
- Added [GetFsmState](action:GetFsmState), [GotoPreviousState](action:GotoPreviousState), and [GetPreviousStateName](action:GetPreviousStateName).
- Added [ListGetLastItem](action:ListGetLastItem), [ListGetPreviousItem](action:ListGetPreviousItem), and [ListSwapItems](action:ListSwapItems).
- Added some sound effects to [Space Shooter](addon:space-shooter) sample.

### Fixed

- Fixed Null reference exception in CallMethod selector.

## [2.0.0 beta 69] - 2026-6-10

### Changed

- Moved WebCam and Location Services to addons so you don't need to set permissions if you don't use them.
- Addons now use version info to measure Needs Update. If local files differ from the package you still get a refresh option.
- Improved action browser search by replacing the old search index with a simpler in-memory search system.

### Added

- Added Check Usages and Remove buttons in the Addons window.

## [2.0.0 beta 68] - 2026-6-2

### Changed

- More work on [SpaceShooter Sample](addon:space-shooter). It's changed enough that you should delete the folder before re-importing it.
    - Re-worked movement tutorial to advance on player progress.
    - Added collect beacons flight training.
    - Added shoot sentry turrets combat training.
    - Added SOS mission and pirate ambush.
- Changed graph view Broadcast Icon to show events sent to other GameObjects (not just Broadcast Events).

### Added

- Added pasting of copied regions as new FSMs.
- Added Rect variable properties: center, position, and size.
- Added option to use first string field in the DataDefinition as the DataTable key.
- Added [UIToolkit Addon](addon:ui-toolkit) and [UIToolkit Samples](addon:samples.ui-toolkit). Not 100% complete, but should cover common UI needs.
- Added EnhancedTouch actions to Input System [Touch Addon](addon:input-system.touch) actions.
- Added TargetCone generator and validator blocks for [FindValidRandomPosition] action.
- Added TrueEvent and FalseEvent to [EvaluateBooleanExpression](action:EvaluateBooleanExpression).
- Added [TransformOnChildCountChanged](action:TransformOnChildCountChanged) action.
- Added [FlickerCanvasGroup](action:FlickerCanvasGroup) and [FlickerGraphic](action:FlickerGraphic) actions.
- Added Use Variable Tokens option to more actions. E.g. [GameObjectSetName](action:GameObjectSetName).
- Added [DebugVariable](action:DebugVariable) action to debug a specific variable while in a state.
- Added Debug Panel Scale setting in [PlayMaker Settings](menu:PlayMaker/Settings).

### Fixed

- Fixed Exclude Self in [BroadcastEvent](action:BroadcastEvent). It could sometimes interrupt ForEach loops.
- Fixed <, >, and & rendering in action summaries, e.g., in ExpressionEvaluator actions.
- Fixed re-importing Playmaker after previously removing it from the project.
- Fixed GlobalObjectId warnings after deleting assets.
- Fixed sample billboard components in URP.

## [2.0.0 beta 67] - 2026-5-24

### Interactables

- [Interactable system](docs:guides/interactables/) has changed a bit in this release. This might require setup changes in your project.
- Added [Interactor component](docs:guides/interactables/interactor-component/). Use [InteractorUpdate](action:InteractorUpdate) instead of GameObjectUpdateInteractables (now obsolete).
- Streamlined [Interactable component](docs:guides/interactables/interactable-component/). Added **Inside Trigger** and **Measurement Space** options.
- Added docking setup to [Interactable component](docs:guides/interactables/interactable-component/). Used by [GameObjectDockWithInteractable](action:GameObjectDockWithInteractable) action.
- Added [PlayMaker > Browsers > Interactables](menu:PlayMaker/Browsers/Interactables) to browse all interactable objects in the scene.
- Reworked [First Person Samples](addon:first-person) to use the new Interactor component and actions.

### Changed

- Improved action summary tooltips. Shows parameter name and description.
- Allow selection of compatible variable properties (not just exact types).
- Meter components now set the current value in OnEnable.
- Show regions in the minimap.

### Added

- Added [PlayMaker > Debug > Find Obsolete Actions](menu:PlayMaker/Debug/Find Obsolete Actions) to make it easier to find deprecated actions.
- Added **RowNotFound** policy to DataTable actions like [DataTableGetRowValues](action:DataTableGetRowValues).
- Added constraints to [CharacterControllerClimb](action:CharacterControllerClimb) action.
- Added a tilted ladder to ClimbLadder scene in [First Person Samples](addon:first-person).
- Added line docking to ClimbWall scene in [First Person Samples](addon:first-person).
- Added [RigidbodyPickUp](action:RigidbodyPickUp), [RigidbodyDrop](action:RigidbodyDrop), and [RigidbodyThrow](action:RigidbodyThrow) actions. Updated Pickup and Throw scenes in [First Person Samples](addon:first-person).
- Added [Rigidbody2DPickUp](action:Rigidbody2DPickUp), [Rigidbody2DDrop](action:Rigidbody2DDrop), and [Rigidbody2DThrow](action:Rigidbody2DThrow) actions.
- Added [RandomGetPointOffscreen](action:RandomGetPointOffscreen) action and offscreen blocks for [FindValidRandomPosition](action:FindValidRandomPosition) and [FindValidRandomPosition2D](action:FindValidRandomPosition2D) actions.
- Added Enemy scenes to [Top-Down Shooter Samples](addon:top-down-shooter).

### Fixed

- Fixed actions that should be allowed to set null values. E.g., [ImageSetSprite](action:ImageSetSprite).
- Fixed [CharacterControllerClimb](action:CharacterControllerClimb) action so LookDirection respect input direction. Forward moves in look direction, back moves in opposite direction.
- Fixed [CharacterControllerCheckIsGrounded (SphereCast)](action:CharacterControllerCheckIsGrounded__SphereCast) action false positives.
- Fixed Stopwatch meter in [Shooting Gallery Sample](addon:shooting-gallery).


