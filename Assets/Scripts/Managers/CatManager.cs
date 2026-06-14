using UnityEngine;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Manages miner cats – recruitment, capacity, and production calculations.
    /// Phase 0: Skeleton with constants and basic formulas.
    /// </summary>
    public class CatManager : MonoBehaviour
    {
        // ── Constants ──────────────────────────────────────────────
        public const double PRODUCTION_PER_CAT = 0.5;
        public const double BASE_RECRUIT_COST = 10.0;
        public const double RECRUIT_COST_MULTIPLIER = 1.15;

        // ── Backing Fields ─────────────────────────────────────────
        [Header("Debug – Runtime Values")]
        [SerializeField] private int _minerCatCount;
        [SerializeField] private int _catCapacity;

        // ── Properties ─────────────────────────────────────────────
        public int MinerCatCount
        {
            get => _minerCatCount;
            private set => _minerCatCount = value;
        }

        public int CatCapacity
        {
            get => _catCapacity;
            private set => _catCapacity = value;
        }

        // ── Public API ─────────────────────────────────────────────

        /// <summary>Initialize cat manager to default values.</summary>
        public void Initialize()
        {
            MinerCatCount = 0;
            CatCapacity = 5;
            Debug.Log($"[CatManager] Initialized – Miners={MinerCatCount}, Capacity={CatCapacity}");
        }

        public void LoadData(int savedCatCount)
        {
            MinerCatCount = savedCatCount;
            Debug.Log($"[CatManager] Loaded – Miners={MinerCatCount}");
        }

        /// <summary>
        /// Cost of the next miner cat, using exponential scaling.
        /// floor(BASE_RECRUIT_COST * RECRUIT_COST_MULTIPLIER ^ MinerCatCount)
        /// </summary>
        public double GetNextRecruitCost()
        {
            double cost = System.Math.Floor(BASE_RECRUIT_COST * System.Math.Pow(RECRUIT_COST_MULTIPLIER, MinerCatCount));
            return cost;
        }

        /// <summary>Can the player recruit another miner cat?</summary>
        public bool CanRecruitMinerCat()
        {
            if (MinerCatCount >= CatCapacity) return false;

            double cost = GetNextRecruitCost();
            return GameManager.Instance.ResourceMgr.CanAfford(cost);
        }

        public void RecruitMinerCat()
        {
            if (!CanRecruitMinerCat()) return;

            double cost = GetNextRecruitCost();
            GameManager.Instance.ResourceMgr.SpendCans(cost);
            AddMinerCat(1);
            
            Debug.Log($"[CatManager] Recruited miner cat #{MinerCatCount} for {cost} cans. ({MinerCatCount}/{CatCapacity})");
        }

        /// <summary>Add miner cats directly (e.g. from events).</summary>
        public void AddMinerCat(int amount)
        {
            MinerCatCount += amount;
            if (MinerCatCount > CatCapacity)
                MinerCatCount = CatCapacity;
            GameManager.Instance.ResourceMgr.RecalculateProduction();

            if (GameManager.Instance.UIMgr != null)
                GameManager.Instance.UIMgr.RefreshAll();
            
            if (GameManager.Instance.SaveMgr != null)
                GameManager.Instance.SaveMgr.Save();
        }

        /// <summary>Total production from all miner cats.</summary>
        public double GetMinerCatProduction()
        {
            return MinerCatCount * PRODUCTION_PER_CAT;
        }

        /// <summary>
        /// Recalculate cat capacity based on rooms / upgrades.
        /// </summary>
        public void RecalculateCatCapacity()
        {
            // Base capacity is 5. Added capacity from Dormitory.
            double bonus = GameManager.Instance.RoomMgr.GetTotalRoomEffect(RoomType.Dormitory);
            CatCapacity = 5 + (int)bonus;
        }
    }
}
