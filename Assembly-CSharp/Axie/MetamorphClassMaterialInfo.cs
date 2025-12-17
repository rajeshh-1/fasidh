using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E3B RID: 3643
	public class MetamorphClassMaterialInfo : IIdentifiable, IItemRef
	{
		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06007935 RID: 31029 RVA: 0x0010DEC9 File Offset: 0x0010C0C9
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.@class.ToString();
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x06007936 RID: 31030 RVA: 0x0010DEDC File Offset: 0x0010C0DC
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.materialId;
			}
		}

		// Token: 0x04003484 RID: 13444
		public AxieClass @class;

		// Token: 0x04003485 RID: 13445
		public string materialId;
	}
}
