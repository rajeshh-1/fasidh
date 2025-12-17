using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E5F RID: 3679
	public class SeasonInfo : IIdentifiable
	{
		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06007972 RID: 31090 RVA: 0x0010E27E File Offset: 0x0010C47E
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x040034FF RID: 13567
		public int id;

		// Token: 0x04003500 RID: 13568
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime startDate;

		// Token: 0x04003501 RID: 13569
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endDate;

		// Token: 0x04003502 RID: 13570
		public int liName;

		// Token: 0x04003503 RID: 13571
		public int liShortName;

		// Token: 0x04003504 RID: 13572
		public int liDesc;
	}
}
