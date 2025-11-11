using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Serializable]
    public class LevelData
    {
        public string levelName;
        //public Scene scene;
        public int levelIndex;
    }

    [SerializeField] private List<LevelData> levels;




    void Start()
    {

    }

    void Update()
    {

    }
}
