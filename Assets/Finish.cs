using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    bool pindah = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !pindah)
        {
            pindah = true;

            string scene = SceneManager.GetActiveScene().name;

            Debug.Log(scene);

            switch (scene)
            {
                case "Level1":
                    SceneManager.LoadScene("Level2");
                    break;

                case "Level2":
                    SceneManager.LoadScene("Level3");
                    break;

                case "Level3":
                    SceneManager.LoadScene("MainMenu");
                    break;
            }
        }
    }
}