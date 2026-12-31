using System;
using System.Collections;
using Nevermind.LevelSystem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Nevermind.UI
{
    [SelectionBase]
    public class RoomTitlePopup : MonoBehaviour
    {
        [SerializeField]
        private AnimationCurve animationCurve;
        [SerializeField, Min(10)]
        private float rightOffset = 40;
        [SerializeField]
        private string levelChar;
        [SerializeField]
        private bool ignoreRoomNum;
        [Space]
        [SerializeField]
        private TextMeshProUGUI titleText;
        [SerializeField]
        private Image backgroundImage;
        
        private RectTransform rectTransform;
        private float finalBgAlpha;
        private float finalTextAlpha;
        
        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            
            if (string.IsNullOrEmpty(levelChar))
                levelChar = SceneManager.GetActiveScene().buildIndex.ToString();
            finalBgAlpha = backgroundImage.color.a;
            finalTextAlpha = titleText.color.a;
        }

        private void OnEnable()
        {
            Room.RoomActivated += onRoomActivated;
        }

        private void OnDisable()
        {
            Room.RoomActivated -= onRoomActivated;
        }
        
        private void onRoomActivated(int roomNum, string title, bool isSecret)
        {
            StopAllCoroutines();
            
            titleText.text = (ignoreRoomNum ? levelChar : $"{levelChar}-{(isSecret ? "S" : roomNum)}") + "  " + title;
            titleText.ForceMeshUpdate();
            
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, titleText.preferredWidth + titleText.rectTransform.offsetMin.x + rightOffset);
            rectTransform.anchoredPosition = new Vector2(rectTransform.rect.width, rectTransform.anchoredPosition.y);

            StartCoroutine(animate());
        }
        
        private IEnumerator animate()
        {
            float time = 0;
            float endTime = animationCurve[animationCurve.length - 1].time;
            
            Color bgColor = backgroundImage.color;
            Color textColor = titleText.color;
            float startX = rectTransform.anchoredPosition.x;
            float startY = rectTransform.anchoredPosition.y;
            
            while (time <= endTime)
            {
                bgColor.a = finalBgAlpha * animationCurve.Evaluate(time);
                textColor.a = finalTextAlpha * animationCurve.Evaluate(time);
                float x = startX * (1 - animationCurve.Evaluate(time));
                
                backgroundImage.color = bgColor;
                titleText.color = textColor;
                rectTransform.anchoredPosition = new Vector2(x, startY);
                
                yield return null;
                time += Time.deltaTime;
            }
        }
    }
}