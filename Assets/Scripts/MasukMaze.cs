using UnityEngine;
using UnityEngine.SceneManagement;

public class MasukMaze : MonoBehaviour
{
    public void enterMaze()
    {
        SceneManager.LoadScene("MazeScene");
    }
}
