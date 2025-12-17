using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F2D RID: 3885
	[Serializable]
	public class ResponseData
	{
		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06007CBF RID: 31935 RVA: 0x001163C4 File Offset: 0x001145C4
		[JsonIgnore]
		public int? error
		{
			get
			{
				int? result = this.error1;
				if (result == null)
				{
					return this.error2;
				}
				return result;
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06007CC0 RID: 31936 RVA: 0x001163E9 File Offset: 0x001145E9
		[JsonIgnore]
		public string errorStatus
		{
			get
			{
				string result;
				if ((result = this.errorStatus1) == null)
				{
					result = (this.errorStatus2 ?? this.errorStatus3);
				}
				return result;
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x06007CC1 RID: 31937 RVA: 0x00116405 File Offset: 0x00114605
		[JsonIgnore]
		public string errorMessage
		{
			get
			{
				string result;
				if ((result = this.errorMessage1) == null)
				{
					result = (this.errorMessage2 ?? this.errorMessage3);
				}
				return result;
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x06007CC2 RID: 31938 RVA: 0x00116421 File Offset: 0x00114621
		[JsonIgnore]
		public object errorDetail
		{
			get
			{
				object result;
				if ((result = this.errorDetail1) == null)
				{
					result = (this.errorDetail2 ?? this.errorDetail3);
				}
				return result;
			}
		}

		// Token: 0x04003786 RID: 14214
		[JsonProperty("_error")]
		private int? error1;

		// Token: 0x04003787 RID: 14215
		[JsonProperty("_errorStatus")]
		private string errorStatus1;

		// Token: 0x04003788 RID: 14216
		[JsonProperty("_errorMessage")]
		private string errorMessage1;

		// Token: 0x04003789 RID: 14217
		[JsonProperty("_errorDetails")]
		private object errorDetail1;

		// Token: 0x0400378A RID: 14218
		[JsonProperty("error")]
		private int? error2;

		// Token: 0x0400378B RID: 14219
		[JsonProperty("errorStatus")]
		private string errorStatus2;

		// Token: 0x0400378C RID: 14220
		[JsonProperty("errorMessage")]
		private string errorMessage2;

		// Token: 0x0400378D RID: 14221
		[JsonProperty("errorDetails")]
		private object errorDetail2;

		// Token: 0x0400378E RID: 14222
		[JsonProperty("error_status")]
		private string errorStatus3;

		// Token: 0x0400378F RID: 14223
		[JsonProperty("error_message")]
		private string errorMessage3;

		// Token: 0x04003790 RID: 14224
		[JsonProperty("error_details")]
		private object errorDetail3;

		// Token: 0x04003791 RID: 14225
		[JsonProperty("_lastUpdate")]
		public long lastUpdate;

		// Token: 0x04003792 RID: 14226
		public bool forceChanges;
	}
}
