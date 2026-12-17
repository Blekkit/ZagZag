using System.Collections;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Move _entityMovement;
    [SerializeField] private Scating _entitiyScating;
    [SerializeField] private EntityHealth _entityHealth;
    [SerializeField] private MeleeAttack _poisonDetonationAttack;

    [Header("Settings")]
    [SerializeField] private float _entityMinSlowedSpeed = 0.1f;
    [SerializeField] private int _maxPoisonStacks = 5;
    [SerializeField] private MeleeAttackData _poisonDetonationData;
    [SerializeField] private int _poisonDetonationKillSpreadStackAmount = 3;

    private int _currentPoisonStacks = 0;
    private float _effectTimer = 0;

    public void StartEffect(EffectData data)
    {
        if (data.EffectType == EEffect.poison && _currentPoisonStacks >= 0)
        {
            HandlePoisonStacking(data);
            return;
        }

        StartCoroutine(ApplyEffect(data));
    }

    private void HandlePoisonStacking(EffectData data)
    {
        if (data.EffectDuration == 0)
        {
            _currentPoisonStacks += 2;
        }
        else
        {
            _currentPoisonStacks++;
        }

        _effectTimer = 0;

        if (_currentPoisonStacks >= _maxPoisonStacks)
        {
            _currentPoisonStacks -= _maxPoisonStacks;
            if (_currentPoisonStacks <= 0)
            {
                _effectTimer = 999;
            }
            PoisonDetonation();
        }
    }

    private void PoisonDetonation()
    {
        int spreadingStacks = 1;

        if (_entityHealth.GetCurrentHealth() <= _poisonDetonationData.Damage)
        {
            spreadingStacks = _poisonDetonationKillSpreadStackAmount;
        }

        _poisonDetonationAttack.Attack(_poisonDetonationData);

        _entityHealth.TakeDamage(_poisonDetonationData.Damage, false);
    }

    #region EffectCalls
    private IEnumerator ApplyEffect(EffectData data)
    {
        Debug.Log($"Applying effect {data.EffectType} for {data.EffectDuration} to entity {gameObject.name}");

        if (data.EffectType == EEffect.none)
        {
            yield break;
        }

        if (data.EffectType == EEffect.scating)
        {
            _entitiyScating.PerformScate(data.ScateData);
            _entityMovement.SetCanMove(false, data.ScateData.ScateTime);
            yield break;
        }

        _effectTimer = 0f;

        OnEffectStart(data);

        while (_effectTimer <= data.EffectDuration)
        {
            _effectTimer += Time.deltaTime;
            if (_effectTimer % data.EffectTickDelay == 0)
            {
                OnEffectTick(data);
            }

            yield return new WaitForEndOfFrame();
        }

        OnEffectEnd(data);
        yield return null;
    }

    private void OnEffectStart(EffectData data)
    {
        switch (data.EffectType)
        {
            case EEffect.slow:
                float slowedSpeed = Mathf.Max(_entityMovement.GetCurrentMoveSpeed() - data.EffectStrength, _entityMinSlowedSpeed);
                _entityMovement.SetTempSpeed(slowedSpeed);
                break;
        }
    }

    private void OnEffectTick(EffectData data)
    {
        switch (data.EffectType)
        {
            case EEffect.poison:
                _entityHealth.TakeDamage((int)data.EffectStrength * _currentPoisonStacks, false);
                break;
        }
    }

    private void OnEffectEnd(EffectData data)
    {
        switch (data.EffectType)
        {
            case EEffect.poison:
                _currentPoisonStacks = 0;
                break;

            case EEffect.slow:
                _entityMovement.ResetSpeed();
                break;
        }
    }
    #endregion
}
