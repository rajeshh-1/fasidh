using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E72 RID: 3698
	public class StickerInfo : IIdentifiable, IItemRef
	{
		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x06007997 RID: 31127 RVA: 0x0010E454 File Offset: 0x0010C654
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x06007998 RID: 31128 RVA: 0x0010E454 File Offset: 0x0010C654
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003544 RID: 13636
		[CSVHeader("item_id")]
		public string id;

		// Token: 0x04003545 RID: 13637
		public string image;

		// Token: 0x04003546 RID: 13638
		public bool unlocked;

		// Token: 0x04003547 RID: 13639
		public string prefab;
	}
}
