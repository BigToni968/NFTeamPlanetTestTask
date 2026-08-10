using System.Collections.Generic;
using UnityEngine;

namespace Game.ReadOnly
{
    [CreateAssetMenu(menuName = "Game/Config/Merge")]
    public class MergeChainSO : ScriptableObject
    {
        [field: SerializeField] public List<ItemConfigSO> Chain { get; private set; } = new();

        public ItemConfigSO GetNextLevel(ItemConfigSO current)
        {
            int index = Chain.IndexOf(current);
            return (index != -1 && index + 1 < Chain.Count) ? Chain[index + 1] : null;
        }
    }
}