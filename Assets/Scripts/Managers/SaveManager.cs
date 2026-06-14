using UnityEngine;

namespace UndergroundCatEmpire
{
    /// <summary>
    /// Handles save/load via PlayerPrefs and auto-save timing.
    /// Phase 0: Skeleton with key constants and timer logic.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        // ── Constants ──────────────────────────────────────────────
        public const string SAVE_KEY = "UndergroundCatEmpire_SaveData";
        public const float AUTO_SAVE_INTERVAL = 10f;

        // ── Backing Fields ─────────────────────────────────────────
        private float _autoSaveTimer;

        public void Save()
        {
            if (GameManager.Instance == null) return;

            SaveData data = new SaveData();
            data.cans = GameManager.Instance.ResourceMgr.Cans;
            data.minerCatCount = GameManager.Instance.CatMgr.MinerCatCount;
            data.lastSaveUnixTime = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            
            if (GameManager.Instance.GridMgr != null)
                data.gridCells = GameManager.Instance.GridMgr.GetSaveData();

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
            
            Debug.Log("[SaveManager] Save() \u2013 game saved.");
        }

        public bool HasSave()
        {
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        public object Load()
        {
            if (!HasSave()) return null;

            string json = PlayerPrefs.GetString(SAVE_KEY);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data != null && GameManager.Instance != null)
            {
                if (GameManager.Instance.ResourceMgr != null)
                    GameManager.Instance.ResourceMgr.Cans = data.cans;
                
                // For CatManager, we can't easily set property with private setter from outside 
                // Wait, CatManager.MinerCatCount has private set. We might need a LoadData method there.
                // Let's use a reflection or add a method. Or simply since we are writing it, add LoadData to CatManager.
                // For now, I will assume we will add LoadData to CatMgr.
                if (GameManager.Instance.CatMgr != null)
                    GameManager.Instance.CatMgr.LoadData(data.minerCatCount);
                
                if (GameManager.Instance.GridMgr != null)
                    GameManager.Instance.GridMgr.LoadFromSave(data.gridCells);
            }

            Debug.Log("[SaveManager] Load() \u2013 game loaded.");
            return data;
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
            Debug.Log("[SaveManager] DeleteSave() \u2013 save data cleared.");
        }

        public void ApplyOfflineReward()
        {
            if (!HasSave()) return;
            string json = PlayerPrefs.GetString(SAVE_KEY);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null) return;

            long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long diff = now - data.lastSaveUnixTime;
            if (diff <= 0) return;

            int capSeconds = 3600; // Base cap
            if (GameManager.Instance.RoomMgr != null)
            {
                double vaultBonus = GameManager.Instance.RoomMgr.GetTotalRoomEffect(RoomType.Warehouse);
                if (vaultBonus > 0) capSeconds = (int)(vaultBonus * 3600);
            }

            if (diff > capSeconds) diff = capSeconds;

            double offlineCans = GameManager.Instance.ResourceMgr.CansPerSecond * diff;
            if (offlineCans > 0)
            {
                GameManager.Instance.ResourceMgr.Cans += offlineCans;
                Debug.Log($"[SaveManager] ApplyOfflineReward() \u2013 Offline for {diff}s, gained {offlineCans} cans.");
                
                if (GameManager.Instance.UIMgr != null && GameManager.Instance.UIMgr.EventPopup != null)
                {
                    string timeText = diff >= 3600 ? $"{(diff / 3600f):F1} 小時" : $"{diff} 秒";
                    GameManager.Instance.UIMgr.EventPopup.ShowEvent(
                        "離線收益",
                        $"貓咪們在你離線的 {timeText} 裡，辛勤工作產出了 {NumberFormatter.FormatNumber(offlineCans)} 罐罐！",
                        "收下罐罐",
                        () => {},
                        "",
                        null
                    );
                }
            }
        }

        public void AutoSaveTick(float deltaTime)
        {
            _autoSaveTimer += deltaTime;

            if (_autoSaveTimer >= AUTO_SAVE_INTERVAL)
            {
                _autoSaveTimer = 0f;
                Save();
            }
        }
    }
}
