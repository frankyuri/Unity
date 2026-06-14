#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace UndergroundCatEmpire.Editor
{
    public class SaveTools
    {
        [MenuItem("Tools/Clear Save Data")]
        public static void ClearSaveData()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("Save data cleared.");
        }
    }
}
#endif
