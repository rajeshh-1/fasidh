using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E52 RID: 3666
	public class RecipeRarityInfo : IIdentifiable
	{
		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x06007957 RID: 31063 RVA: 0x0010E091 File Offset: 0x0010C291
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06007958 RID: 31064 RVA: 0x0010E099 File Offset: 0x0010C299
		[JsonIgnore]
		public Dictionary<Rarity, float> allRarity
		{
			get
			{
				return new Dictionary<Rarity, float>
				{
					{
						Rarity.Common,
						this.common
					},
					{
						Rarity.Rare,
						this.rare
					},
					{
						Rarity.Epic,
						this.epic
					},
					{
						Rarity.Mystic,
						this.mystic
					}
				};
			}
		}

		// Token: 0x040034D6 RID: 13526
		public string id;

		// Token: 0x040034D7 RID: 13527
		public float common;

		// Token: 0x040034D8 RID: 13528
		public float rare;

		// Token: 0x040034D9 RID: 13529
		public float epic;

		// Token: 0x040034DA RID: 13530
		public float mystic;

		// Token: 0x040034DB RID: 13531
		public int pityId;
	}
}
