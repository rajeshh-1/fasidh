using System;

namespace Axie
{
	// Token: 0x02000B65 RID: 2917
	public class CardFilterByPartType : DataFilterRule<CardInfo>
	{
		// Token: 0x06006B75 RID: 27509 RVA: 0x000E1A7F File Offset: 0x000DFC7F
		public override bool IsMatch(CardInfo item)
		{
			return item.partType == this.partType;
		}

		// Token: 0x04002B35 RID: 11061
		public PartType partType;
	}
}
