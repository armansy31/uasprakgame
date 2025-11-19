using UnityEngine;

public class HijaiyahPickup : MonoBehaviour
{
    public string hurufName = "Alif";
    GameObject interactText;
    bool playerInRange = false;

    void Start()
    {
        // Cari UI berdasarkan nama
        interactText = GameObject.Find("PickupText");

        // Pastikan awalnya mati
        if (interactText != null)
            interactText.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            GameManager.Instance.AddLetter();

            if (interactText != null)
                interactText.SetActive(false);

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (interactText != null)
                interactText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (interactText != null)
                interactText.SetActive(false);
        }
    }
}
