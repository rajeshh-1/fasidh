using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001043 RID: 4163
	public class CraftingDataReducer : TheReducer<CraftingStats>
	{
		// Token: 0x0600815D RID: 33117 RVA: 0x00126E5C File Offset: 0x0012505C
		protected override CraftingStats Reduce(CraftingStats state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.CraftRuneCharm)
			{
				if (actionType == FluxActions.Type.GetCraftingStats)
				{
					if (action.response.IsOk())
					{
						return JsonConvert.DeserializeObject<CraftingStats>(action.response);
					}
				}
			}
			else if (action.response.IsOk())
			{
				CraftRuneCharmResponse data = JsonConvert.DeserializeObject<CraftRuneCharmResponse>(action.response);
				if (data != null)
				{
					CraftingStats craftingStats = JsonConvert.DeserializeObject<CraftingStats>(JsonConvert.SerializeObject(state)) ?? new CraftingStats();
					if (data.pity != null && data.pity.id > 0)
					{
						craftingStats.pities.RemoveAll((UserPity x) => x.id == data.pity.id);
						craftingStats.pities.Add(data.pity);
						return craftingStats;
					}
				}
			}
			return state;
		}
	}
}
