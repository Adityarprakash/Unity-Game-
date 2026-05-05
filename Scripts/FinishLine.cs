using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] float restartDelay = 1f;
    [SerializeField] ParticleSystem FinishEffect;
   void OnTriggerEnter2D(Collider2D collision) 
   {
     int layerIndex = LayerMask.NameToLayer("Player");

     if (collision.gameObject.layer == layerIndex)
        {
            FinishEffect.Play();
            Invoke("ReloadScene", restartDelay);
            
        }

     
    }
    void ReloadScene()
        {
            SceneManager.LoadScene(0);
        }
}
