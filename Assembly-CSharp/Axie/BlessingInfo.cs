using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DE5 RID: 3557
	public class BlessingInfo : IIdentifiable, IBlessingRef
	{
		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x0600789A RID: 30874 RVA: 0x0010D54B File Offset: 0x0010B74B
		public string idc
		{
			get
			{
				return this.blessingId;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x0600789B RID: 30875 RVA: 0x0010D54B File Offset: 0x0010B74B
		[JsonIgnore]
		public string BlessingId
		{
			get
			{
				return this.blessingId;
			}
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x0600789C RID: 30876 RVA: 0x0010D54B File Offset: 0x0010B74B
		public string Id
		{
			get
			{
				return this.blessingId;
			}
		}

		// Token: 0x04003350 RID: 13136
		[JsonProperty("blessingID")]
		public string blessingId;

		// Token: 0x04003351 RID: 13137
		public List<BlessingStack> stacks = new List<BlessingStack>();

		// Token: 0x04003352 RID: 13138
		public BlessingMetadata metadata;

		// Token: 0x04003353 RID: 13139
		public long startDate;

		// Token: 0x04003354 RID: 13140
		public long endDate = long.MaxValue;
	}
}
