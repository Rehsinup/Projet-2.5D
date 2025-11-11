using UnityEngine;

public class TestAudio : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("2D Collision detected, playing sound.");
        AudioManager.instance.PlaySound("Test");
    }
}
