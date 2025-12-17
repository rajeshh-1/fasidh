using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E4A RID: 3658
	public class PotionInfo : IIdentifiable
	{
		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x0600794A RID: 31050 RVA: 0x0010DFB9 File Offset: 0x0010C1B9
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x040034B7 RID: 13495
		public string id;

		// Token: 0x040034B8 RID: 13496
		public string gain;

		// Token: 0x040034B9 RID: 13497
		public int minValue;

		// Token: 0x040034BA RID: 13498
		public int maxValue;

		// Token: 0x040034BB RID: 13499
		public int capacity;

		// Token: 0x040034BC RID: 13500
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime expiresAt;

		// Token: 0x040034BD RID: 13501
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime unlockAt;
	}
}
