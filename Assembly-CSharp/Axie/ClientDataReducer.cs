using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001042 RID: 4162
	public class ClientDataReducer : TheReducer<ClientData>
	{
		// Token: 0x0600815B RID: 33115 RVA: 0x00126DE8 File Offset: 0x00124FE8
		protected override ClientData Reduce(ClientData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType - FluxActions.Type.GetClientData > 1 || !action.response.IsOk())
			{
				return state;
			}
			ClientData clientData = JsonConvert.DeserializeObject<ClientData>(action.response);
			if (clientData != null)
			{
				clientData.json = JsonConvert.SerializeObject(clientData);
				ClientData clientData2 = clientData;
				if (clientData2.data == null)
				{
					clientData2.data = new ClientData.Data();
				}
				return clientData;
			}
			return new ClientData
			{
				data = new ClientData.Data()
			};
		}
	}
}
