using UnityEngine;
using TMPro;
using System.Collections;

namespace UndergroundCatEmpire
{
    public class FloatingTextUI : MonoBehaviour
    {
        private TMP_Text _text;
        private RectTransform _rect;
        
        private float _duration = 1f;
        private float _moveSpeed = 50f;
        
        public void Setup(string content, Vector2 startPos, Color color)
        {
            _text = GetComponent<TMP_Text>();
            _rect = GetComponent<RectTransform>();
            
            _text.text = content;
            _text.color = color;
            _rect.position = startPos;
            
            StartCoroutine(AnimateAndDestroy());
        }
        
        private IEnumerator AnimateAndDestroy()
        {
            float timer = 0;
            Color startColor = _text.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0);
            
            while(timer < _duration)
            {
                timer += Time.deltaTime;
                float progress = timer / _duration;
                
                _rect.position += Vector3.up * _moveSpeed * Time.deltaTime;
                _text.color = Color.Lerp(startColor, endColor, progress);
                
                yield return null;
            }
            
            Destroy(gameObject);
        }
    }
}
