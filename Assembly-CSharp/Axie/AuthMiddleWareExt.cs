using System;
using Core;

namespace Axie
{
	// Token: 0x0200080B RID: 2059
	public static class AuthMiddleWareExt
	{
		// Token: 0x06005C3A RID: 23610 RVA: 0x000ACA68 File Offset: 0x000AAC68
		public static APIRequest AuthBearer(this APIRequest request)
		{
			request.SetExtra("APIAuthenType", APIAuthenType.BearerToken);
			return request;
		}
	}
}
