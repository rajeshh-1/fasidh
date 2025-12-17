using System;
using System.Collections.Generic;

namespace UIManagement
{
	// Token: 0x020001C8 RID: 456
	public class ViewDataDict<T1, T2>
	{
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x000209BE File Offset: 0x0001EBBE
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x000209C6 File Offset: 0x0001EBC6
		public Dictionary<T1, T2> Value { get; private set; }

		// Token: 0x06000B8A RID: 2954 RVA: 0x000209CF File Offset: 0x0001EBCF
		public ViewDataDict(Dictionary<T1, T2> value)
		{
			this.Value = value;
		}
	}
}
