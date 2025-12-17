using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E02 RID: 3586
	public class CraftingExpLevelInfo : IIdentifiable
	{
		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x060078C2 RID: 30914 RVA: 0x0010D6DD File Offset: 0x0010B8DD
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.craftingLevel.ToString();
			}
		}

		// Token: 0x040033C3 RID: 13251
		public int craftingExp;

		// Token: 0x040033C4 RID: 13252
		public int craftingLevel;

		// Token: 0x040033C5 RID: 13253
		public string reward;
	}
}
