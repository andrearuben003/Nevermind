using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Nevermind.UI
{
    [SelectionBase]
    public class StoryCarousel : MonoBehaviour
    {
        private enum TransitionType
        {
            Cut,
            CrossFade,
            Swipe
        }
        [SerializeField]
        private TransitionType transitionType;
        [SerializeField]
        private float transitionDuration;
        [SerializeField]
        private float swipeSpacing;
        [SerializeField]
        private bool transitionFirst;
        [Space]
        [SerializeField]
        private RectTransform imageRoot;
        [SerializeField]
        private Transform pipRoot;
        [SerializeField]
        private GameObject pipPrefab;

        private Image[] images;
        private int currentImageInd = -1;
        private float leftSwipeX;
        private float rightSwipeX;
        
        private void Awake()
        {
            leftSwipeX = -imageRoot.rect.width - swipeSpacing;
            rightSwipeX = imageRoot.rect.width + swipeSpacing;
            
            images = new Image[imageRoot.childCount];
            for (int i = 0; i < imageRoot.childCount; i++)
            {
                imageRoot.GetChild(i).gameObject.SetActive(false);
                images[i] = imageRoot.GetChild(i).GetComponent<Image>();
                
                GameObject pip = Instantiate(pipPrefab, pipRoot);
                Button pipBtn = pip.GetComponent<Button>();
                EventTrigger pipTrigger = pip.GetComponentInChildren<EventTrigger>();
                
                if (i == 0)
                    pipBtn.Select();
                
                int ind = i;
                EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.Select };
                entry.callback.AddListener((_) => ShowImage(ind));
                pipTrigger.triggers.Add(entry);
            }
            
            if (transitionFirst)
                ShowImage(0);
            else
            {
                imageRoot.GetChild(0).gameObject.SetActive(true);
                currentImageInd = 0;
            }
        }

        public void ShowImage(int ind)
        {
            if (currentImageInd != -1)
            {
                switch (transitionType)
                {
                    case TransitionType.Cut:
                        images[currentImageInd].gameObject.SetActive(false);
                        break;
                    case TransitionType.CrossFade:
                        StartCoroutine(fade(images[currentImageInd], 1, 0));
                        break;
                    case TransitionType.Swipe:
                        float to = ind > currentImageInd ? leftSwipeX : rightSwipeX;
                        StartCoroutine(swipe(images[currentImageInd], 0, to, false));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            switch (transitionType)
            {
                case TransitionType.Cut:
                    images[ind].gameObject.SetActive(true);
                    break;
                case TransitionType.CrossFade:
                    StartCoroutine(fade(images[ind], 0, 1));
                    break;
                case TransitionType.Swipe:
                    float from  = ind < currentImageInd ? leftSwipeX : rightSwipeX;
                    StartCoroutine(swipe(images[ind], from, 0, true));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            currentImageInd = ind;
        }

        private IEnumerator fade(Image target, float fromA, float toA)
        {
            target.gameObject.SetActive(true);
            
            float time = 0;
            Color color = target.color;
            color.a = fromA;

            while (time <= transitionDuration)
            {
                color.a = Mathf.Lerp(fromA, toA, time / transitionDuration);
                target.color = color;
                
                yield return null;
                time += Time.deltaTime;
            }
            
            color.a = toA;
            target.color = color;
            
            target.gameObject.SetActive(toA > 0);
        }
        
        private IEnumerator swipe(Image target, float fromX, float toX, bool endActive)
        {
            target.gameObject.SetActive(true);

            float time = 0;
            Vector2 pos = new Vector2(fromX, target.rectTransform.anchoredPosition.y);
            target.rectTransform.anchoredPosition = pos;
            
            while (time <= transitionDuration)
            {
                pos.x = Mathf.Lerp(fromX, toX, time / transitionDuration);
                target.rectTransform.anchoredPosition = pos;
                
                yield return null;
                time += Time.deltaTime;
            }

            pos.x = toX;
            target.rectTransform.anchoredPosition = pos;
            
            target.gameObject.SetActive(endActive);
        }
    }
}