
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    private Renderer objRenderer;

    private void Awake()
    {
        objRenderer = GetComponent<Renderer>();

        bool isTutorial =
            SceneManager.GetActiveScene().name == "Tutorial";

        if (isTutorial)
            SetVisibility(true);
        else
            SetVisibility(false);
    }

    public void SetVisibility(bool portalVisibility)
    {
        objRenderer.enabled = portalVisibility;
    }
}
