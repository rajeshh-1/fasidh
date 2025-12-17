using System;
using Axie;
using TMPro;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x02000193 RID: 403
	public class AFKRewardTimer : MonoBehaviour
	{
		// Token: 0x06000A76 RID: 2678 RVA: 0x0001E1BE File Offset: 0x0001C3BE
		private void Start()
		{
			this.maxSeconds = 43200;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0001E1CC File Offset: 0x0001C3CC
		private void Update()
		{
			long num = AfkRewardsService.GetElapsedSeconds();
			num = Math.Min(num, (long)this.maxSeconds);
			string text = num.FormatTimeFromSeconds();
			if (this.shortText)
			{
				this.tmpTimer.text = ((num == (long)this.maxSeconds) ? ("<color=#FFE500>" + text + "</color>") : text);
				return;
			}
			this.tmpTimer.text = ((num == (long)this.maxSeconds) ? I2L.afk_timer_max_time.Replace("{Time}", text) : I2L.afk_timer_remain_time.Replace("{Time}", text));
		}

		// Token: 0x0400066B RID: 1643
		public TextMeshProUGUI tmpTimer;

		// Token: 0x0400066C RID: 1644
		public bool shortText;

		// Token: 0x0400066D RID: 1645
		private int maxSeconds;
	}
}
