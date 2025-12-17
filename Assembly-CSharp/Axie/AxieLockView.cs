using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000912 RID: 2322
	public class AxieLockView : MonoBehaviour
	{
		// Token: 0x0600616B RID: 24939 RVA: 0x000BE414 File Offset: 0x000BC614
		public void Setup(AxieData axie)
		{
			this._axie = axie;
			if (this._axie.bannedInfo.isBanned)
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SafeActive(axie.IsLocked);
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x000BE450 File Offset: 0x000BC650
		public void OnClicked()
		{
			if (!this._axie.IsLocked)
			{
				return;
			}
			string message;
			if (this._axie.playableAt == 0L)
			{
				string arg = I2L.SafeGet(this._axie.UnlockTime.ToString("MMMM"), this._axie.UnlockTime.ToString("MMMM"), null);
				message = I2L.content_notice_lock_axie.Replace("{time}", string.Format("{0} {1:d yyyy}", arg, this._axie.UnlockTime));
			}
			else
			{
				message = I2L.content_notice_lock_axie_playable_at.Replace("{time}", string.Format("{0:G}", this._axie.UnlockTime));
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, false, null, true);
		}

		// Token: 0x04002236 RID: 8758
		private BaseAxieData _axie;
	}
}
