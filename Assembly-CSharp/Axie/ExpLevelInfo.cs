using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E15 RID: 3605
	public class ExpLevelInfo : IIdentifiable, IItemPackRef
	{
		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x060078FB RID: 30971 RVA: 0x0010DAEC File Offset: 0x0010BCEC
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.level.ToString();
			}
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x060078FC RID: 30972 RVA: 0x0010DAF9 File Offset: 0x0010BCF9
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.reward;
			}
		}

		// Token: 0x040033EA RID: 13290
		public int exp;

		// Token: 0x040033EB RID: 13291
		public int level;

		// Token: 0x040033EC RID: 13292
		public string reward;

		// Token: 0x040033ED RID: 13293
		public bool enable;

		// Token: 0x040033EE RID: 13294
		public bool highlight;
	}
}
