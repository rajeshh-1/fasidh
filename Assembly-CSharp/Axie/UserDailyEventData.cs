using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000BB3 RID: 2995
	public class UserDailyEventData
	{
		// Token: 0x04002BFA RID: 11258
		public string eventId;

		// Token: 0x04002BFB RID: 11259
		[JsonProperty("_items")]
		public List<UserDailyEventDetail> items;
	}
}
