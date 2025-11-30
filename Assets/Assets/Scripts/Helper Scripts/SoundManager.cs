using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField]
    private AudioSource hookGrabGoldFx, hookGrabStoneFx, playerLaughFx, pullSoundFx, ropeStretchFx, timeRunningOutFx, gameEndFx;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void HookGrabGold()
    {
        hookGrabGoldFx.Play();
    }

    public void HookGrabStone()
    {
        hookGrabStoneFx.Play();
    }

    public void PlayerLaugh()
    {
        playerLaughFx.Play();
    }

    public void RopeStretch(bool shouldPlay)
    {
        if (shouldPlay && !ropeStretchFx.isPlaying)
        {
            ropeStretchFx.Play();
        }

        if (!shouldPlay && ropeStretchFx.isPlaying)
        {
            ropeStretchFx.Stop();
        }
    }

    public void PullSound(bool shouldPlay)
    {
        if (shouldPlay && !pullSoundFx.isPlaying)
        {
            pullSoundFx.Play();
        }

        if (!shouldPlay && pullSoundFx.isPlaying)
        {
            pullSoundFx.Stop();
        }
    }

    public void TimeRunningOut(bool shouldPlay)
    {
        if (shouldPlay && !timeRunningOutFx.isPlaying)
        {
            timeRunningOutFx.Play();
        }

        if (!shouldPlay && timeRunningOutFx.isPlaying)
        {
            timeRunningOutFx.Stop();
        }
    }

    public void GameEnd()
    {
        gameEndFx.Play();
    }
}
