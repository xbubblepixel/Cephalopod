#if UNITY_6000_6_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Hierarchy;
using Unity.Hierarchy.Editor;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HutongGames.PlayMaker.Editor
{
    internal static class PlayMakerIconColumn
    {
        private const string ColumnId = "HutongGames.PlayMaker/Icon";
        private const string FsmInterfaceName = "HutongGames.PlayMaker.FSM.IHasFsm";
        private const string EditorCommandsName = "HutongGames.PlayMaker.Editor.Commands";
        private const int IconSize = 14;

        // This source assembly also ships alongside the precompiled PlayMaker runtime.
        private static readonly Type _fsmInterface =
            Type.GetType(FsmInterfaceName + ", HutongGames.PlayMaker") ??
            Type.GetType(FsmInterfaceName + ", PlayMaker.Runtime");

        [NoAutoStaticsCleanup]
        private static readonly Dictionary<HierarchyViewCell, GameObject> _boundCells = new();

        [NoAutoStaticsCleanup]
        private static readonly List<Component> _components = new();

        [NoAutoStaticsCleanup]
        private static readonly HashSet<GameObject> _changedObjects = new();

        [NoAutoStaticsCleanup]
        private static Texture2D _icon;

        private static Texture2D Icon => _icon ? _icon : (_icon = Resources.Load<Texture2D>("playmakerIconSmall"));

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            if (_fsmInterface == null) return;

            ObjectChangeEvents.changesPublished += OnObjectsChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [HierarchyViewColumnDescriptor(ColumnId)]
        private static void DescribeColumn(HierarchyViewColumnDescriptor descriptor)
        {
            descriptor.Title = "PlayMaker Icon";
            descriptor.Tooltip = "Shows which GameObjects have PlayMaker FSM components";
            descriptor.MakeHeader = () =>
            {
                var header = new VisualElement
                {
                    tooltip = descriptor.Tooltip,
                    style = { flexGrow = 1, alignItems = Align.Center, justifyContent = Justify.Center }
                };
                header.Add(CreateIcon());
                return header;
            };
            // Unity 6.6 invokes all three callbacks whenever a custom header is supplied.
            descriptor.BindHeader = static (_, _) => { };
            descriptor.UnbindHeader = static (_, _) => { };
            descriptor.DestroyHeader = static (_, _) => { };
            descriptor.DefaultPriority = 1000;
            descriptor.DefaultWidth = 28;
            descriptor.DefaultVisibility = true;
        }

        [HierarchyViewCellDescriptor(ColumnId, typeof(HierarchyGameObjectHandler))]
        private static void DescribeCell(HierarchyViewCellDescriptor descriptor)
        {
            descriptor.BindCell = BindCell;
            descriptor.UnbindCell = cell => _boundCells.Remove(cell);
        }

        private static void BindCell(HierarchyViewCell cell)
        {
            var gameObject = ((HierarchyGameObjectHandler)cell.Handler).GetGameObject(cell.Node);
            _boundCells[cell] = gameObject;
            UpdateCell(cell, gameObject);
        }

        private static void UpdateCell(HierarchyViewCell cell, GameObject gameObject)
        {
            var hasFsm = false;
            var hasEnabledFsm = false;
            if (gameObject && _fsmInterface != null)
            {
                gameObject.GetComponents(_fsmInterface, _components);
                foreach (var component in _components)
                {
                    if (!component) continue;

                    hasFsm = true;
                    if (component is Behaviour { enabled: true })
                    {
                        hasEnabledFsm = true;
                        break;
                    }
                }
                _components.Clear();
            }

            cell.IsDefaultValue = !hasFsm;
            var icon = cell.Q<Image>();
            if (!hasFsm)
            {
                icon?.RemoveFromHierarchy();
                return;
            }

            if (icon == null)
            {
                icon = CreateIcon();
                icon.pickingMode = PickingMode.Position;
                icon.tooltip = GetFsmTooltip(gameObject);
                icon.RegisterCallback<PointerEnterEvent>(RefreshIconTooltip);
                icon.AddManipulator(new Clickable(() => OpenFsmFromIcon(icon)));
                cell.Add(icon);
            }

            var opacity = hasEnabledFsm ? 1f : 0.3f;
            if (icon.style.opacity != opacity)
            {
                icon.style.opacity = opacity;
            }
        }

        private static Image CreateIcon() => new()
        {
            image = Icon,
            scaleMode = ScaleMode.ScaleToFit,
            pickingMode = PickingMode.Ignore,
            style = { width = IconSize, height = IconSize, alignSelf = Align.Center }
        };

        private static void RefreshIconTooltip(PointerEnterEvent evt)
        {
            if (evt.currentTarget is not Image icon || !TryGetIconGameObject(icon, out var gameObject)) return;
            icon.tooltip = GetFsmTooltip(gameObject);
        }

        private static bool TryGetIconGameObject(Image icon, out GameObject gameObject)
        {
            gameObject = null;
            return _fsmInterface != null && icon.parent is HierarchyViewCell cell &&
                   _boundCells.TryGetValue(cell, out gameObject) && gameObject;
        }

        private static void OpenFsmFromIcon(Image icon)
        {
            if (!TryGetIconGameObject(icon, out var gameObject)) return;

            // Use the same editor command with the source assembly or an already-built DLL.
            var commands = Type.GetType(EditorCommandsName + ", HutongGames.PlayMaker.Editor") ??
                           Type.GetType(EditorCommandsName + ", PlayMaker.Editor");
            var editFsm = commands?.GetMethod("EditFsm", new[] { _fsmInterface, typeof(bool) });
            if (editFsm == null) return;

            var components = Array.FindAll(gameObject.GetComponents(_fsmInterface), component => component);
            if (components.Length == 0) return;
            if (components.Length == 1)
            {
                Open(components[0]);
                return;
            }

            var menu = new GenericDropdownMenu();
            for (var i = 0; i < components.Length; i++)
            {
                var component = components[i];
                // Keep identically named FSMs as separate entries in Unity's menu.
                var label = GetFsmName(component) + new string('\u200b', i + 1);
                menu.AddItem(label, false, () => Open(component));
            }
            menu.DropDown(icon.worldBound, icon, DropdownMenuSizeMode.Auto);

            void Open(Component component)
            {
                if (component) editFsm.Invoke(null, new object[] { component, false });
            }
        }

        private static string GetFsmTooltip(GameObject gameObject)
        {
            var tooltip = new StringBuilder();
            foreach (var component in gameObject.GetComponents(_fsmInterface))
            {
                if (!component) continue;

                if (tooltip.Length > 0) tooltip.AppendLine();
                tooltip.Append(GetFsmName(component));
            }
            return tooltip.ToString();
        }

        private static string GetFsmName(Component component)
        {
            // FsmName includes template instance names. Other IHasFsm components expose the node directly.
            var nameProperty = component.GetType().GetProperty("FsmName");
            var fsmName = nameProperty?.GetValue(component) as string;
            if (nameProperty == null)
            {
                var fsmProperty = _fsmInterface.GetProperty("Fsm");
                var fsm = fsmProperty?.GetValue(component);
                if (fsm != null)
                {
                    fsmName = fsmProperty.PropertyType.GetProperty("Name")?.GetValue(fsm) as string;
                }
            }

            return string.IsNullOrWhiteSpace(fsmName) ? "(Unnamed FSM)" : fsmName;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state is PlayModeStateChange.EnteredPlayMode or PlayModeStateChange.EnteredEditMode)
            {
                RefreshBoundCells();
            }
        }

        private static void OnObjectsChanged(ref ObjectChangeEventStream stream)
        {
            if (_boundCells.Count == 0) return;

            for (var i = 0; i < stream.length; i++)
            {
                switch (stream.GetEventType(i))
                {
                    case ObjectChangeKind.ChangeGameObjectStructure:
                        stream.GetChangeGameObjectStructureEvent(i, out var structureChange);
                        if (EditorUtility.EntityIdToObject(structureChange.entityId) is GameObject gameObject && gameObject)
                        {
                            _changedObjects.Add(gameObject);
                        }
                        break;
                    case ObjectChangeKind.ChangeGameObjectOrComponentProperties:
                        stream.GetChangeGameObjectOrComponentPropertiesEvent(i, out var propertyChange);
                        if (EditorUtility.EntityIdToObject(propertyChange.entityId) is Behaviour behaviour &&
                            behaviour && _fsmInterface.IsInstanceOfType(behaviour))
                        {
                            _changedObjects.Add(behaviour.gameObject);
                        }
                        break;
                    case ObjectChangeKind.ChangeGameObjectStructureHierarchy:
                    case ObjectChangeKind.UpdatePrefabInstances:
                        _changedObjects.Clear();
                        RefreshBoundCells();
                        return;
                }
            }

            if (_changedObjects.Count == 0) return;

            foreach (var pair in _boundCells)
            {
                if (_changedObjects.Contains(pair.Value))
                {
                    UpdateCell(pair.Key, pair.Value);
                }
            }
            _changedObjects.Clear();
        }

        private static void RefreshBoundCells()
        {
            foreach (var pair in _boundCells)
            {
                UpdateCell(pair.Key, pair.Value);
            }
        }
    }
}
#endif
