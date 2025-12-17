using System;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020007BC RID: 1980
	public class RequestError
	{
		// Token: 0x06005B65 RID: 23397 RVA: 0x000A7FF4 File Offset: 0x000A61F4
		public string LDesc()
		{
			string result;
			if (Locator<L10NSystem>.Instance.TryGetText("Errors/error.status." + this.status, out result))
			{
				return result;
			}
			return this.message;
		}

		// Token: 0x06005B66 RID: 23398 RVA: 0x000A8027 File Offset: 0x000A6227
		public ErrorMessage ToErrorMessage()
		{
			return ErrorMessage.ServerErrorMessage(this.responseCode, this.message, this.status, null);
		}

		// Token: 0x04001C12 RID: 7186
		public long responseCode;

		// Token: 0x04001C13 RID: 7187
		[JsonProperty("_errorMessage")]
		public string message;

		// Token: 0x04001C14 RID: 7188
		[JsonProperty("_errorStatus")]
		public string status;
	}
}
