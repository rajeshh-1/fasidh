using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E08 RID: 3592
	public class CraftingItemRecipeInfo : IItemRef, IItemPackRef
	{
		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x060078CD RID: 30925 RVA: 0x0010D7E4 File Offset: 0x0010B9E4
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x060078CE RID: 30926 RVA: 0x0010D7EC File Offset: 0x0010B9EC
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.materialRequired;
			}
		}

		// Token: 0x040033D6 RID: 13270
		public string itemId;

		// Token: 0x040033D7 RID: 13271
		public string materialRequired;

		// Token: 0x040033D8 RID: 13272
		public int craftingLevel;

		// Token: 0x040033D9 RID: 13273
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime unlockAt;
	}
}
