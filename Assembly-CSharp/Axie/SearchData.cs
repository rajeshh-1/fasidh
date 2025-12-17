using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000BC0 RID: 3008
	public class SearchData : ResponseData
	{
		// Token: 0x04002C2A RID: 11306
		[JsonProperty("_items")]
		public List<IProfileData> items = new List<IProfileData>();
	}
}
