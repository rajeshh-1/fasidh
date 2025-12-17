using System;
using System.Collections.Generic;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000990 RID: 2448
	[Serializable]
	public class CharmFilterParams
	{
		// Token: 0x060062ED RID: 25325 RVA: 0x000C4430 File Offset: 0x000C2630
		public bool IsMatched(CharmInfo charmInfo)
		{
			bool flag = UnitySingleton<UserItemService>.instance.IsOwned(charmInfo.itemId);
			return (this.selectRarities.IsNullOrEmpty<string>() || this.selectRarities.IndexOf(charmInfo.Item().rarity.ToString()) >= 0) && (this.isOwned || !flag) && (this.isUnowned || flag) && (this.isNft || !charmInfo.Item().isNft) && (this.isNonNft || charmInfo.Item().isNft) && (this.isCraftable || !charmInfo.craftable) && (this.isUncraftable || charmInfo.craftable) && (this.isDisenchantable || !charmInfo.disenchantable) && (this.isDisenchantable || charmInfo.disenchantable);
		}

		// Token: 0x060062EE RID: 25326 RVA: 0x000C4514 File Offset: 0x000C2714
		public int GetTotalFiltersApply()
		{
			int num = 0;
			if (!this.selectRarities.IsNullOrEmpty<string>())
			{
				num++;
			}
			if (!this.isOwned || !this.isUnowned)
			{
				num++;
			}
			if (!this.isNft || !this.isNonNft)
			{
				num++;
			}
			if (!this.isCraftable || !this.isUncraftable)
			{
				num++;
			}
			return num;
		}

		// Token: 0x040024ED RID: 9453
		public List<string> selectRarities = new List<string>();

		// Token: 0x040024EE RID: 9454
		public bool isOwned = true;

		// Token: 0x040024EF RID: 9455
		public bool isUnowned = true;

		// Token: 0x040024F0 RID: 9456
		public bool isNft = true;

		// Token: 0x040024F1 RID: 9457
		public bool isNonNft = true;

		// Token: 0x040024F2 RID: 9458
		public bool isCraftable = true;

		// Token: 0x040024F3 RID: 9459
		public bool isUncraftable = true;

		// Token: 0x040024F4 RID: 9460
		public bool isDisenchantable = true;
	}
}
