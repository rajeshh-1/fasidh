using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000008 RID: 8
	public class AxiePartStructure
	{
		// Token: 0x04000018 RID: 24
		public int stageCap;

		// Token: 0x04000019 RID: 25
		public int stage;

		// Token: 0x0400001A RID: 26
		public int reservation;

		// Token: 0x0400001B RID: 27
		public bool skinInheritAbility;

		// Token: 0x0400001C RID: 28
		public int skin;

		// Token: 0x0400001D RID: 29
		public List<AxiePartGroupStructure> groups = new List<AxiePartGroupStructure>();
	}
}
