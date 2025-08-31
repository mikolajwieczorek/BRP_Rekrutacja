public static class GameEvents
{
    public delegate void OnEnemyKilled(IEnemy enemy, bool killedByWeakness);
    public static OnEnemyKilled EnemyKilled;
}

