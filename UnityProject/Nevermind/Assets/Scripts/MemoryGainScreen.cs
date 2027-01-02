using System.Collections;
using Nevermind.MemorySystem;
using Nevermind.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Nevermind
{
    public class MemoryGainScreen : MonoBehaviour
    {
        private const int LobbySceneIndex = 6;

        [SerializeField]
        private float fadeInTime = 0.25f;
        [SerializeField]
        private AnimationCurve titleDropCurve;
        [SerializeField]
        private float titleDropDelay = 0.5f;
        [SerializeField]
        private float imageFadeTime = 0.75f;
        [SerializeField]
        private float textFadeTime = 0.5f;
        [SerializeField]
        private float blinkTime = 0.4f;
        
        [Space]
        [SerializeField]
        private GameObject inputManager;
        
        [Space]
        [SerializeField]
        private MemoryGraphicsSettingsSO settings;
        [SerializeField]
        private Image panel;
        [SerializeField]
        private Transform[] titleTexts;
        [SerializeField]
        private Image headImage;
        [SerializeField]
        private Image memoryIcon;
        [SerializeField]
        private TextMeshProUGUI nameText;
        [SerializeField]
        private TextMeshProUGUI descriptionText;
        [SerializeField]
        private TextMeshProUGUI continueText;

        private bool goToLobbyOnClose;

        private void Awake()
        {
            hide();
        }

        private void hide()
        {
            panel.gameObject.SetActive(false);
            foreach (Transform titleText in titleTexts)
                titleText.localScale = Vector3.zero;
            headImage.gameObject.SetActive(false);
            memoryIcon.gameObject.SetActive(false);
            nameText.gameObject.SetActive(false);
            descriptionText.gameObject.SetActive(false);
            continueText.transform.localScale = Vector3.zero;
        }

        public void ShowMemoryGain(Memory gainedMem, bool closeToLobby)
        {
            goToLobbyOnClose = closeToLobby;
            nameText.text = gainedMem.ToString();
            descriptionText.text = settings.MemoryDescriptions[gainedMem];
            memoryIcon.sprite = settings.MemoryIcons[gainedMem];

            StartCoroutine(fadeIn(panel, fadeInTime, dropTitle()));
        }

        private IEnumerator fadeIn(MaskableGraphic image, float duration, params IEnumerator[] followup)
        {
            image.gameObject.SetActive(true);
            Color color = image.color;
            
            float timer = 0;
            while (timer < duration)
            {
                color.a = timer / duration;
                image.color = color;
                
                timer += Time.deltaTime;
                yield return null;
            }
            color.a = 1;
            image.color = color;

            foreach (IEnumerator e in followup)
                StartCoroutine(e);
        }

        private IEnumerator dropTitle()
        {
            const float startScale = 8f;
            
            foreach (Transform t in titleTexts)
            {
                yield return new WaitForSeconds(titleDropDelay);
                
                t.localScale = Vector3.one * startScale;

                float timer = 0;
                while (timer < titleDropCurve.keys[titleDropCurve.length - 1].time)
                {
                    t.localScale = Vector3.one * Mathf.Lerp(1, startScale, titleDropCurve.Evaluate(timer));
                    timer += Time.deltaTime;
                    yield return null;
                }
                t.localScale = Vector3.one;
            }
            
            StartCoroutine(fadeIn(headImage, imageFadeTime, 
                fadeIn(memoryIcon, imageFadeTime), 
                fadeIn(nameText, textFadeTime, 
                    fadeIn(descriptionText, textFadeTime, blinkContinue()))));
        }

        private IEnumerator blinkContinue()
        {
            InputSystem.onAnyButtonPress.CallOnce(_ => close());
            float blink = 1f;
            while (true)
            {
                continueText.transform.localScale = Vector3.one * blink;
                blink = 1f - blink;
                yield return new WaitForSeconds(blinkTime);
            }
        }

        private void close()
        {
            if (goToLobbyOnClose)
                SceneManager.LoadScene(LobbySceneIndex);
            else
            {
                hide();
                inputManager.SetActive(true);
            }
        }
    }
}