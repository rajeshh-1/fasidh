using System;

namespace Analytic
{
	// Token: 0x020001A3 RID: 419
	public class Error
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x0001EE6B File Offset: 0x0001D06B
		public static Error New(long errorCode, string errorMessage)
		{
			return new Error
			{
				code = (int)errorCode,
				message = errorMessage
			};
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0001EE81 File Offset: 0x0001D081
		public override string ToString()
		{
			return this.message;
		}

		// Token: 0x04000692 RID: 1682
		public int code;

		// Token: 0x04000693 RID: 1683
		public string message;
	}
}
