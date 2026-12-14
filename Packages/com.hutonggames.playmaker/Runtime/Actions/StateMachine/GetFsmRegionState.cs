using System;
using HutongGames.PlayMaker.FSM;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    [Serializable]
    [ActionCategory(Category.StateMachine)]
    [ActionDescription("Get the active state name of a Region in an FSM.")]
    public class GetFsmRegionState : BaseAction
    {
        [Tooltip("The FSM that contains the Region.")]
        [SerializeField]
        private BaseFsmComponentVar _fsmComponent;

        [Tooltip("The Region name, or its full path to distinguish Regions with the same name.")]
        [SerializeField]
        private StringVar _regionName;

        [Tooltip("Store the Region's active state name in a string variable.")]
        [SerializeField, WriteOnly]
        private StringRef _storeResult;

        [Tooltip("Use the full state path for nested states. Otherwise use only the state name.")]
        [SerializeField, DefaultValue(false)]
        private BoolVar _useFullPath;

        [Tooltip("Log an error if the FSM or Region is not found.")]
        [SerializeField]
        private bool _logError = true;

        public override bool CanStart() => CheckParameters(_fsmComponent, _regionName, _storeResult);

        public override bool CanExecute() => CheckParameters(_regionName, _storeResult);

        public override void Execute()
        {
            if (_storeResult == null) return;

            _storeResult.Value = string.Empty;

            var fsm = _fsmComponent?.Value ? _fsmComponent.Value.Fsm : null;
            if (fsm == null)
            {
                if (_logError) LogError("FSM not found.");
                return;
            }

            var region = FindRegion(fsm, _regionName?.Value);
            if (region == null)
            {
                if (_logError) LogError("Region not found: " + _regionName?.Value);
                return;
            }

            var state = region.ActiveState;
            if (state != null)
            {
                _storeResult.Value = _useFullPath != null && _useFullPath.Value
                    ? state.GetDisplayPath(true, "/")
                    : state.Name;
            }
        }

        public override string GetSummary() => "Get {_fsmComponent} {_regionName} state -> {_storeResult}";

        private static RegionNode FindRegion(FsmNode fsm, string regionName)
        {
            if (string.IsNullOrEmpty(regionName)) return null;

            RegionNode nameMatch = null;
            foreach (var region in fsm.CollectChildren<RegionNode>())
            {
                if (region.GetDisplayPath(true, "/") == regionName) return region;
                if (nameMatch == null && region.Name == regionName) nameMatch = region;
            }

            return nameMatch;
        }
    }
}
