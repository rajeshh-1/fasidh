using System;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000027 RID: 39
	public class MixedSlotData : ISampleEntryData
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000041A1 File Offset: 0x000023A1
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000041A9 File Offset: 0x000023A9
		public string name { get; set; }

		// Token: 0x06000073 RID: 115 RVA: 0x000041B4 File Offset: 0x000023B4
		public static MixedSlotData FromSample(SampleSlotData sample)
		{
			return new MixedSlotData
			{
				name = sample.name,
				bone = sample.bone,
				color = sample.color,
				attachment = sample.attachment,
				blendMode = sample.blendMode,
				colorVariant = 0
			};
		}

		// Token: 0x040000A3 RID: 163
		public string bone;

		// Token: 0x040000A4 RID: 164
		public string color;

		// Token: 0x040000A5 RID: 165
		public string attachment;

		// Token: 0x040000A6 RID: 166
		public string blendMode;

		// Token: 0x040000A7 RID: 167
		public byte colorVariant;

		// Token: 0x040000A8 RID: 168
		public byte colorShift;
	}
}
