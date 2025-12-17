using System;

namespace Axie
{
	// Token: 0x02000B67 RID: 2919
	public class CardFilterByType : DataFilterRule<CardInfo>
	{
		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06006B7A RID: 27514 RVA: 0x000D93CF File Offset: 0x000D75CF
		public override int Priority
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06006B7B RID: 27515 RVA: 0x000E1B58 File Offset: 0x000DFD58
		public override bool IsMatch(CardInfo item)
		{
			return (this.isNft && this.isStarter) || ((this.isNft || item.partValue % 2 != 0) && (this.isStarter || (item.partValue % 2 != 1 && item.stage != 0)));
		}

		// Token: 0x04002B37 RID: 11063
		public bool isNft = true;

		// Token: 0x04002B38 RID: 11064
		public bool isStarter = true;
	}
}
