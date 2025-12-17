using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001040 RID: 4160
	public class AxieConfigsReducer : TheReducer<AxieConfigsData>
	{
		// Token: 0x06008156 RID: 33110 RVA: 0x00126B68 File Offset: 0x00124D68
		protected override AxieConfigsData Reduce(AxieConfigsData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType - FluxActions.Type.GetMyAxieConfigs > 1)
			{
				if (actionType == FluxActions.Type.UpsertAxieConfig)
				{
					if (action.response.IsOk())
					{
						AxieConfig axieConfig = JsonConvert.DeserializeObject<AxieConfig>(action.response, GameDefines.serializerSettings);
						this.Preprocess(axieConfig);
						state.AddOrReplace(axieConfig);
						state.forceChanges = true;
					}
				}
			}
			else if (action.response.IsOk())
			{
				AxieConfigsData axieConfigsData = JsonConvert.DeserializeObject<AxieConfigsData>(action.response, GameDefines.serializerSettings);
				if (axieConfigsData == null)
				{
					return null;
				}
				foreach (AxieConfig axieConfig2 in axieConfigsData.Items)
				{
					this.Preprocess(axieConfig2);
				}
				state.AddOrReplace(axieConfigsData.Items);
				state.forceChanges = true;
			}
			return state;
		}

		// Token: 0x06008157 RID: 33111 RVA: 0x00126C40 File Offset: 0x00124E40
		private void Preprocess(AxieConfig axieConfig)
		{
			List<PartType> list = new List<PartType>();
			foreach (KeyValuePair<PartType, CharmPoint> keyValuePair in axieConfig.charmPoints)
			{
				if (keyValuePair.Value == null)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (PartType key in list)
			{
				axieConfig.charmPoints.Remove(key);
			}
		}
	}
}
