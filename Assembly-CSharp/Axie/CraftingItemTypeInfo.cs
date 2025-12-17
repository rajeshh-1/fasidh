using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E0A RID: 3594
	public class CraftingItemTypeInfo : IIdentifiable
	{
		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x060078D1 RID: 30929 RVA: 0x0010D7FC File Offset: 0x0010B9FC
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x060078D2 RID: 30930 RVA: 0x0010D804 File Offset: 0x0010BA04
		[JsonIgnore]
		public Dictionary<string, float> all
		{
			get
			{
				return new Dictionary<string, float>
				{
					{
						"Rune",
						this.rune
					},
					{
						"Charm",
						this.charm
					}
				};
			}
		}

		// Token: 0x040033DA RID: 13274
		public string id;

		// Token: 0x040033DB RID: 13275
		public float rune;

		// Token: 0x040033DC RID: 13276
		public float charm;
	}
}
