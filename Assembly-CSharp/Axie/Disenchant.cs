using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E58 RID: 3672
	public class Disenchant : IIdentifiable
	{
		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06007962 RID: 31074 RVA: 0x0010E12A File Offset: 0x0010C32A
		[JsonIgnore]
		public string Id
		{
			get
			{
				return string.Format("{0}_{1}", this.rarity, this.tier);
			}
		}

		// Token: 0x040034E8 RID: 13544
		public int tier;

		// Token: 0x040034E9 RID: 13545
		public string rarity;

		// Token: 0x040034EA RID: 13546
		public string result;
	}
}
