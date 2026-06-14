using System;

namespace UndergroundCatEmpire
{
    [Serializable]
    public class GridCell
    {
        public int Index { get; private set; }
        public GridCellStatus Status { get; set; }
        public RoomType RoomType { get; set; }
        public int RoomLevel { get; set; }

        public GridCell(int index)
        {
            Index = index;
            Status = GridCellStatus.Locked;
            RoomType = RoomType.None;
            RoomLevel = 0;
        }

        public void LoadData(GridCellSaveData data)
        {
            if (data == null) return;
            Status = data.isUnlocked ? (data.roomType == RoomType.None ? GridCellStatus.Empty : GridCellStatus.Built) : GridCellStatus.Locked;
            RoomType = data.roomType;
            RoomLevel = data.roomLevel;
        }

        public GridCellSaveData ToSaveData()
        {
            return new GridCellSaveData
            {
                index = Index,
                isUnlocked = Status != GridCellStatus.Locked,
                roomType = RoomType,
                roomLevel = RoomLevel
            };
        }
    }
}
