using UnityEngine;

public class CharSelectManager : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] GameObject dinoSprites;
    [SerializeField] GameObject froggySprites;
    void Start()
    {
       Time.timeScale = 0; 
    }
    void BeginGame()
    {
        Time.timeScale = 1;
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);
    }   
    public void ChooseDino()
    {
        dinoSprites.SetActive(true);
        BeginGame();
    }
    public void ChooseFroggy()
    {
        froggySprites.SetActive(true);
        BeginGame();
    }


}
