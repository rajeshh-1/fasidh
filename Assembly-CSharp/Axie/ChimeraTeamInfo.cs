using System;

namespace Axie
{
	// Token: 0x02000DFD RID: 3581
	public class ChimeraTeamInfo : IIdentifiable
	{
		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x060078BC RID: 30908 RVA: 0x0010D6C0 File Offset: 0x0010B8C0
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x040033B8 RID: 13240
		public int id;

		// Token: 0x040033B9 RID: 13241
		public string name;

		// Token: 0x040033BA RID: 13242
		public string members;

		// Token: 0x040033BB RID: 13243
		public string memberPositions;
	}
}
