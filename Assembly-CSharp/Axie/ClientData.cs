using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010CB RID: 4299
	public class ClientData : ResponseData
	{
		// Token: 0x0600838C RID: 33676 RVA: 0x0012FA8A File Offset: 0x0012DC8A
		public static void CheckSave()
		{
			if (JsonConvert.SerializeObject(GameServerAPI.ClientData) != GameServerAPI.ClientData.json)
			{
				ClientData.Save(null);
			}
		}

		// Token: 0x0600838D RID: 33677 RVA: 0x0012FAAD File Offset: 0x0012DCAD
		public static void Save(Action<FluxAction> callback = null)
		{
			GameServerAPI.Dispatch(FluxActions.SetClientData(GameServerAPI.ClientData), callback);
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600838E RID: 33678 RVA: 0x0012FABF File Offset: 0x0012DCBF
		public static CommonData CommonData
		{
			get
			{
				ClientData clientData = GameServerAPI.ClientData;
				if (clientData == null)
				{
					return null;
				}
				ClientData.Data data = clientData.data;
				if (data == null)
				{
					return null;
				}
				return data.common;
			}
		}

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x0600838F RID: 33679 RVA: 0x0012FADC File Offset: 0x0012DCDC
		public static ProgressionData Progression
		{
			get
			{
				ClientData clientData = GameServerAPI.ClientData;
				if (clientData == null)
				{
					return null;
				}
				ClientData.Data data = clientData.data;
				if (data == null)
				{
					return null;
				}
				return data.progression;
			}
		}

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06008390 RID: 33680 RVA: 0x0012FAF9 File Offset: 0x0012DCF9
		public static DelegationData Delegation
		{
			get
			{
				ClientData clientData = GameServerAPI.ClientData;
				if (clientData == null)
				{
					return null;
				}
				ClientData.Data data = clientData.data;
				if (data == null)
				{
					return null;
				}
				return data.delegation;
			}
		}

		// Token: 0x04003D1F RID: 15647
		[JsonProperty("setting")]
		public ClientData.Data data;

		// Token: 0x04003D20 RID: 15648
		[JsonIgnore]
		public string json;

		// Token: 0x020010CC RID: 4300
		public class Data
		{
			// Token: 0x04003D21 RID: 15649
			public CommonData common = new CommonData();

			// Token: 0x04003D22 RID: 15650
			public ProgressionData progression = new ProgressionData();

			// Token: 0x04003D23 RID: 15651
			public DelegationData delegation = new DelegationData();
		}
	}
}
