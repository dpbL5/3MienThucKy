using UnityEngine;
using UnityEngine.UI;

public class PlayTutorialController : MonoBehaviour
{
    [SerializeField] private GameObject tutorialModal;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private PlayGameController gameController;
    [SerializeField] private bool showOnStart = true;

    private ModalAnimator modalAnimator;
    private bool open;

    private void Start()
    {
        if (tutorialModal != null)
        {
            modalAnimator = tutorialModal.GetComponent<ModalAnimator>();
        }
        if (tutorialButton != null)
        {
            tutorialButton.onClick.AddListener(Open);
        }
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }
        if (showOnStart)
        {
            Open();
        }
    }

    public void Open()
    {
        if (open || tutorialModal == null)
        {
            return;
        }
        open = true;
        if (gameController != null)
        {
            gameController.SetPaused(true);
        }
        if (modalAnimator != null)
        {
            modalAnimator.Show();
        }
        else
        {
            tutorialModal.SetActive(true);
        }
    }

    public void Close()
    {
        if (!open)
        {
            return;
        }
        open = false;
        if (modalAnimator != null)
        {
            modalAnimator.Hide();
        }
        else
        {
            tutorialModal.SetActive(false);
        }
        if (gameController != null)
        {
            gameController.SetPaused(false);
        }
    }
}
