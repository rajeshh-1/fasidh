using System;
using System.Collections.Generic;

namespace UIManagement
{
	// Token: 0x020001C7 RID: 455
	public class ViewDataList<T>
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0002099E File Offset: 0x0001EB9E
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x000209A6 File Offset: 0x0001EBA6
		public List<T> Value { get; private set; }

		// Token: 0x06000B87 RID: 2951 RVA: 0x000209AF File Offset: 0x0001EBAF
		public ViewDataList(List<T> value)
		{
			this.Value = value;
		}
	}
}
