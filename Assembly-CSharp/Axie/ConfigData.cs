using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000948 RID: 2376
	public class ConfigData : Data
	{
		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06006283 RID: 25219 RVA: 0x000C1D88 File Offset: 0x000BFF88
		public bool IsOverride
		{
			get
			{
				return this._conditions.Count > 0;
			}
		}

		// Token: 0x06006284 RID: 25220 RVA: 0x000C1D98 File Offset: 0x000BFF98
		public bool IsValid()
		{
			if (this._conditions.Count == 0)
			{
				return true;
			}
			return !this._conditions.Any((IAppCondition condition) => !condition.IsValid());
		}

		// Token: 0x04002301 RID: 8961
		[JsonProperty("conditions")]
		private List<IAppCondition> _conditions = new List<IAppCondition>();
	}
}
