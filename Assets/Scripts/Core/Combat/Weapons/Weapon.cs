using System.Collections.Generic;
using Unity.Netcode;
using BattleArena.Core;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public SOWeapon weapon;

    [SerializeField] private Collider attackCollider;

    private readonly HitTracker hitTracker = new HitTracker();

    private void Awake()
    {
        if (attackCollider == null) attackCollider = GetComponent<Collider>();
        attackCollider.enabled = false;
    }
    public void BeginAttack()
    {
        attackCollider.enabled = true;
    }
    
    public void FinishAttack()
    {
        attackCollider.enabled = false;
        hitTracker.Reset();
    }

    private void OnTriggerEnter(Collider other)
    {
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.IsListening && !nm.IsServer) return;

        //Safeguard against hitting ourselves;
        if(other.transform.root == transform.root) return;

        if (!other.TryGetComponent(out IDamageable damageable)) return;

        if (hitTracker.TryRegisterHit(damageable))
        {
            damageable.TakeDamage(weapon.damage);
        }
    }

}
