using System;

namespace Axie
{
	// Token: 0x02000801 RID: 2049
	public class ResponseMetadata
	{
		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06005C19 RID: 23577 RVA: 0x000AC422 File Offset: 0x000AA622
		public int Page
		{
			get
			{
				return this.offset / this.limit;
			}
		}

		// Token: 0x04001D1C RID: 7452
		public int limit;

		// Token: 0x04001D1D RID: 7453
		public int offset;

		// Token: 0x04001D1E RID: 7454
		public int total;

		// Token: 0x04001D1F RID: 7455
		public bool hasNext;
	}
}
