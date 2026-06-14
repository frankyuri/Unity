using UnityEngine;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Singleton GameManager that owns and orchestrates all other managers.
    /// Phase 0: Skeleton with Debug.Log calls and null-safe manager delegation.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ── Singleton ──────────────────────────────────────────────
        public static GameManager Instance { get; private set; }

        // ── Manager References ─────────────────────────────────────
        [Header("Manager References")]
        [SerializeField] private ResourceManager resourceManager;
        [SerializeField] private CatManager catManager;
        [SerializeField] private RoomManager roomManager;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private UIManager uiManager;

        // ── Public Accessors ───────────────────────────────────────
        public ResourceManager ResourceMgr => resourceManager;
        public CatManager CatMgr => catManager;
        public RoomManager RoomMgr => roomManager;
        public GridManager GridMgr => gridManager;
        public EventManager EventMgr => eventManager;
        public SaveManager SaveMgr => saveManager;
        public UIManager UIMgr => uiManager;

        // ── Unity Lifecycle ────────────────────────────────────────

        private void Awake()
        {
            // Singleton setup
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[GameManager] Duplicate instance detected – destroying this GameObject.");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[GameManager] Singleton initialized.");
        }

        private void Start()
        {
            Debug.Log("[GameManager] Start \u2013 Initializing managers in order...");

            // 1. Initialize rooms (needs to load SOs before anything else)
            if (roomManager != null)
            {
                roomManager.Initialize();
            }

            // 2. Initialize default structures
            if (gridManager != null) gridManager.Initialize();
            if (catManager != null) catManager.Initialize();

            // 3. Try to load saved data
            bool loaded = false;
            if (saveManager != null)
            {
                loaded = saveManager.HasSave();
                if (loaded)
                {
                    saveManager.Load();
                }
            }

            // 4. Recalculate all values (MUST happen before offline reward calculation!)
            if (roomManager != null)
            {
                roomManager.RecalculateAll();
            }

            // 5. Apply offline reward (after recalculation so CPS is correct)
            if (loaded && saveManager != null)
            {
                saveManager.ApplyOfflineReward();
            }

            // 6. Refresh UI
            if (uiManager != null)
            {
                uiManager.RefreshAll();
            }

            Debug.Log("[GameManager] All managers initialized.");
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // Tick resources (production per frame)
            if (resourceManager != null)
            {
                resourceManager.Tick(dt);
            }

            // Tick events
            if (eventManager != null)
            {
                eventManager.Tick(dt);
            }

            // Auto-save timer
            if (saveManager != null)
            {
                saveManager.AutoSaveTick(dt);
            }

            // Refresh runtime UI texts
            if (uiManager != null)
            {
                uiManager.RefreshRuntimeTexts();
            }
        }
    }
}
