using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int collectedLetters = 0;
    public int lettersNeeded = 4;

    public TextMeshProUGUI counterText;
    public GameObject returnToUstadzText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
        returnToUstadzText.SetActive(false);
    }

    public void AddLetter()
    {
        collectedLetters++;
        UpdateUI();

        if (collectedLetters >= lettersNeeded)
        {
            returnToUstadzText.SetActive(true); 
            Debug.Log("Sudah 4 huruf! Kembali ke Ustadz!");
        }
    }

    public void ResetLetters()
    {
        collectedLetters = 0;
        UpdateUI();
        returnToUstadzText.SetActive(false);
    }

    void UpdateUI()
    {
        counterText.text = "Huruf: " + collectedLetters + "/" + lettersNeeded;
    }
}
