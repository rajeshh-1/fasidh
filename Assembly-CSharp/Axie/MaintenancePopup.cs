using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008FD RID: 2301
	public class MaintenancePopup : MonoBehaviour
	{
		// Token: 0x06006101 RID: 24833 RVA: 0x000BCBDC File Offset: 0x000BADDC
		private void Update()
		{
			float num = Time.realtimeSinceStartup - this.beginTime;
			int num2 = (int)((float)this.beginRemainTime - num);
			if (num2 > 0)
			{
				this.textRemain.text = num2.GetDetailTimeFormat(true);
				return;
			}
			Action action = this.onTimerEnd;
			if (action != null)
			{
				action();
			}
			this.onTimerEnd = null;
			this.textRemain.text = "";
		}

		// Token: 0x06006102 RID: 24834 RVA: 0x000BCC40 File Offset: 0x000BAE40
		public void Show(DateTime from, DateTime to, string message, Action timerEndCallback)
		{
			this.onTimerEnd = timerEndCallback;
			DateTime d = DateTime.UtcNow.ToUniversalTime();
			this.textMessage.text = message;
			this.beginRemainTime = (int)(to - d).TotalSeconds;
			this.beginTime = Time.realtimeSinceStartup;
		}

		// Token: 0x06006103 RID: 24835 RVA: 0x0000804A File Offset: 0x0000624A
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x040021E6 RID: 8678
		[SerializeField]
		private TextMeshProUGUI textMessage;

		// Token: 0x040021E7 RID: 8679
		[SerializeField]
		private TextMeshProUGUI textRemain;

		// Token: 0x040021E8 RID: 8680
		private int beginRemainTime;

		// Token: 0x040021E9 RID: 8681
		private float beginTime;

		// Token: 0x040021EA RID: 8682
		private Action onTimerEnd;
	}
}
