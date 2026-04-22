using UnityEngine;


public class GameManager : MonoBehaviour
{
//Singleton instance
public static GameManager Instance {get; private set;}

//current state being tracked
public enum GameState
{
    Playing,
    Paused,
    GameOver
}

public GameState currentState = GameState.Playing;

//runs automaitcally
private void Awake ()
{ //If a GameManager exists already, destroy duplicate
    if (Instance != null && Instance != this)
{

 Destroy(gameObject);
 return;
    
}

//Set this as new instance
Instance = this;

//Keeps this object across different scene loads
DontDestroyOnLoad(gameObject);
}
//Pauses game by stoppinng time
public void PauseGame()
{
    currentState = GameState.Paused;
    Time.timeScale = 0f;
}
//Resumes game and therefore restores the time
public void ResumeGame()
{
    currentState = GameState.Playing;
    Time.timeScale = 1.0f;
}
//Monster catches player, results in the gameover state
public void GameOver()
{
    currentState = GameState.GameOver;
}
}