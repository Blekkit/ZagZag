using System.Collections;
using UnityEngine;

public class ExpandingProjectile : ProjectileBase
{
    [SerializeField] private float _minExpansionScale;
    [SerializeField] private float _maxExpansionScale;

    public override void Fire()
    {
        Vector3 moveVector = new Vector3(_projectileData.FireDirection.x, 0, _projectileData.FireDirection.y);
        moveVector.Normalize();
        moveVector *= _projectileData.Speed;
        _rb.linearVelocity = moveVector;
    
        StartCoroutine(Expand());

        base.Fire();
    }

    private IEnumerator Expand()
    {
        float timer = 0f;
        float lifetimeRatio = 0f;
        float currentScale = 0f;

        _tf.localScale = Vector3.one;

        while (timer <= _projectileData.LifeTime)
        {
            lifetimeRatio = Mathf.Clamp01(timer / _projectileData.LifeTime);
            currentScale = Mathf.Lerp(_minExpansionScale, _maxExpansionScale, lifetimeRatio);
            _tf.localScale = new Vector3(currentScale, 1f, 1);
            yield return null;
        }

        _tf.localScale = Vector3.one;
    }
}
