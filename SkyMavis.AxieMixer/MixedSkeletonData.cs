using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000028 RID: 40
	public class MixedSkeletonData
	{
		// Token: 0x040000A9 RID: 169
		public string name;

		// Token: 0x040000AA RID: 170
		public List<SampleBoneData> bones = new List<SampleBoneData>();

		// Token: 0x040000AB RID: 171
		public List<MixedSlotData> slots = new List<MixedSlotData>();

		// Token: 0x040000AC RID: 172
		public List<SampleSkinData> skins = new List<SampleSkinData>();

		// Token: 0x040000AD RID: 173
		public List<SampleIkData> ik = new List<SampleIkData>();

		// Token: 0x040000AE RID: 174
		public Dictionary<string, Dictionary<string, SampleEventValueData>> events = new Dictionary<string, Dictionary<string, SampleEventValueData>>();

		// Token: 0x040000AF RID: 175
		public Dictionary<string, SampleAnimationData> animations;
	}
}
