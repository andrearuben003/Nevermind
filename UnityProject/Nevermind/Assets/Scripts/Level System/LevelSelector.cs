using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[SelectionBase]
public class LevelSelector : MonoBehaviour
{
    [SerializeField]
    private int leveIDToLoad = -1;

    public void Awake()
    {
        if (leveIDToLoad == -1)
        {
            throw new Exception("Level not set!");
        }
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene(leveIDToLoad);
    }
}
