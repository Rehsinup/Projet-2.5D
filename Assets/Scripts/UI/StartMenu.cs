using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class StartMenu : MonoBehaviour
{
    [SerializeField] GameObject _start;
    [SerializeField] GameObject _mainMenu;
    [SerializeField] GameObject _option;

    void Start()
    {
        _start.SetActive(true);
        _mainMenu.SetActive(false);
        _option.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartGame()
    {
        Debug.Log("Start Game");
        //UnityEngine.SceneManagement.SceneManager.LoadScene("V0");
    }

    public void QuitGame()
    {
        Debug.Log("Game is exiting");
        Application.Quit();
    }

}
