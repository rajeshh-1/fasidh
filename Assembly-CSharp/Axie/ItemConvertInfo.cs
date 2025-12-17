using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E2D RID: 3629
	public class ItemConvertInfo : IItemRef, IIdentifiable
	{
		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x06007926 RID: 31014 RVA: 0x0010DE1F File Offset: 0x0010C01F
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.fromId;
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06007927 RID: 31015 RVA: 0x0010DE1F File Offset: 0x0010C01F
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.fromId;
			}
		}

		// Token: 0x0400343D RID: 13373
		public string fromId;

		// Token: 0x0400343E RID: 13374
		public string toPackId;

		// Token: 0x0400343F RID: 13375
		public int fromQuantity;
	}
}
