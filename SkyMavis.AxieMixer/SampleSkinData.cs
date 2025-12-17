using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000023 RID: 35
	public class SampleSkinData : ISampleEntryData
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00004074 File Offset: 0x00002274
		// (set) Token: 0x0600006A RID: 106 RVA: 0x0000407C File Offset: 0x0000227C
		public string name { get; set; }

		// Token: 0x0400008B RID: 139
		public Dictionary<string, Dictionary<string, SampleSkinAttachmentData>> attachments;
	}
}
