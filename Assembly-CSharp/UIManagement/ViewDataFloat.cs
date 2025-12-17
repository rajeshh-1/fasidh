using System;

namespace UIManagement
{
	// Token: 0x020001C4 RID: 452
	public class ViewDataFloat
	{
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0002093E File Offset: 0x0001EB3E
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00020946 File Offset: 0x0001EB46
		public float Value { get; private set; }

		// Token: 0x06000B7E RID: 2942 RVA: 0x0002094F File Offset: 0x0001EB4F
		public ViewDataFloat(float value)
		{
			this.Value = value;
		}
	}
}
