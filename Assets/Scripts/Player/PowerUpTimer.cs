using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PowerUpTimer : MonoBehaviour
{
	[field: SerializeField]
	public float Duration { get; private set; } = 0f;
	[field: SerializeField]
	public float TimeRemaining { get; private set; } = 0f;

	[field: SerializeField] public UnityEvent<float> OnTimerChange { get; private set; }
	[field: SerializeField] public UnityEvent OnTimerCompleted { get; private set; }

	public bool IsActive => TimeRemaining > 0f && Duration > 0f;

	public void StartTimer(float duration)
	{
		Duration = Mathf.Max(0f, duration);
		TimeRemaining = Duration;
OnTimerChange.Invoke(Duration <= 0 ? 0f : Mathf.Clamp01(TimeRemaining / Duration));	}

	void Update()
	{
		if (!IsActive) return;
		TimeRemaining -= Time.deltaTime;
		if (TimeRemaining < 0f)
		{
			TimeRemaining = 0f;
			OnTimerCompleted.Invoke();
		}
		OnTimerChange.Invoke(Duration <= 0 ? 0f : Mathf.Clamp01(TimeRemaining / Duration));
	}
}


