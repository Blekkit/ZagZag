using System.Collections;
using UnityEngine;

public abstract class UsableAbility : MonoBehaviour
{
    [Header("Ability Base Settings")]
    public string AbilityName;

    [SerializeField] private int AbilityCooldown;

    protected bool _isHoldingButton = false;

    public int GetCooldown()
    {
        return AbilityCooldown;
    }

    public void OnButtonReleased()
    {
        _isHoldingButton = false;
    }

    public abstract IEnumerator UseAbility(Vector3 targetPosition);
}
