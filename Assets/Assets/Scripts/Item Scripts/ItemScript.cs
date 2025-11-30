using UnityEngine;

public class ItemScript : MonoBehaviour
{
    public float hookSpeed;
    public int scoreValue;

    void OnDisable()
    {
        GameplayManager.instance.DisplayScore(scoreValue);
    }
}
