using System;
using UnityEngine;

public class HookScript : MonoBehaviour
{
    [SerializeField]
    private Transform itemHolder;

    private bool itemAttached;
    private HookMovement hookMovement;
    private PlayerAnimation playerAnimation;

    void Awake()
    {
        hookMovement = GetComponentInParent<HookMovement>();
        playerAnimation = GetComponentInParent<PlayerAnimation>();
    }

    void OnTriggerEnter2D(Collider2D target)
    {
        if (Array.IndexOf(Tags.ITEMS, target.tag) != -1)
        {
            itemAttached = true;

            target.transform.parent = itemHolder;
            target.transform.position = itemHolder.position;

            hookMovement.moveSpeed = target.GetComponent<ItemScript>().hookSpeed;

            hookMovement.HookAttachedItem();

            playerAnimation.PullingItemAnimation();

            if (Array.IndexOf(Tags.GOLDS, target.tag) != -1)
            {
                SoundManager.instance.HookGrabGold();
            }

            if (Array.IndexOf(Tags.STONES, target.tag) != -1)
            {
                SoundManager.instance.HookGrabStone();
            }

        }
    }

    public void OnPullEnd()
    {
        if (itemAttached)
        {
            itemAttached = false;
            Transform objChild = itemHolder.GetChild(0);

            objChild.parent = null;
            objChild.gameObject.SetActive(false);

            playerAnimation.IdleAnimation();

            SoundManager.instance.PullSound(false);
        }
    }
}
