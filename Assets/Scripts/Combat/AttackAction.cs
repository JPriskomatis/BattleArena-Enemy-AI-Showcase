using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using System;
using Unity.Netcode.Components;
public class AttackAction : MonoBehaviour
{
    [Header("Attack Settings")]
    public Weapon currentWeapon;

    [Header("Animation Settings")]
    [SerializeField] private NetworkAnimator anim;
    private bool readyToAttack = true;

    public void TryAttack()
    {
        if (readyToAttack)
        {
            anim.SetTrigger("Attack");

            readyToAttack = false;
            AttackCooldown().Forget();
        }
    }

    private async UniTask AttackCooldown()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(currentWeapon.weapon.attackSpeed));
        readyToAttack = true;

    }

    public void CheckDamage()
    {
        currentWeapon.BeginAttack();
    }

    public void FinishAttack()
    {
        currentWeapon.FinishAttack();
    }
}
