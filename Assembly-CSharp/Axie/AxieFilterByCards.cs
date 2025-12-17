using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AF6 RID: 2806
	public class AxieFilterByCards : DataFilterRule<AxieData>
	{
		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x060068CB RID: 26827 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override int Priority
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060068CC RID: 26828 RVA: 0x000D92D4 File Offset: 0x000D74D4
		public override bool IsMatch(AxieData item)
		{
			if (this.cardInfos.Count == 0)
			{
				return true;
			}
			foreach (CardInfo info in this.cardInfos)
			{
				foreach (Part part in item.GetParts())
				{
					if (info.IsEqual(part))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040029BB RID: 10683
		public List<CardInfo> cardInfos = new List<CardInfo>();
	}
}
