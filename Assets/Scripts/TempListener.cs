using UnityEngine;

public class TempListener : MonoBehaviour
{
    public AudioSource beep;

    public void OnPlatformGone()
    {
        if (beep != null) beep.Play();
        Debug.Log("¡Plataforma desaparecida!");
    }
}
