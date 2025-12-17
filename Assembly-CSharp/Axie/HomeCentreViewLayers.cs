using System;
using System.Collections;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C02 RID: 3074
	public class HomeCentreViewLayers : MonoBehaviour
	{
		// Token: 0x06006E72 RID: 28274 RVA: 0x000EB562 File Offset: 0x000E9762
		private void Start()
		{
			this.UpdateUI();
			base.StartCoroutine(this.ScheduleCheck());
		}

		// Token: 0x06006E73 RID: 28275 RVA: 0x000EB578 File Offset: 0x000E9778
		private void UpdateUI()
		{
			if (DateTime.Now.Hour >= 18 || DateTime.Now.Hour < 5)
			{
				this.ShowNightUI(2f);
				return;
			}
			if (DateTime.Now.Hour < 17 && DateTime.Now.Hour >= 6)
			{
				this.ShowNightUI(-2f);
				return;
			}
			float num = Math.Max((float)DateTime.Now.Minute, 1f) / 60f;
			if (DateTime.Now.Hour >= 17)
			{
				this.ShowNightUI(num);
				return;
			}
			this.ShowNightUI(1f - num);
		}

		// Token: 0x06006E74 RID: 28276 RVA: 0x000EB624 File Offset: 0x000E9824
		private IEnumerator ScheduleCheck()
		{
			for (;;)
			{
				yield return new WaitForSeconds(60f);
				this.UpdateUI();
			}
			yield break;
		}

		// Token: 0x06006E75 RID: 28277 RVA: 0x000EB634 File Offset: 0x000E9834
		[Button]
		private void ShowNightUI(float night = 1f)
		{
			bool flag = night > 0.99f;
			bool flag2 = night < 0.01f;
			if (flag)
			{
				this.imgBackgroundDay.gameObject.SetActive(false);
				this.imgBackgroundNight.gameObject.SetActive(true);
				this.imgBackgroundNight.color = Color.white;
				this.imgGiftDay.gameObject.SetActive(false);
				this.imgGiftNight.gameObject.SetActive(true);
				this.imgGiftNight.color = Color.white;
				this.imgLight.gameObject.SetActive(true);
				return;
			}
			if (flag2)
			{
				this.imgBackgroundDay.gameObject.SetActive(true);
				this.imgBackgroundDay.color = Color.white;
				this.imgBackgroundNight.gameObject.SetActive(false);
				this.imgGiftDay.gameObject.SetActive(true);
				this.imgGiftDay.color = Color.white;
				this.imgGiftNight.gameObject.SetActive(false);
				this.imgLight.gameObject.SetActive(false);
				return;
			}
			this.imgBackgroundDay.gameObject.SetActive(true);
			this.imgBackgroundDay.color = Color.white;
			this.imgBackgroundNight.gameObject.SetActive(true);
			this.imgGiftDay.gameObject.SetActive(true);
			this.imgGiftDay.color = Color.white;
			this.imgGiftNight.gameObject.SetActive(true);
			this.imgLight.gameObject.SetActive(false);
			this.imgBackgroundNight.color = new Color(1f, 1f, 1f, night);
			this.imgGiftNight.color = new Color(1f, 1f, 1f, night);
		}

		// Token: 0x04002D20 RID: 11552
		private const int ScheduleTimeCheck = 60;

		// Token: 0x04002D21 RID: 11553
		[SerializeField]
		[Header("Background")]
		private Image imgBackgroundDay;

		// Token: 0x04002D22 RID: 11554
		[SerializeField]
		private Image imgBackgroundNight;

		// Token: 0x04002D23 RID: 11555
		[SerializeField]
		private Image imgGiftDay;

		// Token: 0x04002D24 RID: 11556
		[SerializeField]
		private Image imgGiftNight;

		// Token: 0x04002D25 RID: 11557
		[SerializeField]
		private GameObject imgLight;
	}
}
