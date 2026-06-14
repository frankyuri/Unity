using System;

namespace UndergroundCatEmpire
{
    public enum RoomType
    {
        None,
        Mine,           // 罐罐礦坑
        Dormitory,      // 貓咪宿舍
        CommandCenter,  // 貓貓指揮所
        Warehouse,      // 罐罐倉庫
        ResearchLab     // 紙箱研究室
    }

    public enum GridCellStatus
    {
        Locked,
        Empty,
        Built
    }

    public enum EventResultType
    {
        AddCans,
        RemoveCans,
        AddMinerCat,
        ProductionMultiplierTemporary,
        MineProductionMultiplierTemporary,
        RandomRewardOrPenalty
    }
}
