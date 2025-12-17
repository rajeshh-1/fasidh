using System;
using Axie;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class BlockchainIconView : MonoBehaviour
{
	// Token: 0x1700009C RID: 156
	// (set) Token: 0x060001D7 RID: 471 RVA: 0x00007EE9 File Offset: 0x000060E9
	public BaseAxieData AxieData
	{
		set
		{
			this.axieData = value;
			this.SetData();
		}
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00007EF8 File Offset: 0x000060F8
	private void SetData()
	{
		this.iconBlockchain.SafeActive(AxieTypeUtils.IsRonin(this.axieData.axieType));
		if (this.axieData.bannedInfo.isBanned)
		{
			this.iconLock.SetActive(false);
			return;
		}
		this.iconLock.SafeActive(this.axieData.IsLocked);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x00007F58 File Offset: 0x00006158
	public void ListenerClickIcon()
	{
		if (!this.axieData.IsLocked)
		{
			return;
		}
		string message = string.Empty;
		if (this.axieData.playableAt == 0L)
		{
			string arg = I2L.SafeGet(this.axieData.UnlockTime.ToString("MMMM"), this.axieData.UnlockTime.ToString("MMMM"), null);
			message = I2L.content_notice_lock_axie.Replace("{time}", string.Format("{0} {1:d yyyy}", arg, this.axieData.UnlockTime));
		}
		else
		{
			message = I2L.content_notice_lock_axie_playable_at.Replace("{time}", string.Format("{0:G}", this.axieData.UnlockTime));
		}
		UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, false, null, true);
	}

	// Token: 0x040000D3 RID: 211
	[SerializeField]
	private GameObject iconBlockchain;

	// Token: 0x040000D4 RID: 212
	[SerializeField]
	private GameObject iconLock;

	// Token: 0x040000D5 RID: 213
	private BaseAxieData axieData;
}
