using UnityEngine;

public class SpiritLantern : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WispFollower wisp;
    [SerializeField] private Animator lanternAnimator;
    [SerializeField] private Transform activationPoint;

    [Header("Lighting")]
    [SerializeField] private GameObject lanternLight;

    [Header("Activation")]
    [SerializeField] private float activationRadius = 1.5f;
    [SerializeField] private bool isLit;

    public bool IsLit => isLit;

    private void Start()
    {
        isLit = false;

        if (wisp == null)
        {
            wisp = FindAnyObjectByType<WispFollower>();
        }

        if (lanternAnimator != null)
        {
            lanternAnimator.SetBool("isLit", false);
        }

        if (lanternLight != null)
        {
            lanternLight.SetActive(false);
        }
    }

    private void Update()
    {
        if (isLit || wisp == null ||
            !wisp.isActiveAndEnabled)
        {
            return;
        }

        CheckForWisp();
    }

    private void CheckForWisp()
    {
        Vector2 center = activationPoint != null
            ? activationPoint.position
            : transform.position;

        float distance = Vector2.Distance(
            center,
            wisp.transform.position
        );

        if (distance <= activationRadius)
        {
            LightLantern();
        }
    }

    public void LightLantern()
    {
        if (isLit)
            return;

        isLit = true;

        if (lanternAnimator != null)
        {
            lanternAnimator.SetBool("isLit", true);
        }

        if (lanternLight != null)
        {
            lanternLight.SetActive(true);
        }

        Debug.Log(gameObject.name + " has been lit!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = activationPoint != null
            ? activationPoint.position
            : transform.position;

        Gizmos.DrawWireSphere(
            center,
            activationRadius
        );
    }
}