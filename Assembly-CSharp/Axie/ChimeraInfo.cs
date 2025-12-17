using System;

namespace Axie
{
	// Token: 0x02000DF8 RID: 3576
	public class ChimeraInfo : IIdentifiable
	{
		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x060078B5 RID: 30901 RVA: 0x0010D693 File Offset: 0x0010B893
		public string Id
		{
			get
			{
				return this.chimeraId;
			}
		}

		// Token: 0x040033A1 RID: 13217
		public string chimeraId;

		// Token: 0x040033A2 RID: 13218
		public string asset;

		// Token: 0x040033A3 RID: 13219
		public string avatar;

		// Token: 0x040033A4 RID: 13220
		public float scale;

		// Token: 0x040033A5 RID: 13221
		public string hpBarOffset;

		// Token: 0x040033A6 RID: 13222
		public string passiveIcon;

		// Token: 0x040033A7 RID: 13223
		public string passiveDesc;
	}
}
