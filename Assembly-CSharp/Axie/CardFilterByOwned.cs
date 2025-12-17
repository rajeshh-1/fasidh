using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B66 RID: 2918
	public class CardFilterByOwned : DataFilterRule<CardInfo>
	{
		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06006B77 RID: 27511 RVA: 0x000D93CF File Offset: 0x000D75CF
		public override int Priority
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06006B78 RID: 27512 RVA: 0x000E1A90 File Offset: 0x000DFC90
		public override bool IsMatch(CardInfo item)
		{
			int partType = (int)item.partType;
			foreach (AxieData axieData in GameServerAPI.AxiesData.Items)
			{
				if (this.allowAxieTypes.Contains(axieData.axieType))
				{
					Part part = axieData.parts[partType];
					if (part.value == item.partValue && part.stage == item.stage && part.@class == item.partClass)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04002B36 RID: 11062
		public List<AxieType> allowAxieTypes = new List<AxieType>
		{
			AxieType.starter,
			AxieType.ronin
		};
	}
}
