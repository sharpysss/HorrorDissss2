using UnityEngine;
using UnityEngine.Events;

public class TensionController : MonoBehaviour

{
  //Calling singelton to use Instance property
   public static TensionController Instance {get; private set;}
//Tension level and determines how 'tense' the atmosphere is in game
  [Range(0f, 1f)]
  public float tensionLevel = 0f;
  public float tensionDecayRate = 0.05f;
//Observer pattern in use
    public UnityEvent<float> onTensionChanged;

 private void Awake()
    {
        
        if(Instance != null && Instance != this)
      {
        //Destroy duplicate if one already exists
        Destroy(gameObject);
        return;
      }
      Instance = this;
    }
   
   private void Update()
{
    if (tensionLevel > 0f)
    {
        //Decreases tension over time slowly reducing the tension level
        DecreaseTension(tensionDecayRate * Time.deltaTime);
    }
}


public void SetTension(float newTension)
{
    //Clamps tension level within 0 and 1
    tensionLevel = Mathf.Clamp01(newTension);
    //Once observer pattern is fired then newe tension value sent to every script using it
    onTensionChanged.Invoke(tensionLevel);
}

    public void IncreaseTension(float amount)
    {
        SetTension(tensionLevel + amount);
    }

    public void DecreaseTension(float amount)
    {
        SetTension(tensionLevel - amount);
    }
}