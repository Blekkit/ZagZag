using System.Collections;
using UnityEngine;

public class KnightDash : UsableAbility
{
    [Header("Charge Settings")]
    [SerializeField] private ScateData _chargingScateData;
    [SerializeField] private ScateData _dashScateData;
    [SerializeField] private float _minChargeTime = 0.5f;
    [SerializeField] private float _minDamage;
    [SerializeField] private float _maxDamage;
    [SerializeField] private float _minLength;
    [SerializeField] private float _maxLength;
    [SerializeField] private float _chargingTime;
    //[SerializeField] private float _chargeMoveSpeed = 0.1f;

    [Header("Dash Settings")]
    [SerializeField] private float _windupTime;
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _cooldownTime;
    [SerializeField] private EHitboxShape _hitboxShape = EHitboxShape.square;
    [SerializeField] private Vector3 _hitboxPositionOffset = Vector3.zero;
    [SerializeField] private float _knockback;
    [SerializeField] private MeleeAttackData _attackData;

    [Header("References")]
    [SerializeField] private GameObject _hitboxIndicator;
    [SerializeField] private Transform _indicatorParent;
    [SerializeField] private MeleeAttack _attack;
    [SerializeField] private Scating _characterScating;
    [SerializeField] private CharacterRotation _rotation;


    public override IEnumerator UseAbility(Vector3 targetPosition)
    {
        _isHoldingButton = true;
        _characterScating.StopScateLoop();
        _characterScating.StopScate();
        Vector3 targetDirection = targetPosition - transform.position;
        _rotation.RotateBodyPart(targetDirection, EPlayerBodyPart.legs);
        _hitboxIndicator.SetActive(true);

        float chargeRatio = 0;
        float chargeTimer = 0;
        float currentDamage = 0;
        float currentLength = 0;

        //charging loop
        while (_isHoldingButton || chargeTimer <= _minChargeTime)
        {
            chargeRatio = Mathf.Clamp01(chargeTimer / _chargingTime);
            currentDamage = Mathf.Lerp(_minDamage, _maxDamage, chargeRatio);
            currentLength = Mathf.Lerp(_minLength, _maxLength, chargeRatio);
            _indicatorParent.localScale = new Vector3(1, 1, currentLength);
            chargeTimer += Time.deltaTime;
            yield return null;
        }

        if (_dashScateData.ScateSpeed == 0)
        {
            Debug.LogError($"Knight dash speed is set to 0. Dash Movespeed cannot be 0.");
            yield break;
        }

        float activeTime = currentLength / _dashScateData.ScateSpeed;
        _dashScateData.ScateTime = activeTime;
        _attackData.ActiveTime = activeTime;
        _attackData.Damage = (int)currentDamage;

        //dash
        _attack.PerformAttack(_attackData);
        _hitboxIndicator.SetActive(false);
        _characterScating.PerformScate(_dashScateData);
        yield return new WaitForSeconds(_dashScateData.ScateTime);
        _characterScating.StartScateLoop();
    }

    //private void Awake()
    //{
    //    _attackData = new MeleeAttackData();
    //    _attackData.HitboxShape = _hitboxShape;
    //    _attackData.WindupTime = _windupTime;
    //    _attackData.WinddownTime = _cooldownTime;
    //    _attackData.AttackPositionOffset = _hitboxPositionOffset;
    //}
}
