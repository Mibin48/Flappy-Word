using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TextMeshProUGUI score;
    public GameObject gameover;
    public AudioSource s,over;

    public void AddScore()
    {
        playerScore++;
        score.text = playerScore.ToString();
        s.Play();
    }
    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Gameover()
    {
        gameover.SetActive(true);
        over.Play();
    }
}
