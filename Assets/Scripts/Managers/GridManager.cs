using System.Collections.Generic;
using UnityEngine;

namespace UndergroundCatEmpire
{
    public class GridManager : MonoBehaviour
    {
        public const int GRID_SIZE = 9;

        private GridCell[] _cells;

        public void Initialize()
        {
            _cells = new GridCell[GRID_SIZE];
            for (int i = 0; i < GRID_SIZE; i++)
            {
                _cells[i] = new GridCell(i);
            }

            // Set initial MVP rooms (cells 0, 1, 4)
            _cells[0].Status = GridCellStatus.Built;
            _cells[0].RoomType = RoomType.Mine;
            _cells[0].RoomLevel = 1;

            _cells[1].Status = GridCellStatus.Built;
            _cells[1].RoomType = RoomType.Dormitory;
            _cells[1].RoomLevel = 1;

            _cells[2].Status = GridCellStatus.Empty;
            _cells[3].Status = GridCellStatus.Empty;

            _cells[4].Status = GridCellStatus.Built;
            _cells[4].RoomType = RoomType.CommandCenter;
            _cells[4].RoomLevel = 1;

            _cells[5].Status = GridCellStatus.Empty;
            // 6, 7, 8 remain Locked

            Debug.Log($"[GridManager] Initialize() \u2013 {GRID_SIZE}-cell grid ready.");
        }

        public void LoadFromSave(List<GridCellSaveData> savedCells)
        {
            if (savedCells == null || savedCells.Count != GRID_SIZE) return;
            for (int i = 0; i < GRID_SIZE; i++)
            {
                _cells[i].LoadData(savedCells[i]);
            }
        }

        public List<GridCellSaveData> GetSaveData()
        {
            var list = new List<GridCellSaveData>();
            for (int i = 0; i < GRID_SIZE; i++)
            {
                list.Add(_cells[i].ToSaveData());
            }
            return list;
        }

        public GridCell GetCell(int index)
        {
            if (index < 0 || index >= GRID_SIZE) return null;
            return _cells[index];
        }

        public bool CanUnlockCell(int index)
        {
            var cell = GetCell(index);
            if (cell == null || cell.Status != GridCellStatus.Locked) return false;
            
            // Check affordability
            double cost = GetNextUnlockCost();
            return GameManager.Instance.ResourceMgr.CanAfford(cost);
        }

        public void UnlockCell(int index)
        {
            if (!CanUnlockCell(index)) return;

            double cost = GetNextUnlockCost();
            GameManager.Instance.ResourceMgr.SpendCans(cost);

            _cells[index].Status = GridCellStatus.Empty;
            
            if (GameManager.Instance.UIMgr != null)
                GameManager.Instance.UIMgr.RefreshGridUI();
            if (GameManager.Instance.SaveMgr != null)
                GameManager.Instance.SaveMgr.Save();

            Debug.Log($"[GridManager] Unlocked cell {index} for {cost} cans.");
        }

        public bool CanBuildRoom(int index, RoomType roomType)
        {
            var cell = GetCell(index);
            if (cell == null || cell.Status != GridCellStatus.Empty) return false;

            double cost = GameManager.Instance.RoomMgr.GetBuildCost(roomType);
            return GameManager.Instance.ResourceMgr.CanAfford(cost);
        }

        public void BuildRoom(int index, RoomType roomType)
        {
            if (!CanBuildRoom(index, roomType)) return;

            double cost = GameManager.Instance.RoomMgr.GetBuildCost(roomType);
            GameManager.Instance.ResourceMgr.SpendCans(cost);

            _cells[index].Status = GridCellStatus.Built;
            _cells[index].RoomType = roomType;
            _cells[index].RoomLevel = 1;

            if (GameManager.Instance.RoomMgr != null)
                GameManager.Instance.RoomMgr.RecalculateAll();
            
            if (GameManager.Instance.UIMgr != null)
                GameManager.Instance.UIMgr.RefreshGridUI();
            
            if (GameManager.Instance.SaveMgr != null)
                GameManager.Instance.SaveMgr.Save();

            Debug.Log($"[GridManager] Built {roomType} at cell {index} for {cost} cans.");
        }

        public int GetNextUnlockCost()
        {
            int unlockCount = 0;
            for (int i = 0; i < GRID_SIZE; i++)
            {
                if (_cells[i].Status != GridCellStatus.Locked) unlockCount++;
            }
            
            // Base starting cells: 6 unlocked. 
            // Unlock cost 300 for 7th, 800 for 8th, 2000 for 9th.
            if (unlockCount <= 6) return 300;
            if (unlockCount == 7) return 800;
            return 2000;
        }
    }
}
