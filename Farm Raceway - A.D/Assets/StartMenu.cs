using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class StartMenu : MonoBehaviour
{
    public GameObject[] defaultPanels;
    public GameObject[] menuPanels;
    public GameObject backButton;
    public void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void ChangePanel(GameObject panel)
    {
        panel.SetActive(true);
        backButton.SetActive(true);
        for (int i = 0; i < menuPanels.Length; i++) 
        {
            if (menuPanels[i] != panel) { 
                menuPanels[i].SetActive(false);
            }
        }
    }

    public void BackButton()
    {
        for (int i = 0; i < menuPanels.Length; i++)
        {
            menuPanels[i].SetActive(false);
        }
        for (int i = 0; i < defaultPanels.Length; i++)
        {
            defaultPanels[i].SetActive(true);
        }
        backButton.SetActive(false);
    }
}
