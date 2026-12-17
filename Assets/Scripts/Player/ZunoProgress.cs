
using System.Collections.Generic;

public static class ZunoProgress
{
    public static int KeyCount { get; private set; }
    public static int KeyScore { get; private set; }
    public static int CollectibleScore { get; private set; }

    private static HashSet<string> collectedKeys = new HashSet<string>();

    public static bool HasCollectedKey(string levelName)
    {
        return collectedKeys.Contains(levelName);
    }

    public static bool CollectKey(string levelName)
    {
        if (collectedKeys.Contains(levelName))
        {
            return false;
        }

        collectedKeys.Add(levelName);
        KeyCount++;
        KeyScore += 100;

        return true;
    }

    public static void CommitCollectibleScore(int amount)
    {
        if (amount > 0)
        {
            CollectibleScore += amount;
        }
    }
}
