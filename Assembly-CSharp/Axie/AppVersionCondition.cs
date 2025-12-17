using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000943 RID: 2371
	public class AppVersionCondition : IAppCondition
	{
		// Token: 0x06006279 RID: 25209 RVA: 0x000C1BF0 File Offset: 0x000BFDF0
		public bool IsValid()
		{
			Version version = new Version(Application.version);
			Version value = new Version(this.version);
			int item = version.CompareTo(value);
			return this.comparisons.Contains(item);
		}

		// Token: 0x040022F9 RID: 8953
		[JsonProperty]
		private string version;

		// Token: 0x040022FA RID: 8954
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		private List<int> comparisons = new List<int>
		{
			0,
			1
		};
	}
}
