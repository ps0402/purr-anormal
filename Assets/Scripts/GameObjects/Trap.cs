using System.Collections;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;
    private bool isDamaged;
    private int damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if ((collision.gameObject.tag == "Percy" || collision.gameObject.tag == "Bibi") && !isDamaged)
        {
            isDamaged = true;
            collision.gameObject.GetComponent<PlayerHealth>().ChangeHealth(-damage);


            StartCoroutine(RespawnPlayer(collision.gameObject));
        }
    }

    private IEnumerator RespawnPlayer(GameObject player)
    {
        Rigidbody2D playerRigidbody = player.GetComponent<Rigidbody2D>();
        Animator playerAnimator = player.GetComponent<Animator>();
        PlayerController controller = player.GetComponent<PlayerController>();

        playerRigidbody.linearVelocity = new Vector2(0, playerRigidbody.linearVelocity.y);

        while (!controller.IsGrounded())
        {
            yield return null;
        }

        playerAnimator.SetTrigger("isDamaged");

        playerRigidbody.linearVelocity = Vector2.zero;
        playerRigidbody.constraints = RigidbodyConstraints2D.FreezePosition;

        

        yield return new WaitForSeconds(.5f);

        player.transform.position = playerSpawnPoint.position;
        playerRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

        isDamaged = false;
    }
}