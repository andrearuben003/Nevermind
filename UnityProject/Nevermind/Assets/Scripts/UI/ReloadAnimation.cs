using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ReloadAnimation : MonoBehaviour
{
    [SerializeField]
    private float reloadTime = 2f;
    [SerializeField]
    private Image ringImage;
    [SerializeField]
    private RectTransform iconTransform;

    private bool isPlaying;
    private float timer;
    
    private void Start()
    {
        ringImage.fillAmount = 0;
    }

    private void Update()
    {
        if (!isPlaying) return;
        
        timer += Time.deltaTime;
        
        float percent = timer / reloadTime;
        ringImage.fillAmount = percent;
        
        const float b = 2;
        const float e = 10;
        const float off = 0.5f;
        iconTransform.rotation = Quaternion.Euler(0, 0, Mathf.Pow(b, e * (off + percent)));
    }

    public void PressReload(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isPlaying = true;
            timer = 0;
        }
        else if (context.canceled)
        {
            isPlaying = false;
            ringImage.fillAmount = 0;
        }
    }
}
