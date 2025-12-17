using System;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000020 RID: 32
	public class SampleBoneData : ISampleEntryData
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004010 File Offset: 0x00002210
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00004018 File Offset: 0x00002218
		public string name { get; set; }

		// Token: 0x04000077 RID: 119
		public string parent;

		// Token: 0x04000078 RID: 120
		public float? length;

		// Token: 0x04000079 RID: 121
		public string color;

		// Token: 0x0400007A RID: 122
		public float? x;

		// Token: 0x0400007B RID: 123
		public float? y;

		// Token: 0x0400007C RID: 124
		public float? rotation;

		// Token: 0x0400007D RID: 125
		public float scaleX = 1f;

		// Token: 0x0400007E RID: 126
		public float scaleY = 1f;

		// Token: 0x0400007F RID: 127
		public string transform;

		// Token: 0x04000080 RID: 128
		public bool? skin;
	}
}
