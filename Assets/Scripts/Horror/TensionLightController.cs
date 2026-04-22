using UnityEngine;

public class TensionLightController : MonoBehaviour

{

    [Header ("Light Settings")]
    public Light targetLight;
    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;
    public Color calmColour = Color.white;
    public Color tensionColour = Color.red;

    private void Start()

    {
        //Subscribes to the tension change evenet - Observer pattern
        TensionController.Instance.onTensionChanged.AddListener(OnTensionChanged);
    }

    private void OnDestroy()

    {
        //Unsubscribe when destroyed, stopping memory leaks
        TensionController.Instance.onTensionChanged.RemoveListener(OnTensionChanged);
    }
    
    private void OnTensionChanged(float tensionLevel)
    {
        //Lerp light intensity based on the tension
        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, tensionLevel);
        //Lerp light colour from calm to tension
        targetLight.color = Color.Lerp(calmColour, tensionColour, tensionLevel);
    }
}