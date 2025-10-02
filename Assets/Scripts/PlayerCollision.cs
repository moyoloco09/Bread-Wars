using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Teleporter")
        {
            if (SceneManager.GetActiveScene().name=="Scene 1")
            {
                SceneManager.LoadScene("Scene 2");
            }
            else
            {
                SceneManager.LoadScene("Scene 1");
            }
        }
    }
}
