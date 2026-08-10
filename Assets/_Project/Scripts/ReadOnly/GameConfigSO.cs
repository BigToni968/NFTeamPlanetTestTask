using UnityEngine;

namespace Game.ReadOnly
{
    [CreateAssetMenu(menuName = "Game/Config/GameConfig")]
    public class GameConfigSO : ScriptableObject
    {
        [field: SerializeField] public int Columns { get; private set; } = 7;
        [field: SerializeField] public int Rows { get; private set; } = 9;
        [field: SerializeField] public float SpawnerTimerDuration { get; private set; } = 10f;
        [field: SerializeField] public MergeChainSO RegularItemsChain { get; private set; }
        [field: SerializeField] public MergeChainSO SpawnerItemsChain { get; private set; }
    }
}