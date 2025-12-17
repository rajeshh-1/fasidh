using System;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200104F RID: 4175
	public class SeasonLeaderboardStateReducer : BaseReducer
	{
		// Token: 0x06008177 RID: 33143 RVA: 0x0012731A File Offset: 0x0012551A
		public SeasonLeaderboardStateReducer() : base(SeasonLeaderboardStateReducer.StateName, () => new SeasonLeaderboardData())
		{
		}

		// Token: 0x06008178 RID: 33144 RVA: 0x00127348 File Offset: 0x00125548
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			if (action.GetActionType() != FluxActions.Type.GetSeasonLeaderboard || !action.response.IsOk())
			{
				return state;
			}
			SeasonLeaderboardData seasonLeaderboardData = JsonConvert.DeserializeObject<SeasonLeaderboardData>(action.response, GameDefines.serializerSettings);
			if (seasonLeaderboardData == null)
			{
				return seasonLeaderboardData;
			}
			ReadOnlyCollection<RankProfileData> items = seasonLeaderboardData.Items;
			if (items == null)
			{
				return seasonLeaderboardData;
			}
			items.ForEach(delegate(RankProfileData x)
			{
				x.fixTier();
			});
			return seasonLeaderboardData;
		}

		// Token: 0x04003B2E RID: 15150
		public static readonly string StateName = HttpConstants.Current.profile + "_season_leaderboard.json";
	}
}
