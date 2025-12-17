using System;
using System.ComponentModel;

namespace Axie
{
	// Token: 0x02000DF1 RID: 3569
	public class CardVisualReplacementInfo
	{
		// Token: 0x04003383 RID: 13187
		[DefaultValue(-1)]
		public int cardId = -1;

		// Token: 0x04003384 RID: 13188
		public string axieType;

		// Token: 0x04003385 RID: 13189
		public string abilityId;

		// Token: 0x04003386 RID: 13190
		[DefaultValue(-1)]
		public int skin = -1;

		// Token: 0x04003387 RID: 13191
		[DefaultValue(-1)]
		public int stage = -1;

		// Token: 0x04003388 RID: 13192
		public string overrideCardImage;

		// Token: 0x04003389 RID: 13193
		public string overrideNameKey;

		// Token: 0x0400338A RID: 13194
		public string overrideDescKey;

		// Token: 0x02000DF2 RID: 3570
		public class Condition
		{
			// Token: 0x060078AC RID: 30892 RVA: 0x0010D625 File Offset: 0x0010B825
			public Condition(CardInfo cardInfo, string axieType, int skin)
			{
				this.cardInfo = cardInfo;
				this.axieType = axieType;
				this.skin = skin;
			}

			// Token: 0x0400338B RID: 13195
			public readonly CardInfo cardInfo;

			// Token: 0x0400338C RID: 13196
			public readonly string axieType;

			// Token: 0x0400338D RID: 13197
			public readonly int skin;
		}
	}
}
