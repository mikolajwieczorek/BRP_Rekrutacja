using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EnenmiesController : MonoBehaviour
{
    #region Singleton
    
    public static EnenmiesController Instance;
    
    #endregion
    
    [SerializeField] private List<Sprite> AllEnemies;
    [SerializeField] private List<SpawnPoint> SpawnPoints;
    [SerializeField] private GameObject EnemyPrefab;

    private List<SoulEnemy> _currentEnemyObjects = new List<SoulEnemy>();
    private int _maxEnemies = 3;
    private int _currentEnemies = 0;
    
    private void Awake()
    {
        ConfigureEnemiesController();
        Instance = this;
    }

    private void Start()
    {
        SpawnEnemies();
    }

    private void OnEnable()
    {
        AttachListeners();
    }

    private void OnDisable()
    {
        DettachListeners();
    }

    private void AttachListeners()
    {
        GameEvents.EnemyKilled += EnemyKilled;
    }

    private void DettachListeners()
    {
        GameEvents.EnemyKilled -= EnemyKilled;
    }

    private void EnemyKilled(IEnemy enemy, bool killedByWeakness)
    {
        FreeSpawnPoint(enemy.GetEnemyPosition());
        DestroyKilledEnemy(enemy.GetEnemyObject());
        StartCoroutine(SpawnEnemyViaCor());
    }

    private void SpawnEnemies()
    {
        while (_currentEnemies < _maxEnemies)
        {
            SpawnEnemy();
        }
        AttachEnemiesButtonsNavigation();
    }

    private IEnumerator SpawnEnemyViaCor()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        SpawnEnemy();
        AttachEnemiesButtonsNavigation();
    }

    private void SpawnEnemy()
    {
        if (_currentEnemies >= _maxEnemies)
        {
            Debug.LogError("Max Enemies reached! Kil some to spawn new");
            return;
        }

        int freeSpawnPointIndex = -1;
        for (int i = 0; i < SpawnPoints.Count; i++)
        {
            if (SpawnPoints[i].IsOccupied) continue;
            
            freeSpawnPointIndex = i;
            break;
        }

        if (freeSpawnPointIndex == -1) return;
        
        SpawnPoints[freeSpawnPointIndex].IsOccupied = true;
        SoulEnemy enemy = Instantiate(EnemyPrefab, SpawnPoints[freeSpawnPointIndex].Position.position, Quaternion.identity, transform).GetComponent<SoulEnemy>();
        int spriteIndex = Random.Range(0, AllEnemies.Count);
        enemy.SetupEnemy(AllEnemies[spriteIndex], SpawnPoints[freeSpawnPointIndex]);
        
        _currentEnemyObjects.Insert(freeSpawnPointIndex, enemy);
        _currentEnemies++;
    }

    public void AttachEnemiesButtonsNavigation()
    {
        for (int i = 0; i < _currentEnemyObjects.Count; i++)
        {
            Navigation navigation = new Navigation { mode = Navigation.Mode.Explicit };
            
            navigation.selectOnLeft =
                i > 0
                    ? _currentEnemyObjects[i - 1].InteractionPanelObject.CombatButton
                    : _currentEnemyObjects[^1].InteractionPanelObject.CombatButton;
            
            navigation.selectOnRight = i < _currentEnemyObjects.Count - 1
                ? _currentEnemyObjects[i + 1].InteractionPanelObject.CombatButton
                : _currentEnemyObjects[0].InteractionPanelObject.CombatButton;
            
            _currentEnemyObjects[i].InteractionPanelObject.SetupButtonNavigation(navigation);
        }

        _currentEnemyObjects[1].InteractionPanelObject.SetButtonAsSelected();
    }

    private void DestroyKilledEnemy(GameObject enemy)
    {
        _currentEnemyObjects.Remove(enemy.GetComponent<SoulEnemy>());
        Destroy(enemy);
    }

    private void FreeSpawnPoint(SpawnPoint spawnPoint)
    {
        for (int i = 0; i < SpawnPoints.Count; i++)
        {
            if (spawnPoint != SpawnPoints[i]) continue;
            
            SpawnPoints[i].IsOccupied = false;
            _currentEnemies--;
            break;
        }
    }

    private void ConfigureEnemiesController()
    {
        _maxEnemies = SpawnPoints != null ? SpawnPoints.Count : 3;
    }

}

[System.Serializable]
public class SpawnPoint
{
    public Transform Position;
    public bool IsOccupied;
}