using UnityEngine;

public class TestAudioStart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.instance.PlaySound("Test");
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
