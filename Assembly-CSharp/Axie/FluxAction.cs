using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200101B RID: 4123
	public class FluxAction : Dictionary<string, object>
	{
		// Token: 0x06008090 RID: 32912 RVA: 0x00124404 File Offset: 0x00122604
		public FluxAction(int type, Dictionary<string, object> payload)
		{
			this.actionType = type;
			foreach (KeyValuePair<string, object> keyValuePair in payload)
			{
				base.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06008091 RID: 32913 RVA: 0x00124488 File Offset: 0x00122688
		public FluxAction(int type)
		{
			this.actionType = type;
		}

		// Token: 0x06008092 RID: 32914 RVA: 0x001244B1 File Offset: 0x001226B1
		public FluxActions.Type GetActionType()
		{
			return (FluxActions.Type)this.actionType;
		}

		// Token: 0x06008093 RID: 32915 RVA: 0x001244B9 File Offset: 0x001226B9
		public FluxAction Next(FluxAction nextAction)
		{
			this.next = nextAction;
			return this;
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06008094 RID: 32916 RVA: 0x001244C3 File Offset: 0x001226C3
		public bool IsSucceed
		{
			get
			{
				return this.error == null;
			}
		}

		// Token: 0x04003AB9 RID: 15033
		public int actionType;

		// Token: 0x04003ABA RID: 15034
		public string url;

		// Token: 0x04003ABB RID: 15035
		public ErrorMessage error;

		// Token: 0x04003ABC RID: 15036
		public AuthData auth = AuthData.None();

		// Token: 0x04003ABD RID: 15037
		public HttpMethod method;

		// Token: 0x04003ABE RID: 15038
		public int timeout = 20;

		// Token: 0x04003ABF RID: 15039
		public object data;

		// Token: 0x04003AC0 RID: 15040
		public object requestData;

		// Token: 0x04003AC1 RID: 15041
		public FluxAction next;

		// Token: 0x04003AC2 RID: 15042
		public string response;

		// Token: 0x04003AC3 RID: 15043
		public bool showRewards = true;

		// Token: 0x04003AC4 RID: 15044
		public Dictionary<string, string> extraHeaders;
	}
}
