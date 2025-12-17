using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E7A RID: 3706
	public class ToolCardInfo : CardInfo, IIdentifiable
	{
		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x060079A3 RID: 31139 RVA: 0x0010E48C File Offset: 0x0010C68C
		[JsonIgnore]
		public new string Id
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x04003558 RID: 13656
		public string code;
	}
}
