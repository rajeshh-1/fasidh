using System;

namespace UIManagement
{
	// Token: 0x020001C1 RID: 449
	public class DemoPopupData
	{
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x000208DE File Offset: 0x0001EADE
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x000208E6 File Offset: 0x0001EAE6
		public string Message { get; private set; }

		// Token: 0x06000B75 RID: 2933 RVA: 0x000208EF File Offset: 0x0001EAEF
		public DemoPopupData(string message)
		{
			this.Message = message;
		}
	}
}
