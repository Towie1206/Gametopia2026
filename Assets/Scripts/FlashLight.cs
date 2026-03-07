using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLight : MonoBehaviour
{
    public GameObject ON;
    public GameObject OFF;

    [Header("Sound Settings")]
    public AudioSource audioSource; // Kéo thả AudioSource vào đây
    public AudioClip clickSound;    // Kéo thả file âm thanh vào đây

    private bool isOn;

    void Start()
    {
        ON.SetActive(false);
        OFF.SetActive(true);
        isOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)){
            if (isOn){
            ON.SetActive(false);
            OFF.SetActive(true);
                }
            if (!isOn){
            ON.SetActive(true);
            OFF.SetActive(false);
                }
        isOn = !isOn;
            if (audioSource != null && clickSound != null)
            {
                audioSource.PlayOneShot(clickSound);
            }
        }

        
    }
}
