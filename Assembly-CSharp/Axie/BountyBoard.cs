using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000983 RID: 2435
	public class BountyBoard
	{
		// Token: 0x040024A7 RID: 9383
		public string url;

		// Token: 0x040024A8 RID: 9384
		public bool enable;

		// Token: 0x040024A9 RID: 9385
		public bool enableNoti;

		// Token: 0x040024AA RID: 9386
		public DateTime baseTime;

		// Token: 0x040024AB RID: 9387
		public int repeatTime = 604800;

		// Token: 0x040024AC RID: 9388
		public List<BountyBoard.Content> contents = new List<BountyBoard.Content>();

		// Token: 0x02000984 RID: 2436
		public class Content
		{
			// Token: 0x040024AD RID: 9389
			public string image;

			// Token: 0x040024AE RID: 9390
			public float imageScale = 1f;

			// Token: 0x040024AF RID: 9391
			public string text;
		}
	}
}
