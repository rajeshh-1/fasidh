using System;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x02001340 RID: 4928
	public class StatusInfo
	{
		// Token: 0x0400452F RID: 17711
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string status_code;

		// Token: 0x04004530 RID: 17712
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string status_type;
	}
}
