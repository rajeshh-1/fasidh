using System;
using Core;

namespace Axie
{
	// Token: 0x020007BD RID: 1981
	public class APIResult<T>
	{
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06005B68 RID: 23400 RVA: 0x000A8041 File Offset: 0x000A6241
		public bool IsSuccess
		{
			get
			{
				return this.error == null;
			}
		}

		// Token: 0x04001C15 RID: 7189
		public APIRequest request;

		// Token: 0x04001C16 RID: 7190
		public RequestError error;

		// Token: 0x04001C17 RID: 7191
		public T parsedData;
	}
}
