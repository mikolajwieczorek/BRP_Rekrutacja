using UnityEngine;

public class SoulEnemy : MonoBehaviour, IEnemy
{
    [SerializeField] public InteractionPanel InteractionPanelObject;
    [SerializeField] private ActionsPanelCombat ActionsPanelObject;
    [SerializeField] private SpriteRenderer EnemySpriteRenderer;
    
    private SpawnPoint _enemyPosition;

    private bool _isBowVulnerable = false;
    
    public void SetupEnemy(Sprite sprite, SpawnPoint spawnPoint)
    {
        EnemySpriteRenderer.sprite = sprite;
        _enemyPosition = spawnPoint;
        gameObject.SetActive(true);
        
        _isBowVulnerable = Random.value > 0.5f; // Randomly decide vulnerability
    }

    public SpawnPoint GetEnemyPosition()
    {
        return _enemyPosition;
    }

    public GameObject GetEnemyObject()
    {
        return this.gameObject;
    }

    private void ActiveCombatWithEnemy()
    {
        ActiveInteractionPanel(false);
        ActiveActionPanel(true);
    }

    public void ActiveInteractionPanel(bool active)
    {
        if (active)
            InteractionPanelObject.Show();
        else
            InteractionPanelObject.Hide();
    }

    private void ActiveActionPanel(bool active)
    {
        if (active)
            ActionsPanelObject.Show();
        else
            ActionsPanelObject.Hide();
    }

    private void UseBow()
    {
        // USE BOW
        GameEvents.EnemyKilled?.Invoke(this, _isBowVulnerable);
    }

    private void UseSword()
    {
        GameEvents.EnemyKilled?.Invoke(this, !_isBowVulnerable);
        // USE SWORD
    }

    #region OnClicks

    public void Combat_OnClick()
    {
        ActiveCombatWithEnemy();
    }

    public void Bow_OnClick()
    {
        UseBow();
    }

    public void Sword_OnClick()
    {
        UseSword();
    }

    #endregion
}


public interface IEnemy
{
    SpawnPoint GetEnemyPosition();
    GameObject GetEnemyObject();
}
