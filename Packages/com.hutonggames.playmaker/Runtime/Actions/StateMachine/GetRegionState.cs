using System;
using HutongGames.PlayMaker.FSM;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    [Serializable]
    [ActionCategory(Category.StateMachine)]
    [ActionDescription("Get the active state name of a Region.")]
    public class GetRegionState : BaseAction
    {
        [Tooltip("The target Region.")]
        [SerializeReference]
        private RegionNode _region;

        [Tooltip("Store the Region's active state name in a string variable.")]
        [SerializeField, WriteOnly]
        private StringRef _storeResult;

        [Tooltip("Use the full state path for nested states (e.g., Walking/Slow). Otherwise use only the state name.")]
        [SerializeField, DefaultValue(false)]
        private BoolVar _useFullPath;

        public override bool CanExecute() => _region != null;

        public override string ErrorCheck()
        {
            if (_region == null)
            {
                return "Missing target Region.";
            }

            return State != null && _region.Fsm != State.Fsm
                ? "Target Region must belong to the same FSM."
                : null;
        }

        public override void Execute()
        {
            if (_storeResult == null) return;

            var state = _region?.ActiveState;
            _storeResult.Value = state == null
                ? string.Empty
                : _useFullPath.Value ? state.GetDisplayPath(true, "/") : state.Name;
        }

        public override string GetSummary() => "Get {_region} state -> {_storeResult}";
    }
}
