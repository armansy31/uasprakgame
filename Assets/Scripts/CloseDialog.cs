using UnityEngine;

public class CloseDialog : MonoBehaviour
{
    [SerializeField] private GameObject dialogPanel; 

    public void ClosePanel()
    {
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
            Debug.Log("Dialog ditutup!");
        }
        else
        {
            Debug.LogError("Dialog Panel belum di-assign di Inspector!");
        }
    }
}
