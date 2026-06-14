using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

namespace UndergroundCatEmpire
{
    public class UIDebugger : MonoBehaviour
    {
        private GraphicRaycaster _raycaster;
        private EventSystem _eventSystem;

        private void Start()
        {
            _raycaster = GetComponent<GraphicRaycaster>();
            _eventSystem = EventSystem.current;
            Debug.Log("[UIDebugger] Started on GameObject: " + gameObject.name);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (_raycaster == null) _raycaster = GetComponent<GraphicRaycaster>();
                if (_eventSystem == null) _eventSystem = EventSystem.current;

                if (_raycaster == null)
                {
                    Debug.LogWarning("[UIDebugger] GraphicRaycaster is null!");
                    return;
                }

                if (_eventSystem == null)
                {
                    Debug.LogWarning("[UIDebugger] EventSystem is null!");
                    return;
                }

                PointerEventData pointerData = new PointerEventData(_eventSystem);
                pointerData.position = Input.mousePosition;

                List<RaycastResult> results = new List<RaycastResult>();
                _raycaster.Raycast(pointerData, results);

                Debug.Log($"[UIDebugger] Click detected at {Input.mousePosition}. Raycast hit count: {results.Count}");
                for (int i = 0; i < results.Count; i++)
                {
                    Debug.Log($"  Hit [{i}]: {results[i].gameObject.name} (Layer: {LayerMask.LayerToName(results[i].gameObject.layer)}, Tag: {results[i].gameObject.tag})");
                }
            }
        }
    }
}
