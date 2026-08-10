using Game.ReadOnly;

namespace Game
{
    using UnityEngine;

    public static class DropEvaluator
    {
        public static ItemConfigSO Evaluate(ItemConfigSO spawnerConfig)
        {
            float randomValue = Random.value;
            float cumulative = 0f;

            foreach (DropRate dropRate in spawnerConfig.DropRates)
            {
                cumulative += dropRate.probability;
                if (randomValue <= cumulative)
                    return dropRate.itemConfig;
            }

            return spawnerConfig.DropRates.Count > 0 ? spawnerConfig.DropRates[0].itemConfig : null;
        }
    }
}