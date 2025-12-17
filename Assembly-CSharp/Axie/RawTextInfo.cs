using System;

namespace Axie
{
	// Token: 0x02000E4C RID: 3660
	public class RawTextInfo : IIdentifiable
	{
		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x0600794D RID: 31053 RVA: 0x0010DFC9 File Offset: 0x0010C1C9
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x040034BE RID: 13502
		public string id;

		// Token: 0x040034BF RID: 13503
		public string text;
	}
}
