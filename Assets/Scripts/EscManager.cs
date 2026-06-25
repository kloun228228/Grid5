using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscManager : MonoBehaviour
{
    public GameObject pausePanel;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pausePanel.SetActive(!pausePanel.activeSelf);
            
        
        
        }
    }
}
