using System.Collections;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private IntValue _entityHealth;
    [SerializeField] private MenuManager _menuManager;
    [SerializeField] IntValue _playerScore;


    [Header("Settings")]
    [SerializeField] bool _isEnemy;
    [SerializeField] private int _maxHealth = 10;
    [SerializeField] private float _invulnTime;
    [SerializeField] private int _enemyScoreAmount = 10;

    public bool CanBeDamaged { get; private set; } = true;

    public int GetCurrentHealth()
    {
        return _entityHealth.Value;
    }

    public void TakeDamage(int amount, bool doesCauseIvuln)
    {
        _entityHealth.SetValue(_entityHealth.Value - amount);

        if (_entityHealth.Value <= 0)
        {
            Die();
        }
        else if (doesCauseIvuln)
        {
            StartCoroutine(DoInvulnTime(_invulnTime));
        }
    }

    public void MakeInvulnerable(float time)
    {
        StartCoroutine(DoInvulnTime(time));
    }

    private IEnumerator DoInvulnTime(float time)
    {
        CanBeDamaged = false;
        yield return new WaitForSeconds(time);
        CanBeDamaged = true;
    }

    private void Die()
    {
        if (_isEnemy)
        {
            _playerScore.SetValue(_playerScore.Value + _enemyScoreAmount);
            Destroy(gameObject);
        }
        else
        {
            _menuManager.OpenMenu(EMenu.gameOver);
        }
    }

    private void Awake()
    {
        if (_entityHealth == null)
        {
            ScriptableObject so = ScriptableObject.CreateInstance("IntValue");
            _entityHealth = (IntValue)so;
        }
        _entityHealth.MaxValue = _maxHealth;

        _entityHealth.SetValue(_maxHealth);
    }
}
