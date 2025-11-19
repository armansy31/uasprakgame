using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UstadzInteraction : MonoBehaviour
{
    public GameObject interactUI;
    public GameObject dialogUI;

    bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            dialogUI.SetActive(true);
            interactUI.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactUI.SetActive(false);
            dialogUI.SetActive(false);
        }
    }
}
