using System;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x02000F4F RID: 3919
	public class ResponseJson : IResponseJson, IResponse
	{
		// Token: 0x06007D65 RID: 32101 RVA: 0x00118600 File Offset: 0x00116800
		public string ResponseType()
		{
			return "ResponseJson";
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06007D66 RID: 32102 RVA: 0x00118608 File Offset: 0x00116808
		public string messageName
		{
			get
			{
				if (this.messageType >= 127)
				{
					return ((ResponseMessageType)this.messageType).ToString();
				}
				return ((RequestMessageType)this.messageType).ToString();
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06007D67 RID: 32103 RVA: 0x00118648 File Offset: 0x00116848
		// (set) Token: 0x06007D68 RID: 32104 RVA: 0x00118650 File Offset: 0x00116850
		public string json { get; set; }

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x06007D69 RID: 32105 RVA: 0x00118659 File Offset: 0x00116859
		// (set) Token: 0x06007D6A RID: 32106 RVA: 0x00118661 File Offset: 0x00116861
		public JObject jData { get; set; }

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06007D6B RID: 32107 RVA: 0x0011866A File Offset: 0x0011686A
		// (set) Token: 0x06007D6C RID: 32108 RVA: 0x00118672 File Offset: 0x00116872
		public long requestId { get; set; }

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06007D6D RID: 32109 RVA: 0x0011867B File Offset: 0x0011687B
		// (set) Token: 0x06007D6E RID: 32110 RVA: 0x00118683 File Offset: 0x00116883
		public bool success { get; set; }

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06007D6F RID: 32111 RVA: 0x0011868C File Offset: 0x0011688C
		// (set) Token: 0x06007D70 RID: 32112 RVA: 0x00118694 File Offset: 0x00116894
		public string error { get; set; }

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06007D71 RID: 32113 RVA: 0x0011869D File Offset: 0x0011689D
		// (set) Token: 0x06007D72 RID: 32114 RVA: 0x001186A5 File Offset: 0x001168A5
		public int messageType { get; set; }

		// Token: 0x06007D73 RID: 32115 RVA: 0x001186B0 File Offset: 0x001168B0
		public static ResponseJson Create(string jsonStr)
		{
			JObject jobject = null;
			JObject jobject2 = null;
			try
			{
				jobject = JObject.Parse(jsonStr);
				jobject2 = (jobject["data"] as JObject);
				if (jobject2 == null)
				{
					JArray jarray = jobject["data"] as JArray;
					if (jarray != null)
					{
						jobject2 = new JObject
						{
							new JProperty("items", jarray)
						};
					}
				}
			}
			catch (Exception)
			{
			}
			if (jobject == null)
			{
				return null;
			}
			long @long = JsonHelper.GetLong(jobject, "id", 0L);
			bool @bool = JsonHelper.GetBool(jobject, "success", false);
			string @string = JsonHelper.GetString(jobject, "message", "");
			if (!string.IsNullOrEmpty(@string))
			{
				ResponseMessageType messageType;
				Enum.TryParse<ResponseMessageType>(@string, out messageType);
				return new ResponseJson
				{
					json = jsonStr,
					jData = jobject2,
					requestId = 0L,
					messageType = (int)messageType,
					success = true
				};
			}
			int num = RequestingJson.IdToMessageType(@long);
			return new ResponseJson
			{
				json = jsonStr,
				jData = jobject2,
				requestId = @long,
				messageType = num,
				success = @bool,
				error = (@bool ? null : JsonHelper.GetString(jobject, "error", string.Format("Error {0}", num)))
			};
		}
	}
}
