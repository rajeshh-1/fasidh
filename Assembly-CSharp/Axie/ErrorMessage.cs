using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000F17 RID: 3863
	public class ErrorMessage
	{
		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06007C30 RID: 31792 RVA: 0x0011589D File Offset: 0x00113A9D
		// (set) Token: 0x06007C31 RID: 31793 RVA: 0x001158A5 File Offset: 0x00113AA5
		public int errorCode { get; private set; }

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06007C32 RID: 31794 RVA: 0x001158AE File Offset: 0x00113AAE
		// (set) Token: 0x06007C33 RID: 31795 RVA: 0x001158B6 File Offset: 0x00113AB6
		public string errorMessage { get; private set; }

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06007C34 RID: 31796 RVA: 0x001158BF File Offset: 0x00113ABF
		// (set) Token: 0x06007C35 RID: 31797 RVA: 0x001158C7 File Offset: 0x00113AC7
		public string errorStatus { get; private set; }

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06007C36 RID: 31798 RVA: 0x001158D0 File Offset: 0x00113AD0
		// (set) Token: 0x06007C37 RID: 31799 RVA: 0x001158D8 File Offset: 0x00113AD8
		public bool isServerError { get; private set; }

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06007C38 RID: 31800 RVA: 0x001158E1 File Offset: 0x00113AE1
		// (set) Token: 0x06007C39 RID: 31801 RVA: 0x001158E9 File Offset: 0x00113AE9
		public object errorDetail { get; private set; }

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06007C3A RID: 31802 RVA: 0x001158F4 File Offset: 0x00113AF4
		public string errorMessage2L
		{
			get
			{
				if (ErrorMessage.listEdgeCases.Contains(this.errorStatus))
				{
					return this.errorMessage;
				}
				string text = I2L.SafeGet("Errors/error.status." + this.errorStatus, null, null);
				if (string.IsNullOrEmpty(text))
				{
					text = I2L.SafeGet(string.Format("Errors/error.code.{0}", this.errorCode), this.errorMessage, null);
				}
				return text;
			}
		}

		// Token: 0x06007C3B RID: 31803 RVA: 0x0011595D File Offset: 0x00113B5D
		public static ErrorMessage NewErrorMessage(int errorCode, string errorMessage, bool isServerError = false)
		{
			return new ErrorMessage
			{
				errorCode = errorCode,
				errorMessage = errorMessage,
				isServerError = isServerError
			};
		}

		// Token: 0x06007C3C RID: 31804 RVA: 0x00115979 File Offset: 0x00113B79
		public static ErrorMessage ServerErrorMessage(long errorCode, string errorMessage, string errorStatus = "", object errorDetail = null)
		{
			return new ErrorMessage
			{
				errorCode = (int)errorCode,
				errorMessage = errorMessage,
				errorStatus = errorStatus,
				errorDetail = errorDetail,
				isServerError = true
			};
		}

		// Token: 0x06007C3D RID: 31805 RVA: 0x001159A4 File Offset: 0x00113BA4
		public static ErrorMessage ClientErrorMessage(ClientErrorCode errorCode, string errorMessage)
		{
			return new ErrorMessage
			{
				errorCode = (int)errorCode,
				errorMessage = errorMessage,
				errorStatus = errorCode.ToString(),
				isServerError = false
			};
		}

		// Token: 0x06007C3E RID: 31806 RVA: 0x001159D3 File Offset: 0x00113BD3
		public override string ToString()
		{
			return this.errorMessage2L;
		}

		// Token: 0x06007C3F RID: 31807 RVA: 0x001159DB File Offset: 0x00113BDB
		public bool isUnauthorized()
		{
			return this.errorCode == 401 || this.errorCode / 1000 == 401;
		}

		// Token: 0x06007C40 RID: 31808 RVA: 0x001159FF File Offset: 0x00113BFF
		public bool isNotFound()
		{
			return this.errorCode == 404 || this.errorCode / 1000 == 404;
		}

		// Token: 0x0400372A RID: 14122
		private static List<string> listEdgeCases = new List<string>
		{
			"ERR_INVALID_REQUEST_ARGUMENT"
		};

		// Token: 0x0400372B RID: 14123
		public const string INVALID_BEARER_TOKEN = "ERR_INVALID_BEARER_TOKEN";

		// Token: 0x0400372C RID: 14124
		public const string ERR_EMAIL_IS_ALREADY_VERIFIED = "ERR_EMAIL_IS_ALREADY_VERIFIED";

		// Token: 0x0400372D RID: 14125
		public const string ERR_EMAIL_REGISTERED = "ERR_EMAIL_REGISTERED";

		// Token: 0x0400372E RID: 14126
		public const string ERR_REFRESH_TOKEN_EXPIRED = "ERR_REFRESH_TOKEN_EXPIRED";

		// Token: 0x0400372F RID: 14127
		public const string ERR_REFRESH_TOKEN_INVALID = "ERR_REFRESH_TOKEN_INVALID";

		// Token: 0x04003730 RID: 14128
		public const string ERR_INSUFFICIENT_BALANCE = "ERR_INSUFFICIENT_BALANCE";
	}
}
