using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpBarController : MonoBehaviour
{
	[field: SerializeField]
	public Image FillImage { get; private set; }

	// PowerUpBarController.cs
public void Render(float pct)
{
    if (FillImage != null) FillImage.fillAmount = Mathf.Clamp01(pct);
    gameObject.SetActive(pct > 0f);
}
}


