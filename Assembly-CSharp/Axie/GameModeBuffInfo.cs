using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E1B RID: 3611
	public class GameModeBuffInfo : IIdentifiable
	{
		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x0600790F RID: 30991 RVA: 0x0010DD8B File Offset: 0x0010BF8B
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.gameMode;
			}
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x06007910 RID: 30992 RVA: 0x0010DD93 File Offset: 0x0010BF93
		[JsonIgnore]
		public bool AllowReroll
		{
			get
			{
				return this.allowReroll == 1;
			}
		}

		// Token: 0x04003406 RID: 13318
		public string gameMode;

		// Token: 0x04003407 RID: 13319
		public int chooseBuffTime;

		// Token: 0x04003408 RID: 13320
		public int allowReroll;

		// Token: 0x04003409 RID: 13321
		public string rerollItemId;

		// Token: 0x0400340A RID: 13322
		public int rerollItemQuantity;

		// Token: 0x0400340B RID: 13323
		public int maxRerollTime;
	}
}
