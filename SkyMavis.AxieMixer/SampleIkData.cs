using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000022 RID: 34
	public class SampleIkData : ISampleEntryData
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004050 File Offset: 0x00002250
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00004058 File Offset: 0x00002258
		public string name { get; set; }

		// Token: 0x04000087 RID: 135
		public List<string> bones = new List<string>();

		// Token: 0x04000088 RID: 136
		public string target;

		// Token: 0x04000089 RID: 137
		public int? order;
	}
}
