using System;
using System.Collections.Generic;
using UnityEngine;

namespace UndergroundCatEmpire
{
    [CreateAssetMenu(fileName = "NewEventData", menuName = "UndergroundCatEmpire/EventData")]
    public class EventData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField] private string eventId;
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 6)] private string description;

        [Header("Trigger Settings")]
        [SerializeField] private int weight = 1;
        [SerializeField] private double minCansRequired;

        [Header("Options")]
        [SerializeField] private List<EventOptionData> options = new List<EventOptionData>();

        // --- Public Properties ---
        public string EventId => eventId;
        public string Title => title;
        public string Description => description;
        public int Weight => weight;
        public double MinCansRequired => minCansRequired;
        public List<EventOptionData> Options => options;
    }

    [Serializable]
    public class EventOptionData
    {
        [SerializeField] private string optionText;
        [SerializeField] private EventResultType resultType;
        [SerializeField] private double value;
        [SerializeField] private float duration;
        [SerializeField, Range(0f, 1f)] private float successRate = 1f;

        // --- Public Properties ---
        public string OptionText => optionText;
        public EventResultType ResultType => resultType;
        public double Value => value;
        public float Duration => duration;
        public float SuccessRate => successRate;
    }
}
