using System;
using Newtonsoft.Json;

namespace Axie.Sandbox
{
	// Token: 0x0200133F RID: 4927
	public class Duration
	{
		// Token: 0x0400452C RID: 17708
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string type;

		// Token: 0x0400452D RID: 17709
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? turns;

		// Token: 0x0400452E RID: 17710
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int? uses;
	}
}
