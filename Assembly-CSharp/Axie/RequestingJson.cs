using System;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x02000F4D RID: 3917
	public class RequestingJson
	{
		// Token: 0x06007D3F RID: 32063 RVA: 0x0011733D File Offset: 0x0011553D
		public RequestingJson(int messageType, JObject d)
		{
			this.id = RequestingJson.MessageTypeToId(messageType);
			this.data = d;
		}

		// Token: 0x06007D40 RID: 32064 RVA: 0x00117358 File Offset: 0x00115558
		public static long MessageTypeToId(int messageType)
		{
			long num = RequestingJson.sequenceId;
			RequestingJson.sequenceId = num + 1L;
			return num * 256L + (long)messageType;
		}

		// Token: 0x06007D41 RID: 32065 RVA: 0x00117372 File Offset: 0x00115572
		public static int IdToMessageType(long requesstId)
		{
			return (int)(requesstId & 255L);
		}

		// Token: 0x04003809 RID: 14345
		public JObject data;

		// Token: 0x0400380A RID: 14346
		public long id;

		// Token: 0x0400380B RID: 14347
		private static long sequenceId = 1L;
	}
}
