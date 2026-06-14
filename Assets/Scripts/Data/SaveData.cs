using System;
using System.Collections.Generic;

namespace UndergroundCatEmpire
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public double cans;
        public int minerCatCount;
        public List<GridCellSaveData> gridCells;
        public long lastSaveUnixTime;
        public int mineLevel;
        public int dormitoryLevel;
        public int commandCenterLevel;
        public int warehouseLevel;
        public int researchLabLevel;
        public bool hasWarehouse;
        public bool hasResearchLab;
    }

    [Serializable]
    public class GridCellSaveData
    {
        public int index;
        public bool isUnlocked;
        public RoomType roomType;
        public int roomLevel;
    }
}
