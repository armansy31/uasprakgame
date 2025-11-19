using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectDifficulty : MonoBehaviour
{
    public void Easy()   { PlayerPrefs.SetInt("difficulty", 1); SceneManager.LoadScene("GamePlay"); }
    public void Normal() { PlayerPrefs.SetInt("difficulty", 2); SceneManager.LoadScene("GamePlay"); }
    public void Hard()   { PlayerPrefs.SetInt("difficulty", 3); SceneManager.LoadScene("GamePlay"); }
}
