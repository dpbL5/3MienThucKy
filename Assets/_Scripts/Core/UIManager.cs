using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void OnSwitchSceneClicked(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    public void OnModalSwitchClicked(GameObject modal)
    {
        if (modal == null)
        {
            return;
        }
        var animator = modal.GetComponent<ModalAnimator>();
        if (animator != null)
        {
            if (animator.IsOpen)
            {
                animator.Hide();
            }
            else
            {
                animator.Show();
            }
            return;
        }
        modal.SetActive(!modal.activeSelf);
    }
}
