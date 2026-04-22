using UnityEngine;

public class TensionAudioController : MonoBehaviour

{
    [Header ("Audio Sources")]
    public AudioSource ambientSource;
    public AudioSource tensionSource;

    [Header("Audio Clips")]
    public AudioClip ambientClip;
    public AudioClip tensionClip;

    private void Start()
    {
        //Subscribe to tension changed event - Observer pattern
        TensionController.Instance.onTensionChanged.AddListener(OnTensionChanged);

        //Satrt playing ambient sound on loop
        ambientSource.clip = ambientClip;
        ambientSource.loop = true;
        ambientSource.Play();

        //Start tension sound at zero volume
        tensionSource.clip = tensionClip;
        tensionSource.loop = true;
        tensionSource.volume = 0f;
        tensionSource.Play();
    }
    private void OnDestroy()
    {
        //Unsubscribe to prevent memory leaks
        TensionController.Instance.onTensionChanged.RemoveListener(OnTensionChanged);
    }

    private void OnTensionChanged(float tensionLevel)
    {
        //Fade ambient sound out as tension increases
        ambientSource.volume = Mathf.Lerp(1f, 0f, tensionLevel);

        //Fade tension sound in as tension increases
        tensionSource.volume = Mathf.Lerp(0f, 1f, tensionLevel);
    }
}