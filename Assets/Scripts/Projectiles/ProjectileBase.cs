using System.Collections;
using UnityEngine;

public abstract class ProjectileBase : PoolableObject
{
    protected Rigidbody _rb;
    protected Transform _tf;

    protected ProjectileData _projectileData;

    private float _lifeTimer = 0;

    public void Initialise(ProjectileData data)
    {
        _projectileData = data;
        _tf.localScale = data.Scale;
    }

    public virtual void Fire()
    {
        StartCoroutine(StartLifeTimer());
    }

    protected IEnumerator StartLifeTimer()
    {
        _lifeTimer = 0;

        while (_lifeTimer < _projectileData.LifeTime)
        {
            _lifeTimer += Time.deltaTime;
            yield return null;
        }

        OnLifeTimeEnd();
        Destroy();
    }

    #region EventCalls
    protected virtual void OnProjectileDestroyed() { }

    protected virtual void OnTargetHit() { }

    protected virtual void OnFinalHit() { }

    protected virtual void OnLifeTimeEnd() { }

    protected virtual void OnEnvironmentHit() { }
    #endregion

    private void Destroy()
    {
        OnProjectileDestroyed();
        StopAllCoroutines();
        ReturnToPool();
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _tf = GetComponent<Transform>();
    }

    private void OnTriggerEnter(Collider collider)
    {
        //wall colision
        if (collider.gameObject.CompareTag("Environment"))
        {
            OnEnvironmentHit();
            Destroy();
            return;
        }

        //effect
        if (collider.gameObject.TryGetComponent<EffectManager>(out EffectManager effectManager))
        {
            effectManager.StartEffect(_projectileData.EffectData);
        }

        //damage
        if (collider.gameObject.TryGetComponent<EntityHealth>(out EntityHealth targetHealth))
        {
            targetHealth.TakeDamage(_projectileData.Damage, true);

            OnTargetHit();

            if (_projectileData.PierceAmount <= 0)
            {
                OnFinalHit();
                Destroy();
            }
            else
            {
                _projectileData.PierceAmount--;
            }
        }
    }
}
