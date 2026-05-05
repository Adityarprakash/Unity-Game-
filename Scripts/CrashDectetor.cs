using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDectetor : MonoBehaviour
{
    [SerializeField] float restartDelay = 1f;
    [SerializeField] ParticleSystem CrashEffect;

    PlayerController playerController;

    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
    }
    void OnTriggerEnter2D(Collider2D collision) 
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            playerController.DisableControl();
            CrashEffect.Play();
            Invoke("ReloadScene", restartDelay);

        }

             
    }
    void ReloadScene()
        {
            SceneManager.LoadScene(0);
        }
}
