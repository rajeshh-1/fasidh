using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E0C RID: 3596
	public class CraftingPityInfo
	{
		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x060078D5 RID: 30933 RVA: 0x0010D835 File Offset: 0x0010BA35
		[JsonIgnore]
		public Dictionary<Rarity, float> allRarity
		{
			get
			{
				return new Dictionary<Rarity, float>
				{
					{
						Rarity.Common,
						(float)this.common
					},
					{
						Rarity.Rare,
						(float)this.rare
					},
					{
						Rarity.Epic,
						(float)this.epic
					},
					{
						Rarity.Mystic,
						(float)this.mystic
					}
				};
			}
		}

		// Token: 0x040033DD RID: 13277
		public int pityId;

		// Token: 0x040033DE RID: 13278
		public int pityPointFrom;

		// Token: 0x040033DF RID: 13279
		public int pityPointTo;

		// Token: 0x040033E0 RID: 13280
		public int common;

		// Token: 0x040033E1 RID: 13281
		public int rare;

		// Token: 0x040033E2 RID: 13282
		public int epic;

		// Token: 0x040033E3 RID: 13283
		public int mystic;

		// Token: 0x040033E4 RID: 13284
		public Rarity expectedRarity;
	}
}
