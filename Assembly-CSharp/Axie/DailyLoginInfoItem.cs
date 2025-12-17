using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000BB6 RID: 2998
	public class DailyLoginInfoItem
	{
		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06006CD3 RID: 27859 RVA: 0x000E5F39 File Offset: 0x000E4139
		[JsonIgnore]
		public string title2L
		{
			get
			{
				return I2L.SafeGet("title_event_" + this.eventID, null, null);
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06006CD4 RID: 27860 RVA: 0x000E5F52 File Offset: 0x000E4152
		[JsonIgnore]
		public string description2L
		{
			get
			{
				return I2L.SafeGet("description_event_" + this.eventID, null, null);
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06006CD5 RID: 27861 RVA: 0x000E5F6B File Offset: 0x000E416B
		[JsonIgnore]
		public string titleBanner2L
		{
			get
			{
				return I2L.SafeGet("title_banner_event_" + this.eventID, null, null);
			}
		}

		// Token: 0x04002BFF RID: 11263
		public string eventID;

		// Token: 0x04002C00 RID: 11264
		public long eventFrom;

		// Token: 0x04002C01 RID: 11265
		public long eventTo;

		// Token: 0x04002C02 RID: 11266
		public DailyLoginInfoAsset eventImage;

		// Token: 0x04002C03 RID: 11267
		public string requiredItem;

		// Token: 0x04002C04 RID: 11268
		public List<DailyEventDataDetail> items;
	}
}
