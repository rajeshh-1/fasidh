using System;

namespace Axie
{
	// Token: 0x02000B64 RID: 2916
	public class CardFilterByParams : DataFilterRule<CardInfo>
	{
		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06006B72 RID: 27506 RVA: 0x000E1A5F File Offset: 0x000DFC5F
		public override int Priority
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x06006B73 RID: 27507 RVA: 0x000E1A63 File Offset: 0x000DFC63
		public override bool IsMatch(CardInfo item)
		{
			AbilityCardFilterParams abilityCardFilterParams = this.param;
			return abilityCardFilterParams == null || abilityCardFilterParams.IsMatched(item);
		}

		// Token: 0x04002B34 RID: 11060
		public AbilityCardFilterParams param;
	}
}
