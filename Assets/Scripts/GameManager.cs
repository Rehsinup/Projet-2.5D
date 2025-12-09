using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject _loadingScrene;
    [SerializeField] GameObject _main;
    [SerializeField] List<GameObject> _desactivateObject;

    void Start()
    {
        _loadingScrene.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStartGame()
    {
        _loadingScrene.SetActive(true);

        StartCoroutine(LoadSceneAsync("PLAYTEST JOUR"));

    }

    IEnumerator LoadSceneAsync(string name)
    {

        AsyncOperation operation = SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);

        foreach (GameObject go in _desactivateObject)
        {
            go.SetActive(false);
        }

        while (!operation.isDone)
        {
            // Tu peux afficher une barre de chargement ici
            yield return null;
        }

        _loadingScrene.SetActive(false);
        yield return null;
    }

}
