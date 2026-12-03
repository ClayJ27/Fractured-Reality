using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{

    [SerializeField] private string death_screen = "GameOverScreen";


    void OnTriggerEnter2D(Collider2D other) // Checks if an enemy has spawned on top of another enemy
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(death_screen);
        }

    }
}
