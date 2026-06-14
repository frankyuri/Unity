using System.Collections.Generic;
using UnityEngine;

namespace UndergroundCatEmpire
{
    public class RoomManager : MonoBehaviour
    {
        private Dictionary<RoomType, RoomData> _roomDatabase = new Dictionary<RoomType, RoomData>();

        public void Initialize()
        {
            RoomData[] loadedRooms = Resources.LoadAll<RoomData>("Rooms");
            foreach (var r in loadedRooms)
            {
                _roomDatabase[r.RoomType] = r;
            }
            Debug.Log($"[RoomManager] Initialize() \u2013 Loaded {_roomDatabase.Count} rooms.");
        }

        public RoomData GetRoomData(RoomType type)
        {
            if (_roomDatabase.TryGetValue(type, out var data))
                return data;
            return null;
        }

        public double GetBuildCost(RoomType roomType)
        {
            var data = GetRoomData(roomType);
            return data != null ? data.BuildCost : 0;
        }

        public double GetUpgradeCost(RoomType roomType, int currentLevel)
        {
            var data = GetRoomData(roomType);
            if (data == null) return 0;
            // Formula: BaseCost * currentLevel ^ 1.7
            return System.Math.Floor(data.BaseUpgradeCost * System.Math.Pow(currentLevel, 1.7));
        }

        public bool CanUpgrade(int cellIndex)
        {
            var cell = GameManager.Instance.GridMgr.GetCell(cellIndex);
            if (cell == null || cell.Status != GridCellStatus.Built) return false;

            var data = GetRoomData(cell.RoomType);
            if (data == null || cell.RoomLevel >= data.MaxLevel) return false;

            double cost = GetUpgradeCost(cell.RoomType, cell.RoomLevel);
            return GameManager.Instance.ResourceMgr.CanAfford(cost);
        }

        public void UpgradeRoom(int cellIndex)
        {
            if (!CanUpgrade(cellIndex)) return;

            var cell = GameManager.Instance.GridMgr.GetCell(cellIndex);
            double cost = GetUpgradeCost(cell.RoomType, cell.RoomLevel);

            GameManager.Instance.ResourceMgr.SpendCans(cost);
            cell.RoomLevel++;

            RecalculateAll();
            
            if (GameManager.Instance.UIMgr != null)
                GameManager.Instance.UIMgr.RefreshGridUI();
            if (GameManager.Instance.SaveMgr != null)
                GameManager.Instance.SaveMgr.Save();

            Debug.Log($"[RoomManager] Upgraded cell {cellIndex} ({cell.RoomType}) to Lv.{cell.RoomLevel} for {cost} cans.");
        }

        // --- Aggregation ---

        public int GetTotalRoomLevel(RoomType type)
        {
            int total = 0;
            if (GameManager.Instance.GridMgr == null) return 0;

            for (int i = 0; i < GridManager.GRID_SIZE; i++)
            {
                var cell = GameManager.Instance.GridMgr.GetCell(i);
                if (cell != null && cell.Status == GridCellStatus.Built && cell.RoomType == type)
                {
                    total += cell.RoomLevel;
                }
            }
            return total;
        }

        public double GetTotalRoomEffect(RoomType type)
        {
            double total = 0;
            if (GameManager.Instance.GridMgr == null) return 0;

            for (int i = 0; i < GridManager.GRID_SIZE; i++)
            {
                var cell = GameManager.Instance.GridMgr.GetCell(i);
                if (cell != null && cell.Status == GridCellStatus.Built && cell.RoomType == type)
                {
                    var data = GetRoomData(type);
                    if (data != null)
                    {
                        total += data.GetValueAtLevel(cell.RoomLevel);
                    }
                }
            }
            return total;
        }

        public void RecalculateAll()
        {
            if (GameManager.Instance.CatMgr != null)
                GameManager.Instance.CatMgr.RecalculateCatCapacity();
            if (GameManager.Instance.ResourceMgr != null)
                GameManager.Instance.ResourceMgr.RecalculateProduction();
        }
    }
}
