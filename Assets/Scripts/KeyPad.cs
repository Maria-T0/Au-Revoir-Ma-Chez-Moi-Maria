using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI; 


public class KeyPad : MonoBehaviour
{
    [SerializeField] private AudioSource keypadAudioSource;
    [SerializeField] private string correctCode = "1111"; 

    private void Awake()
    {
        if (keypadAudioSource == null)
        {
            keypadAudioSource = GetComponent<AudioSource>();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
