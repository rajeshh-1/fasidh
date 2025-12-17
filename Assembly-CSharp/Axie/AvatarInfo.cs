using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DD6 RID: 3542
	public class AvatarInfo : IItemRef, IIdentifiable
	{
		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x0600787F RID: 30847 RVA: 0x0010D40A File Offset: 0x0010B60A
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06007880 RID: 30848 RVA: 0x0010D40A File Offset: 0x0010B60A
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x04003322 RID: 13090
		public string itemId;

		// Token: 0x04003323 RID: 13091
		public string image;

		// Token: 0x04003324 RID: 13092
		public bool unlocked;
	}
}
