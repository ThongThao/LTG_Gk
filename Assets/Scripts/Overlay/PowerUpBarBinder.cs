using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpBarBinder : MonoBehaviour
{
	[field: SerializeField]
	public GameController GameController { get; private set; }
	[field: SerializeField]
	public PowerUpBarController PowerUpBar { get; private set; }

	private PowerUpTimer _currentTimer;

	private void OnEnable()
	{
		if (GameController != null)
		{
			GameController.OnPlayerSpawn.AddListener(HandlePlayerSpawn);
		}
	}

	private void OnDisable()
	{
		if (GameController != null)
		{
			GameController.OnPlayerSpawn.RemoveListener(HandlePlayerSpawn);
		}
		DetachFromTimer();
	}

	private void HandlePlayerSpawn(PlayerController player)
	{
		DetachFromTimer();
		_currentTimer = player.GetComponent<PowerUpTimer>();
		if (_currentTimer != null && PowerUpBar != null)
		{
			_currentTimer.OnTimerChange.AddListener(PowerUpBar.Render);
		}
	}

	private void DetachFromTimer()
	{
		if (_currentTimer != null && PowerUpBar != null)
		{
			_currentTimer.OnTimerChange.RemoveListener(PowerUpBar.Render);
		}
		_currentTimer = null;
	}
}


