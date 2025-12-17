using System;
using System.Collections;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUI.Common
{
	// Token: 0x020000DB RID: 219
	public class MissionTabTimer : MonoBehaviour
	{
		// Token: 0x060006A2 RID: 1698 RVA: 0x000124D7 File Offset: 0x000106D7
		public void ShowCountdown(Sprite icon, string prefixTime, long toUnixSeconds, Color colorBG)
		{
			this.icon = icon;
			this.prefixTime = prefixTime;
			this.toUnixSeconds = toUnixSeconds;
			this.colorBG = colorBG;
			this.StopCountdown();
			this.coroutineCountdown = Runner.StartCoroutine(this.UpdateCountdown(), null);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001250E File Offset: 0x0001070E
		private void OnDestroy()
		{
			this.StopCountdown();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00012516 File Offset: 0x00010716
		private void StopCountdown()
		{
			if (this.coroutineCountdown != null)
			{
				Runner.StopCoroutine(this.coroutineCountdown, null);
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001252C File Offset: 0x0001072C
		private IEnumerator UpdateCountdown()
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			long diffSeconds = this.toUnixSeconds - num;
			WaitForSeconds waitSeconds = new WaitForSeconds(1f);
			base.gameObject.SetActive(true);
			this.imageBG.color = this.colorBG;
			this.imageIcon.sprite = this.icon;
			this.imageIcon.gameObject.SetActive(this.icon != null);
			while (diffSeconds >= 0L)
			{
				this.textTime.text = this.prefixTime + diffSeconds.GetDayHourFormat(true);
				yield return waitSeconds;
				diffSeconds -= 1L;
			}
			base.gameObject.SetActive(false);
			yield break;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001253B File Offset: 0x0001073B
		public void ShowText(string text, Color bgColor)
		{
			base.StopAllCoroutines();
			this.textTime.text = text;
			this.imageIcon.gameObject.SetActive(false);
			this.imageBG.color = bgColor;
			base.gameObject.SetActive(true);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00012578 File Offset: 0x00010778
		public void ResetState()
		{
			this.toUnixSeconds = 0L;
		}

		// Token: 0x040003D2 RID: 978
		[SerializeField]
		private Image imageBG;

		// Token: 0x040003D3 RID: 979
		[SerializeField]
		private Image imageIcon;

		// Token: 0x040003D4 RID: 980
		[SerializeField]
		private TMP_Text textTime;

		// Token: 0x040003D5 RID: 981
		private Sprite icon;

		// Token: 0x040003D6 RID: 982
		private string prefixTime;

		// Token: 0x040003D7 RID: 983
		private long toUnixSeconds;

		// Token: 0x040003D8 RID: 984
		private Color colorBG;

		// Token: 0x040003D9 RID: 985
		private Coroutine coroutineCountdown;
	}
}
