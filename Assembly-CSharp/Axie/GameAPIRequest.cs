using System;
using Core;

namespace Axie
{
	// Token: 0x020007BF RID: 1983
	public class GameAPIRequest : APIRequest
	{
		// Token: 0x06005B70 RID: 23408 RVA: 0x000A8248 File Offset: 0x000A6448
		public GameAPIRequest(string url) : base(url)
		{
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x000A8251 File Offset: 0x000A6451
		public GameAPIRequest SetAuthType(APIAuthenType type)
		{
			this._authenType = type;
			return this;
		}

		// Token: 0x04001C18 RID: 7192
		private APIAuthenType _authenType;
	}
}
