using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nevermind.UI
{
    public class LevelLoader : MonoBehaviour
    {
        private string[] levelNames;
        
        public void LoadLevel(int level)
        {
            //Debug.Log("Loading: " + levelNames[level]);
            SceneManager.LoadScene(level);
        }
        
        //TODO: don't work in the build
        #if UNITY_EDITOR
        [SerializeField]
        private SceneAsset[] levels;
        
        private void OnValidate()
        {
            levelNames = new string[levels.Length];
            for (int i = 0; i < levels.Length; i++)
                levelNames[i] = levels[i] ? levels[i].name : "";
        }
        #endif
    }
}