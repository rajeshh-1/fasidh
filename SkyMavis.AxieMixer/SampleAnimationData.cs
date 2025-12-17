using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x0200001B RID: 27
	public class SampleAnimationData
	{
		// Token: 0x04000059 RID: 89
		public Dictionary<string, SampleAnimationSlotData> slots;

		// Token: 0x0400005A RID: 90
		public Dictionary<string, SampleAnimationBoneData> bones;

		// Token: 0x0400005B RID: 91
		public List<SampleAnimationDrawOrderData> drawOrder;

		// Token: 0x0400005C RID: 92
		public List<SampleAnimationEventData> events;
	}
}
