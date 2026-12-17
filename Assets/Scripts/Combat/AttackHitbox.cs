using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _knockbackOriginPoint;
    [SerializeField] private GameObject _owningObject;

    private int _damage = 1;
    private float _knockbackForce = 1f;
    private EffectData _effectData;

    /// <summary>
    /// initalises the damage, knockback and effects for the attack
    /// </summary>
    /// <param name="attackData">the data containing the values</param>
    public void Initialise(MeleeAttackData attackData)
    {
        _damage = attackData.Damage;
        _knockbackForce = attackData.KnockbackForce;
        _effectData = attackData.EffectData;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject collidedGameObject = other.gameObject;
        
        //early out on self hit
        if (collidedGameObject == _owningObject)
            return;

        DealDamage(collidedGameObject);
        ApplyEffects(collidedGameObject);
        ApplyKnockback(collidedGameObject);
    }

    /// <summary>
    /// deals damage to a target entity, if the object has EntityHealth component
    /// </summary>
    /// <param name="target">the target object</param>
    private void DealDamage(GameObject target)
    {
        if (target.TryGetComponent<EntityHealth>(out EntityHealth targetHealth))
        {
            targetHealth.TakeDamage(_damage, true);
        }
    }

    /// <summary>
    /// applies effects to the target entity, if the object has an EffectManager component
    /// </summary>
    /// <param name="target">the target object</param>
    private void ApplyEffects(GameObject target)
    {
        if (target.TryGetComponent<EffectManager>(out EffectManager effectManager))
        {
            effectManager.StartEffect(_effectData);
        }
    }

    /// <summary>
    /// applies knockback to an entity, if it has a rigidbody component
    /// </summary>
    /// <param name="target">the target object</param>
    private void ApplyKnockback(GameObject target)
    {
        if (target.TryGetComponent<Rigidbody>(out Rigidbody targetRigidbody))
        {
            Vector3 forceDirection = target.transform.position - _knockbackOriginPoint.position;
            forceDirection.Normalize();
            targetRigidbody.AddForce(forceDirection * _knockbackForce, ForceMode.Impulse);
        }
    }
}
