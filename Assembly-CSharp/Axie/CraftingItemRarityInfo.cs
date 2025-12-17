using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E06 RID: 3590
	public class CraftingItemRarityInfo : IIdentifiable
	{
		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x060078C9 RID: 30921 RVA: 0x0010D799 File Offset: 0x0010B999
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x060078CA RID: 30922 RVA: 0x0010D7A1 File Offset: 0x0010B9A1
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

		// Token: 0x040033D1 RID: 13265
		public string id;

		// Token: 0x040033D2 RID: 13266
		public float common;

		// Token: 0x040033D3 RID: 13267
		public float rare;

		// Token: 0x040033D4 RID: 13268
		public float epic;

		// Token: 0x040033D5 RID: 13269
		public float mystic;
	}
}
