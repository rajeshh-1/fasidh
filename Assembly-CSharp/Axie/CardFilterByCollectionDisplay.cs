using System;

namespace Axie
{
	// Token: 0x02000B62 RID: 2914
	public class CardFilterByCollectionDisplay : DataFilterRule<CardInfo>
	{
		// Token: 0x06006B6B RID: 27499 RVA: 0x000E1920 File Offset: 0x000DFB20
		public override bool IsMatch(CardInfo item)
		{
			return item.collectionDisplay == this.collectionDisplay;
		}

		// Token: 0x04002B30 RID: 11056
		public bool collectionDisplay = true;
	}
}
