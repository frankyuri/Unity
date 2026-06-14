using UnityEngine;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Manages the primary currency (Cans) and production rates.
    /// Phase 0: Functional skeleton with basic arithmetic.
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        // ── Backing Fields ─────────────────────────────────────────
        [Header("Debug – Runtime Values (read-only in Inspector)")]
        [SerializeField] private double _cans;
        [SerializeField] private double _cansPerSecond;
        [SerializeField] private double _clickPower;
        [SerializeField] private double _globalProductionMultiplier;

        // ── Properties ─────────────────────────────────────────────
        public double Cans
        {
            get => _cans;
            set => _cans = value;
        }

        public double CansPerSecond
        {
            get => _cansPerSecond;
            private set => _cansPerSecond = value;
        }

        public double ClickPower
        {
            get => _clickPower;
            private set => _clickPower = value;
        }

        public double GlobalProductionMultiplier
        {
            get => _globalProductionMultiplier;
            private set => _globalProductionMultiplier = value;
        }

        // ── Initialization ─────────────────────────────────────────

        private void Awake()
        {
            // Set initial values
            Cans = 0;
            CansPerSecond = 0;
            ClickPower = 1;
            GlobalProductionMultiplier = 1.0;

            Debug.Log("[ResourceManager] Awake – initial values set " +
                      $"(Cans={Cans}, CPS={CansPerSecond}, Click={ClickPower}, Mult={GlobalProductionMultiplier}).");
        }

        // ── Public API ─────────────────────────────────────────────

        /// <summary>Add cans (e.g. from production, events, rewards).</summary>
        public void AddCans(double amount)
        {
            Cans += amount;
            Debug.Log($"[ResourceManager] AddCans({amount}) – total now {Cans:F2}");
            if (GameManager.Instance != null && GameManager.Instance.UIMgr != null)
            {
                GameManager.Instance.UIMgr.RefreshRuntimeTexts();
            }
        }

        /// <summary>Attempt to spend cans. Returns true if successful.</summary>
        public bool SpendCans(double amount)
        {
            if (!CanAfford(amount))
            {
                Debug.Log($"[ResourceManager] SpendCans({amount}) FAILED – only have {Cans:F2}");
                return false;
            }

            Cans -= amount;
            Debug.Log($"[ResourceManager] SpendCans({amount}) OK – remaining {Cans:F2}");
            if (GameManager.Instance != null && GameManager.Instance.UIMgr != null)
            {
                GameManager.Instance.UIMgr.RefreshRuntimeTexts();
            }
            return true;
        }

        /// <summary>Check if the player can afford a cost.</summary>
        public bool CanAfford(double amount)
        {
            return Cans >= amount;
        }

        /// <summary>Called when the player taps/clicks the main clicker button.</summary>
        public void OnClickGainCans()
        {
            Cans += ClickPower;
            Debug.Log($"[ResourceManager] Click! +{ClickPower} cans (total {Cans:F2})");
            if (GameManager.Instance != null && GameManager.Instance.UIMgr != null)
            {
                GameManager.Instance.UIMgr.RefreshRuntimeTexts();
            }
        }

        /// <summary>Per-frame production tick.</summary>
        public void Tick(float deltaTime)
        {
            if (CansPerSecond > 0)
            {
                Cans += CansPerSecond * deltaTime;
            }
        }

        /// <summary>
        /// Recalculate CansPerSecond from all sources (cats, rooms, bonuses).
        /// </summary>
        public void RecalculateProduction()
        {
            if (GameManager.Instance == null || GameManager.Instance.RoomMgr == null || GameManager.Instance.CatMgr == null) return;

            double baseProduction = GameManager.Instance.RoomMgr.GetTotalRoomEffect(RoomType.Mine);
            
            // Apply pipe burst debuff (-50% mine production)
            if (GameManager.Instance.EventMgr != null && GameManager.Instance.EventMgr.IsPipeBurstActive())
            {
                baseProduction *= 0.5;
            }

            double catProduction = GameManager.Instance.CatMgr.GetMinerCatProduction();
            
            double totalBase = baseProduction + catProduction;

            double globalMult = 1.0 + GameManager.Instance.RoomMgr.GetTotalRoomEffect(RoomType.CommandCenter);
            
            // Apply cat strike debuff (-30% global multiplier)
            if (GameManager.Instance.EventMgr != null && GameManager.Instance.EventMgr.IsCatStrikeActive())
            {
                globalMult *= 0.7;
            }
            
            CansPerSecond = totalBase * globalMult;

            // Recalculate click power
            double clickBonus = GameManager.Instance.RoomMgr.GetTotalRoomEffect(RoomType.ResearchLab);
            ClickPower = 1 + clickBonus;

            Debug.Log($"[ResourceManager] RecalculateProduction() \u2013 CPS is {CansPerSecond:F2} (Base: {totalBase:F2}, Mult: {globalMult:F2})");
        }
    }
}
