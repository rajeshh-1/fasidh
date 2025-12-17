using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DE7 RID: 3559
	public class BorderInfo : IItemRef, IIdentifiable
	{
		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x0600789F RID: 30879 RVA: 0x0010D57D File Offset: 0x0010B77D
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x060078A0 RID: 30880 RVA: 0x0010D57D File Offset: 0x0010B77D
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x04003355 RID: 13141
		public string itemId;

		// Token: 0x04003356 RID: 13142
		public string image;

		// Token: 0x04003357 RID: 13143
		public bool unlocked;
	}
}
