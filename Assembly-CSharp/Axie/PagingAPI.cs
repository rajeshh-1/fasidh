using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000802 RID: 2050
	public class PagingAPI<T>
	{
		// Token: 0x04001D20 RID: 7456
		[JsonProperty("_items")]
		public List<T> items;

		// Token: 0x04001D21 RID: 7457
		[JsonProperty("_metadata")]
		public ResponseMetadata metadata;
	}
}
