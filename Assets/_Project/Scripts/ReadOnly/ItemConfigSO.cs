using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game.ReadOnly
{
    [Serializable]
    public struct DropRate
    {
        public ItemConfigSO itemConfig;
        [Range(0f, 1f)] public float probability;
    }
    
    [CreateAssetMenu(menuName = "Game/Config/Item")]
    public class ItemConfigSO : ScriptableObject
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public int Level { get; private set; } = 1;
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public bool IsSpawner { get; private set; }
        [field: SerializeField] public List<DropRate> DropRates { get; private set; } = new();
    }
}