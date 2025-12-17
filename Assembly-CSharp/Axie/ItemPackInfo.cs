using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E36 RID: 3638
	public class ItemPackInfo : IIdentifiable
	{
		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x0600792F RID: 31023 RVA: 0x0010DE7B File Offset: 0x0010C07B
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003473 RID: 13427
		public string id;

		// Token: 0x04003474 RID: 13428
		public PackType packType;

		// Token: 0x04003475 RID: 13429
		public string image;

		// Token: 0x04003476 RID: 13430
		public List<ItemPackEntry> entries = new List<ItemPackEntry>();
	}
}
