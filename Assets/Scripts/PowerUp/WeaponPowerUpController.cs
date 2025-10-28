using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPowerUpController : PowerUpController
{
    [field: SerializeField]
    public Weapon Weapon { get; private set; }

    public override void Collect(PlayerController player)
    {
        player.Weapon = Weapon;
        PowerUpTimer timer = player.GetComponent<PowerUpTimer>();
        if (timer != null)
        {
            timer.StartTimer(10f);
            timer.OnTimerCompleted.AddListener(player.RestoreOriginalWeapon);
        }
        base.Collect(player);
    }
}
