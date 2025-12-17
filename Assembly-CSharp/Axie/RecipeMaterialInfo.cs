using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E50 RID: 3664
	public class RecipeMaterialInfo : IIdentifiable
	{
		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06007954 RID: 31060 RVA: 0x0010E081 File Offset: 0x0010C281
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x040034CB RID: 13515
		public string id;

		// Token: 0x040034CC RID: 13516
		public int craftingLevel;

		// Token: 0x040034CD RID: 13517
		public string materialRequired;

		// Token: 0x040034CE RID: 13518
		public string image;

		// Token: 0x040034CF RID: 13519
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime unlockAt;

		// Token: 0x040034D0 RID: 13520
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime startTime;

		// Token: 0x040034D1 RID: 13521
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endTime;

		// Token: 0x040034D2 RID: 13522
		public int liName;

		// Token: 0x040034D3 RID: 13523
		public int liDesc;

		// Token: 0x040034D4 RID: 13524
		public int group;

		// Token: 0x040034D5 RID: 13525
		[CSVIgnore]
		public List<string> allowedUtilityItems;
	}
}
