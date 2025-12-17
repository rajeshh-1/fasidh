using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000026 RID: 38
	public class SampleSkeletonData
	{
		// Token: 0x0400009B RID: 155
		public string name;

		// Token: 0x0400009C RID: 156
		public List<SampleBoneData> bones = new List<SampleBoneData>();

		// Token: 0x0400009D RID: 157
		public List<SampleSlotData> slots = new List<SampleSlotData>();

		// Token: 0x0400009E RID: 158
		public List<SampleSkinData> skins = new List<SampleSkinData>();

		// Token: 0x0400009F RID: 159
		public Dictionary<string, Dictionary<string, SampleEventValueData>> events = new Dictionary<string, Dictionary<string, SampleEventValueData>>();

		// Token: 0x040000A0 RID: 160
		public Dictionary<string, string> keyAnimations = new Dictionary<string, string>();

		// Token: 0x040000A1 RID: 161
		public List<SampleIkData> ik = new List<SampleIkData>();
	}
}
