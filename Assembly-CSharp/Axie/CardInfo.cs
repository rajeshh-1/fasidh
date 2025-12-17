using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DEF RID: 3567
	public class CardInfo : BaseCardInfo, IIdentifiable
	{
		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x060078A6 RID: 30886 RVA: 0x0010D59D File Offset: 0x0010B79D
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.AbilityStageId;
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x060078A7 RID: 30887 RVA: 0x0010D5A5 File Offset: 0x0010B7A5
		[JsonIgnore]
		public string AbilityStageId
		{
			get
			{
				return string.Format("{0}-{1:D2}", this.abilityId, this.stage);
			}
		}

		// Token: 0x0400337C RID: 13180
		public int id;

		// Token: 0x0400337D RID: 13181
		public AxieClass partClass;

		// Token: 0x0400337E RID: 13182
		public int partValue;

		// Token: 0x0400337F RID: 13183
		public int energy;

		// Token: 0x04003380 RID: 13184
		public int stage;

		// Token: 0x04003381 RID: 13185
		public PartType partType;

		// Token: 0x04003382 RID: 13186
		public List<string> attributes = new List<string>();
	}
}
