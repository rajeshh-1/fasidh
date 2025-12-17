using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E7E RID: 3710
	public class TutorialInfo : IIdentifiable, IItemRef, IItemPackRef
	{
		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x060079A9 RID: 31145 RVA: 0x0010E4B4 File Offset: 0x0010C6B4
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x060079AA RID: 31146 RVA: 0x0010E4BC File Offset: 0x0010C6BC
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x060079AB RID: 31147 RVA: 0x0010E4C4 File Offset: 0x0010C6C4
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.reward;
			}
		}

		// Token: 0x0400355A RID: 13658
		public string id;

		// Token: 0x0400355B RID: 13659
		public string itemId;

		// Token: 0x0400355C RID: 13660
		public string reward;
	}
}
