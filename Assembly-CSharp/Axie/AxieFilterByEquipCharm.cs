using System;
using System.Collections.Generic;
using Core;

namespace Axie
{
	// Token: 0x02000AFB RID: 2811
	public class AxieFilterByEquipCharm : DataFilterRule<AxieData>
	{
		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x060068DD RID: 26845 RVA: 0x000D9610 File Offset: 0x000D7810
		public override int Priority
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x060068DE RID: 26846 RVA: 0x000D9614 File Offset: 0x000D7814
		public override bool IsMatch(AxieData axieData)
		{
			if (this.charmInfo == null)
			{
				return true;
			}
			CardInfos cardInfos = Locator<DataSystem>.Instance.Get<CardInfos>(null);
			foreach (Part part in axieData.GetParts())
			{
				CardInfo cardInfo = cardInfos.Get(part.abilityStageId);
				if (this.IsMatchClass(cardInfo, this.charmInfo) && this.IsMatchTag(cardInfo, this.charmInfo) && this.HasEnoughPotentialPoints(axieData, part, this.charmInfo))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060068DF RID: 26847 RVA: 0x000D96BC File Offset: 0x000D78BC
		public bool IsMatchClass(CardInfo cardInfo, CharmInfo charmInfo)
		{
			return charmInfo.@class == AxieClass.None || cardInfo.partClass == charmInfo.@class;
		}

		// Token: 0x060068E0 RID: 26848 RVA: 0x000D96D8 File Offset: 0x000D78D8
		public bool IsMatchTag(CardInfo cardInfo, CharmInfo charmInfo)
		{
			if (charmInfo.tags.Count == 0 || cardInfo.tags.Count == 0)
			{
				return true;
			}
			foreach (string item in charmInfo.tags)
			{
				if (cardInfo.tags.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060068E1 RID: 26849 RVA: 0x000D9758 File Offset: 0x000D7958
		public bool HasEnoughPotentialPoints(AxieData axieData, Part part, CharmInfo charmInfo)
		{
			return ((charmInfo.@class == AxieClass.None) ? InventoryView.GetTotalRemainPotentialPoint(axieData, null) : InventoryView.GetRemainPartPotentialPoint(axieData, part, null)) >= charmInfo.potentialPoint;
		}

		// Token: 0x040029C3 RID: 10691
		private Dictionary<AxieData, int> _cachedPP = new Dictionary<AxieData, int>();

		// Token: 0x040029C4 RID: 10692
		public CharmInfo charmInfo;
	}
}
