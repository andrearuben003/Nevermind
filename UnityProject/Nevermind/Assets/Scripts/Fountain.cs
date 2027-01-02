using System.Collections;
using Nevermind.MemorySystem;
using Nevermind.Player.Controller;
using Nevermind.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.VFX;

namespace Nevermind
{
    public class Fountain : MonoBehaviour
    {
        [SerializeField]
        private Memory memory;
        [SerializeField]
        private MemoryGraphicsSettingsSO settings;
        [SerializeField]
        private bool loadLobbyAfterwards = true;
        
        [Header("Cage Bobbing animation")]
        [SerializeField]
        private float bobAmplitude = 0.5f;
        [SerializeField]
        private float bobFrequency = 1f;
        [SerializeField]
        private float bubbleDelay = 0.02f;
        
        [Header("Cage Breaking animation")]
        [SerializeField]
        private AnimationCurve cameraShakeCurve;
        [SerializeField]
        private float shakeDuration = 0.25f;
        [SerializeField]
        private float shakeAmplitude = 5f;
        [SerializeField]
        private float waitBetweenShakes = 1f;
        [SerializeField]
        private int shakeCount = 3;
        
        [Header("Bubble Collection animation")]
        [SerializeField]
        private AnimationCurve pathFollowCurve;
        [SerializeField]
        private float collectionDuration = 3f;
        
        [Space]
        [SerializeField]
        private GameObject inputManager;
        [SerializeField]
        private MemoryGainScreen memoryGainScreen;
        
        private GameObject bubbleCage;
        private GameObject bubble;
        private GameObject player;
        private PlatformerController playerController;
        private Rigidbody2D playerRb;
        private GameObject cutsceneCam;
        private SplineContainer bubblePath;
        
        private IEnumerator bobbingAnimation;
        private float cageStartY;
        private void Awake()
        {
            bubbleCage = transform.Find("Bubble Cage").gameObject;
            bubble = bubbleCage.transform.GetChild(0).gameObject;
            player = GameObject.Find("Player");
            playerController = player.GetComponent<PlatformerController>();
            playerRb = player.GetComponent<Rigidbody2D>();
            cutsceneCam = transform.Find("Cutscene Camera").gameObject;
            bubblePath = GetComponentInChildren<SplineContainer>();
            
            bubble.transform.GetChild(0).Find("Icon").GetComponent<SpriteRenderer>().sprite = settings.MemoryIcons[memory];
        }

        private void Start()
        {
            cageStartY = bubbleCage.transform.localPosition.y;
            bobbingAnimation = animateBobbingCage();
            StartCoroutine(bobbingAnimation);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            GetComponent<Collider2D>().enabled = false;
            StartCoroutine(animateMemoryGain());
        }
        
        private IEnumerator animateBobbingCage()
        {
            while (true)
            {
                float cageY = cageStartY + bobAmplitude * Mathf.Sin(Time.time * bobFrequency);
                bubbleCage.transform.localPosition = Vector3.up * cageY;

                const float bubbleDelayAmp = 0.05f;
                float bubbleY = bubbleDelayAmp * Mathf.Sin((Time.time - bubbleDelay)  * bobFrequency);
                bubble.transform.localPosition = Vector3.up * bubbleY;
                yield return null;
            }
        }

        private IEnumerator animateMemoryGain()
        {
            cutsceneCam.SetActive(true);
            inputManager.SetActive(false);
            
            // Wait for the player and cage to be in position
            const float playerSnapRange = 0.05f;
            const float cageSnapRange = 0.01f;
            bool playerOk = false;
            bool cageOk = false;
            while (!playerOk || !cageOk)
            {
                if (Mathf.Abs(player.transform.position.x - transform.position.x) <= playerSnapRange)
                {
                    playerController.SetMovement(0);
                    playerRb.linearVelocity = Vector2.zero;
                    player.transform.position = transform.position;
                    playerOk = true;
                }
                else
                    playerController.SetMovement(Mathf.Sign(transform.position.x - player.transform.position.x));

                if (Mathf.Abs(bubbleCage.transform.localPosition.y - cageStartY) <= cageSnapRange)
                {
                    StopCoroutine(bobbingAnimation);
                    bubbleCage.transform.localPosition = Vector3.up * cageStartY;
                    cageOk = true;
                }
                
                yield return null;
            }
            
            // Break the cage
            CinemachineBasicMultiChannelPerlin shake = cutsceneCam.GetComponent<CinemachineBasicMultiChannelPerlin>();
            float timer = 0;
            for (int i = 0; i < shakeCount; i++)
            {
                while (timer < shakeDuration)
                {
                    shake.AmplitudeGain = shakeAmplitude * cameraShakeCurve.Evaluate(timer / shakeDuration);
                    timer += Time.deltaTime;
                    yield return null;
                }
                
                timer = 0;
                shake.AmplitudeGain = 0;
                
                if (i != shakeCount - 1)
                    yield return new WaitForSeconds(waitBetweenShakes);
            }
            
            bubbleCage.GetComponent<SpriteRenderer>().enabled = false;
            bubbleCage.GetComponent<VisualEffect>().Play();
            
            // Move bubble into player
            timer = 0;
            while (timer < collectionDuration)
            {
                float t = timer / collectionDuration;
                Vector3 pos = bubblePath.EvaluatePosition(pathFollowCurve.Evaluate(t));
                bubble.transform.position = pos;
                
                timer += Time.deltaTime;
                yield return null;
            }
            bubble.SetActive(false);
            
            MemoryManager.Instance.Remember(memory);
            
            memoryGainScreen.ShowMemoryGain(memory, loadLobbyAfterwards);
            cutsceneCam.SetActive(false);
        }
    }
}