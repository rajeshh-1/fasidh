using System;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200104D RID: 4173
	public class LeaderboardStateReducer : BaseReducer
	{
		// Token: 0x06008170 RID: 33136 RVA: 0x0012724B File Offset: 0x0012544B
		public LeaderboardStateReducer() : base(LeaderboardStateReducer.StateName, () => new LeaderboardData())
		{
		}

		// Token: 0x06008171 RID: 33137 RVA: 0x00127278 File Offset: 0x00125478
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			if (action.GetActionType() != FluxActions.Type.GetLeaderboard || !action.response.IsOk())
			{
				return state;
			}
			LeaderboardData leaderboardData = JsonConvert.DeserializeObject<LeaderboardData>(action.response, GameDefines.serializerSettings);
			if (leaderboardData == null)
			{
				return leaderboardData;
			}
			ReadOnlyCollection<RankProfileData> items = leaderboardData.Items;
			if (items == null)
			{
				return leaderboardData;
			}
			items.ForEach(delegate(RankProfileData x)
			{
				x.fixTier();
			});
			return leaderboardData;
		}

		// Token: 0x04003B2A RID: 15146
		public static readonly string StateName = HttpConstants.Current.profile + "_leaderboard.json";
	}
}
