using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001041 RID: 4161
	public class AxiesStateReducer : TheReducer<AxiesData>
	{
		// Token: 0x06008159 RID: 33113 RVA: 0x00126CF8 File Offset: 0x00124EF8
		protected override AxiesData Reduce(AxiesData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.GetMyAxies)
			{
				if (actionType != FluxActions.Type.GetMyAxie)
				{
					if (actionType - FluxActions.Type.UpgradePartAxie <= 1 && action.response.IsOk())
					{
						RawUpgradeAxieData rawUpgradeAxieData = JsonConvert.DeserializeObject<RawUpgradeAxieData>(action.response);
						if (rawUpgradeAxieData != null)
						{
							AxieData axie = rawUpgradeAxieData.axie;
							state.AddOrReplace(axie);
							state.forceChanges = true;
							GameServerAPI.TeamsState.UpdateTeamData(axie);
						}
					}
				}
				else if (action.response.IsOk())
				{
					AxieData axieData = JsonConvert.DeserializeObject<AxieData>(action.response, GameDefines.serializerSettings);
					if (axieData != null)
					{
						state.AddOrReplace(axieData);
						state.forceChanges = true;
						GameServerAPI.TeamsState.UpdateTeamData(axieData);
					}
				}
			}
			else if (action.response.IsOk())
			{
				AxiesData axiesData = JsonConvert.DeserializeObject<AxiesData>(action.response, GameDefines.serializerSettings);
				if (axiesData != null)
				{
					state.AddOrReplace(axiesData.Items);
					state.forceChanges = true;
				}
			}
			return state;
		}
	}
}
