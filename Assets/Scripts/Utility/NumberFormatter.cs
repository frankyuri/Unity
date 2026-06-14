using UnityEngine;

namespace UndergroundCatEmpire
{
    public static class NumberFormatter
    {
        public static string FormatNumber(double value)
        {
            if (value < 1000)
                return Mathf.FloorToInt((float)value).ToString();
            else if (value < 1000000)
                return (value / 1000.0).ToString("F2") + "K";
            else if (value < 1000000000)
                return (value / 1000000.0).ToString("F2") + "M";
            else
                return (value / 1000000000.0).ToString("F2") + "B";
        }
    }
}
