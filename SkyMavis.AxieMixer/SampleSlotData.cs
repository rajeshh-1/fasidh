using System;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000021 RID: 33
	public class SampleSlotData : ISampleEntryData
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000403F File Offset: 0x0000223F
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00004047 File Offset: 0x00002247
		public string name { get; set; }

		// Token: 0x04000082 RID: 130
		public string bone;

		// Token: 0x04000083 RID: 131
		public string color;

		// Token: 0x04000084 RID: 132
		public string attachment;

		// Token: 0x04000085 RID: 133
		public string blendMode;
	}
}
