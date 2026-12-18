using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinSequence : MonoBehaviour
{
    [SerializeField] private GameObject winParticles;

    [Header("Ghost Tracking")]
    [SerializeField] private int ghostsInLevel = 0;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<PlayerController>())
        {
            Instantiate(winParticles, transform.position, Quaternion.identity);
            /*built-in method to instantiate object at certain time
                item we are instantiating, 
                doing it at this location (of the game object this script is attached to), 
                doing it using default rotation of gameObject(none))
            */

            //delay; need to specifically start co-routine
            PlayWinRoutine();
        }
    }

    public void PlayWinRoutine()
    {
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        //delay; using co-routine
        yield return new WaitForSeconds(2f);

        // Print the location of your JSON save files
        Debug.Log("Save files location: " + Application.persistentDataPath);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        LevelProgressManager.CompleteLevel(currentSceneIndex, ghostsInLevel);
        
        LevelProgressManager.LoadNextLevel();
    }
}
