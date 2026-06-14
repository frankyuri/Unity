#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace UndergroundCatEmpire.Editor
{
    public class SetupDataTools
    {
        [MenuItem("Tools/Create Initial Data")]
        public static void CreateData()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Rooms"))
                AssetDatabase.CreateFolder("Assets/Resources", "Rooms");

            CreateRoomData("Mine", RoomType.Mine, "罐罐礦坑", "主要產出罐罐", 50, 50, new double[] { 1, 3, 7, 15, 30 });
            CreateRoomData("Dormitory", RoomType.Dormitory, "貓咪宿舍", "提高貓咪上限", 80, 80, new double[] { 5, 10, 20, 35, 50 });
            CreateRoomData("CommandCenter", RoomType.CommandCenter, "貓貓指揮所", "提供全局產量加成", 150, 150, new double[] { 0, 0.1, 0.25, 0.45, 0.70 });
            CreateRoomData("Warehouse", RoomType.Warehouse, "罐罐倉庫", "增加離線收益上限(小時)", 500, 500, new double[] { 1, 2, 4 });
            CreateRoomData("ResearchLab", RoomType.ResearchLab, "紙箱研究室", "提高點擊收益", 700, 700, new double[] { 1, 3, 7, 15 });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Initial RoomData created.");
        }

        private static void CreateRoomData(string fileName, RoomType type, string displayName, string desc, double buildCost, double upgradeCost, double[] values)
        {
            var path = $"Assets/Resources/Rooms/{fileName}.asset";
            if (AssetDatabase.LoadAssetAtPath<RoomData>(path) != null) return;

            var inst = ScriptableObject.CreateInstance<RoomData>();
            var so = new SerializedObject(inst);
            so.FindProperty("roomType").enumValueIndex = (int)type;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("description").stringValue = desc;
            so.FindProperty("buildCost").doubleValue = buildCost;
            so.FindProperty("baseUpgradeCost").doubleValue = upgradeCost;
            so.FindProperty("maxLevel").intValue = values.Length;

            var listProp = so.FindProperty("levelValues");
            listProp.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                listProp.GetArrayElementAtIndex(i).doubleValue = values[i];
            }
            so.ApplyModifiedProperties();

            AssetDatabase.CreateAsset(inst, path);
        }
    }
}
#endif
