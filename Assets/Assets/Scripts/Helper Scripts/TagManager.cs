using UnityEngine;

public class Tags
{
    public const string LARGE_GOLD = "LargeGold";
    public const string MEDIUM_GOLD = "MediumGold";
    public const string SMALL_GOLD = "SmallGold";
    public const string DELIVER_ITEM = "DeliverItem";
    public const string LARGE_STONE = "LargeStone";
    public const string MEDIUM_STONE = "MediumStone";

    public readonly static string[] ITEMS = { LARGE_GOLD, MEDIUM_GOLD, SMALL_GOLD, LARGE_STONE, MEDIUM_STONE };
    public readonly static string[] GOLDS = { LARGE_GOLD, MEDIUM_GOLD, SMALL_GOLD };
    public readonly static string[] STONES = { LARGE_STONE, MEDIUM_STONE };
}

public class AnimationTags
{
    public const string IDLE_ANIMATION = "Idle";
    public const string ROPE_WRAP_ANIMATION = "Rope Wrap";
}