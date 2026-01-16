using UnityEngine;
using UnityEngine.UI;

public class ClickWithSound : MonoBehaviour
{
    public void MakeSound(Button button)
    {
        button.GetComponent<AudioSource>().volume = 0.6f;
        button.GetComponent<AudioSource>().Play();
    }
}
