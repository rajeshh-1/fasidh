using System;

namespace UIManagement
{
	// Token: 0x020001C5 RID: 453
	public class ViewDataInt
	{
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0002095E File Offset: 0x0001EB5E
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00020966 File Offset: 0x0001EB66
		public int Value { get; private set; }

		// Token: 0x06000B81 RID: 2945 RVA: 0x0002096F File Offset: 0x0001EB6F
		public ViewDataInt(int value)
		{
			this.Value = value;
		}
	}
}
