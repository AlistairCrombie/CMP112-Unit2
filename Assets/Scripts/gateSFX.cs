using UnityEngine;

public class gateSFX : MonoBehaviour
{
    private AudioSource source;
    public AudioClip slam;

    //Called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    //Called upon colliding with the floor
    private void OnTriggerEnter2D()
    {
        //Play slam sfx
        source.PlayOneShot(slam, 0.5f);
    }
}
