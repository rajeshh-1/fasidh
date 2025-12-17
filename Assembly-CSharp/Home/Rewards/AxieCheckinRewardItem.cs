using System;
using Axie;
using UnityEngine;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x0200013F RID: 319
	public class AxieCheckinRewardItem : RewardItemBase
	{
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00017B4F File Offset: 0x00015D4F
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00017B57 File Offset: 0x00015D57
		public GameAPIService.AxieCheckinData Data { get; set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00017B60 File Offset: 0x00015D60
		public override string Day
		{
			get
			{
				return this.Data.Date.ToString("MMM dd");
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00017B85 File Offset: 0x00015D85
		protected override void Reset()
		{
			base.Reset();
			this._fading.SafeActive(false);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00017B99 File Offset: 0x00015D99
		protected override void ShowItem()
		{
			base.ShowItem();
			if (base.CurrentState == DailyRewardState.UnClaimable)
			{
				this._fading.SafeActive(true);
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00017BB6 File Offset: 0x00015DB6
		protected override void ShowEmpty()
		{
			this._claimedBG.SafeActive(true);
			this._itemView.SafeActive(false);
			this._redAlert.SafeActive(false);
			this._txtDay.SafeText(this.Day);
		}

		// Token: 0x04000501 RID: 1281
		[SerializeField]
		protected Image _fading;
	}
}
