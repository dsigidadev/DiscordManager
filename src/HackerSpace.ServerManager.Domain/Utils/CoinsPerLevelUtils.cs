namespace HackerSpace.ServerManager.Domain.Utils;

public class CoinsPerLevelUtils
{
    private const int COIN_BOOST_MAX = 32;
    private const int COIN_BOOST_MIN = 3;

    private const int COINS_AFTER_30_LEVEL = 1000;
    public static decimal GetCoinsFromLevel(uint currentLevel)
    {
        if (currentLevel == 0) return 0;

        if (currentLevel >= 30) return COINS_AFTER_30_LEVEL;

        var isMaximus = (currentLevel - 1) % 5 == 0;
        uint coinsToGive = isMaximus ? currentLevel * COIN_BOOST_MAX : currentLevel * COIN_BOOST_MIN;
        return coinsToGive;
    }
}
