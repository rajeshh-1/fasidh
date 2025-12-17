using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000917 RID: 2327
	public class BanAxieView : MonoBehaviour
	{
		// Token: 0x17001113 RID: 4371
		// (set) Token: 0x0600617C RID: 24956 RVA: 0x000BE8BE File Offset: 0x000BCABE
		public AxieBanInfo BanInfo
		{
			set
			{
				this.banInfo = value;
				this.SetData();
			}
		}

		// Token: 0x0600617D RID: 24957 RVA: 0x000BE8CD File Offset: 0x000BCACD
		private void SetData()
		{
			GameObject gameObject = base.gameObject;
			AxieBanInfo axieBanInfo = this.banInfo;
			gameObject.SafeActive(axieBanInfo != null && axieBanInfo.isBanned);
		}

		// Token: 0x0600617E RID: 24958 RVA: 0x000BE8EC File Offset: 0x000BCAEC
		public void ListenerClickBanInfo()
		{
			DateTime dateTime = this.banInfo.banUntil.FromUnixTimeS();
			string arg = I2L.SafeGet(dateTime.ToString("MMMM"), dateTime.ToString("MMMM"), null);
			string message = I2L.content_notice_ban_axie.Replace("{time}", string.Format("{0:HH:mm} {1} {2:d yyyy}", dateTime, arg, dateTime));
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, false, null, true);
		}

		// Token: 0x04002242 RID: 8770
		private AxieBanInfo banInfo;
	}
}
