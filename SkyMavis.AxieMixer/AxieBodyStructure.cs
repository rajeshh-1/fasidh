using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000009 RID: 9
	public class AxieBodyStructure
	{
		// Token: 0x0400001E RID: 30
		public CharacterClass @class;

		// Token: 0x0400001F RID: 31
		public List<int> body;

		// Token: 0x04000020 RID: 32
		public int bodySkin;

		// Token: 0x04000021 RID: 33
		public int contribution;

		// Token: 0x04000022 RID: 34
		public List<int> primaryColors = new List<int>();

		// Token: 0x04000023 RID: 35
		public List<int> secondaryColors = new List<int>();

		// Token: 0x04000024 RID: 36
		public Dictionary<AxiePartType, AxiePartStructure> parts;
	}
}
