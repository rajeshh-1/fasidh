using System;

namespace UIManagement
{
	// Token: 0x020001C3 RID: 451
	public class ViewDataString
	{
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0002091E File Offset: 0x0001EB1E
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00020926 File Offset: 0x0001EB26
		public string Value { get; private set; }

		// Token: 0x06000B7B RID: 2939 RVA: 0x0002092F File Offset: 0x0001EB2F
		public ViewDataString(string value)
		{
			this.Value = value;
		}
	}
}
