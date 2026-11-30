using UnityEngine;
using UnityEngine.InputSystem;

public class BackgroundMusic : MonoBehaviour
{
    [SerializeField] private AudioSource music;
    private bool mutedMusic = false;
    private bool shouldBePlaying = true;
    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            if (!mutedMusic) 
            {
                mutedMusic = true;
                MuteMusic();
            }
            else
            {
                mutedMusic = false;
                if (shouldBePlaying) ActivateMusic();
            }
        }
    }

    public void CheckForActivateMusic()
    {
        shouldBePlaying = true;
        if (!mutedMusic) ActivateMusic();
    }
    public void CheckForMuteMusic()
    {
        shouldBePlaying = false;
        MuteMusic();
    }
    private void MuteMusic() => music.mute = true;
    private void ActivateMusic() => music.mute = false;
}
