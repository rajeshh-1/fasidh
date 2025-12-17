using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E54 RID: 3668
	public class RecipeTypeInfo : IIdentifiable
	{
		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x0600795B RID: 31067 RVA: 0x0010E0DC File Offset: 0x0010C2DC
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x0600795C RID: 31068 RVA: 0x0010E0E4 File Offset: 0x0010C2E4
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

		// Token: 0x040034DC RID: 13532
		public string id;

		// Token: 0x040034DD RID: 13533
		public float rune;

		// Token: 0x040034DE RID: 13534
		public float charm;
	}
}
