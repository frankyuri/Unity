using System.Collections.Generic;
using UnityEngine;

namespace UndergroundCatEmpire
{
    [CreateAssetMenu(fileName = "NewRoomData", menuName = "UndergroundCatEmpire/RoomData")]
    public class RoomData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField] private RoomType roomType;
        [SerializeField] private string displayName;
        [SerializeField] private string description;

        [Header("Level Settings")]
        [SerializeField] private int maxLevel = 5;
        [SerializeField] private List<double> levelValues = new List<double>();

        [Header("Cost")]
        [SerializeField] private double buildCost;
        [SerializeField] private double baseUpgradeCost;

        // --- Public Properties ---
        public RoomType RoomType => roomType;
        public string DisplayName => displayName;
        public string Description => description;
        public int MaxLevel => maxLevel;
        public List<double> LevelValues => levelValues;
        public double BuildCost => buildCost;
        public double BaseUpgradeCost => baseUpgradeCost;

        /// <summary>
        /// Returns the effect value for a given level (1-indexed).
        /// Returns 0 if level is out of range.
        /// </summary>
        public double GetValueAtLevel(int level)
        {
            int index = level - 1;
            if (index >= 0 && index < levelValues.Count)
            {
                return levelValues[index];
            }
            Debug.LogWarning($"[RoomData] Level {level} out of range for {displayName}. Returning 0.");
            return 0;
        }
    }
}
