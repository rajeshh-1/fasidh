using System;
using System.Collections.Generic;
using Axie;

namespace Home.Rewards
{
	// Token: 0x02000171 RID: 369
	public class DailyLoginRewardItem : RewardItemBase
	{
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0001B6AE File Offset: 0x000198AE
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0001B6B6 File Offset: 0x000198B6
		public DailyEventDataDetail DataDetail { get; set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001B6BF File Offset: 0x000198BF
		public override string Day
		{
			get
			{
				return I2L.day_x.Replace("{x}", this.DataDetail.day.ToString());
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0001B6E0 File Offset: 0x000198E0
		public override List<UserItem> Items
		{
			get
			{
				return this.DataDetail.items;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0001B6ED File Offset: 0x000198ED
		public override UserItem RedemptionItem
		{
			get
			{
				return this.DataDetail.redemptionItems[0];
			}
		}
	}
}
