using System;
using HutongGames.PlayMaker.SaveSystem;
using JetBrains.Annotations;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    [Serializable, PublicAPI]
    [ActionCategory(Category.DataTable)]
    [ActionDescription("Load all eligible loaded DataTables from a save profile.")]
    public sealed class DataTableLoadAll : BaseAction
    {
        [OptionalField]
        [Tooltip("Optional profile id. If empty, uses the current profile.")]
        public string ProfileId;

        public override void Execute()
        {
            try
            {
                SaveManager.LoadDataTables(ProfileId);
            }
            catch (Exception e)
            {
                LogError(e.Message);
            }
            finally
            {
                Finish();
            }
        }

        public override string GetSummary()
        {
            var profile = string.IsNullOrWhiteSpace(ProfileId) ? "Current Profile" : ProfileId;
            return $"Load All DataTables ({profile})";
        }
    }
}
