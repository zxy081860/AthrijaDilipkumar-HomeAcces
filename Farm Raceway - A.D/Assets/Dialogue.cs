using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public NewLevel gameManager;
    public string[] lvl1Text;
    public string[] lvl2Text;
    public string[] lvl3Text;
    public int textCounter;
    public GameObject dialoguePanel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void UpdateDialogue(string message)
    {
        dialogueText.text = message;
    }

    // Update is called once per frame
    void Update()
    {
        // Level 3 dialogue
        if (gameManager.houseLevel.activeInHierarchy == false && gameManager.farmLevel.activeInHierarchy == false)
        {
            dialoguePanel.SetActive(true);
            UpdateDialogue(lvl3Text[textCounter]);
            if (Input.GetKeyDown(KeyCode.F))
            {
                textCounter++;
                if (textCounter >= lvl3Text.Length)
                {
                    dialoguePanel.SetActive(false);
                    textCounter = 0;
                }
            }
        }
        // Level 2 dialogue
        if (gameManager.houseLevel.activeInHierarchy == false)
        {
            dialoguePanel.SetActive(true);
            UpdateDialogue(lvl2Text[textCounter]);
            if (Input.GetKeyDown(KeyCode.F))
            {
                textCounter++;
                if (textCounter >= lvl2Text.Length)
                {
                    dialoguePanel.SetActive(false);
                    textCounter = 0;
                }
            }
        }
        // Level 1 dialogue
        else
        {
            UpdateDialogue(lvl1Text[textCounter]);
            if (Input.GetKeyDown(KeyCode.F))
            {
                textCounter++;

                if (textCounter >= lvl1Text.Length)
                {
                    dialoguePanel.SetActive(false);
                    textCounter = 0;
                }
            }
        }
    }
}
