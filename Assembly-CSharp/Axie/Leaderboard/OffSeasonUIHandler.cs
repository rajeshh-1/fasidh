using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;

namespace Axie.Leaderboard
{
	// Token: 0x0200130E RID: 4878
	public class OffSeasonUIHandler : BaseUIHandler
	{
		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x06008E7F RID: 36479 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x06008E80 RID: 36480 RVA: 0x00152ED8 File Offset: 0x001510D8
		public override void SetupUI(LeaderboardViewV2.View view)
		{
			base.SetupUI(view);
			this._config = HttpConstants.Current.leaderboard;
			SeasonInfo season = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			this._listSeasonRewards = from reward in this.DataSystem.Get<SeasonEndRewardInfos>(null)
			where reward.seasonId == season.id && this._config.offSeasonEraId == reward.milestone
			select reward;
		}

		// Token: 0x06008E81 RID: 36481 RVA: 0x00152F3C File Offset: 0x0015113C
		public override void OnShown()
		{
			this._isFocusing = true;
			this._view.scrollviewReward.Clear();
			this._view.scrollViewLeaderboard.Clear();
			this.ReloadTextInfo();
			this.ReloadRewards();
			this.CheckAndReloadLeaderboardAsync();
		}

		// Token: 0x06008E82 RID: 36482 RVA: 0x00152F77 File Offset: 0x00151177
		public override void OnHidden()
		{
			base.OnHidden();
			this._isFocusing = false;
			base.ShowLeaderboardLoading(false);
			this._view.yourEntry.gameObject.SetActive(false);
		}

		// Token: 0x06008E83 RID: 36483 RVA: 0x00152FA3 File Offset: 0x001511A3
		public override void OnClosed()
		{
			base.OnClosed();
			this.DataSystem.Remove<UserRankData>("off-season");
			this._needReload = true;
		}

		// Token: 0x06008E84 RID: 36484 RVA: 0x00152FC3 File Offset: 0x001511C3
		private void ReloadTextInfo()
		{
			this._view.txtInfo.text = string.Empty;
		}

		// Token: 0x06008E85 RID: 36485 RVA: 0x00152FDC File Offset: 0x001511DC
		private void ReloadRewards()
		{
			ItemPackInfos itemPackInfos = this.DataSystem.Get<ItemPackInfos>(null);
			List<ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>> list = new List<ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>>();
			foreach (SeasonEndRewardInfo seasonEndRewardInfo in this._listSeasonRewards)
			{
				List<ItemPackEntry> item = itemPackInfos.Get(seasonEndRewardInfo.reward).GetGuaranteedEntries().Take(5).ToList<ItemPackEntry>();
				list.Add(new ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>(seasonEndRewardInfo, item));
			}
			this._view.scrollviewReward.FuncItemType = ((int _) => "reward");
			this._view.scrollviewReward.ActionItemDisplay = new Action<ScrollViewItem>(this.OnRewardItemDisplayed);
			this._view.scrollviewReward.DataSource = list;
			this._view.scrollviewReward.Rebuild(RebuildType.All);
		}

		// Token: 0x06008E86 RID: 36486 RVA: 0x001530D0 File Offset: 0x001512D0
		private void OnRewardItemDisplayed(ScrollViewItem viewItem)
		{
			SeasonEndRewardView component = viewItem.GetComponent<SeasonEndRewardView>();
			ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>> valueTuple = (ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>)this._view.scrollviewReward.DataSource[viewItem.Index];
			component.Setup(valueTuple.Item1, (from entry in valueTuple.Item2
			select new UserItem
			{
				itemID = entry.itemId,
				quantity = entry.minQuantity
			}).ToList<UserItem>());
		}

		// Token: 0x06008E87 RID: 36487 RVA: 0x00153140 File Offset: 0x00151340
		private void CheckAndReloadLeaderboardAsync()
		{
			OffSeasonUIHandler.<CheckAndReloadLeaderboardAsync>d__14 <CheckAndReloadLeaderboardAsync>d__;
			<CheckAndReloadLeaderboardAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckAndReloadLeaderboardAsync>d__.<>4__this = this;
			<CheckAndReloadLeaderboardAsync>d__.<>1__state = -1;
			<CheckAndReloadLeaderboardAsync>d__.<>t__builder.Start<OffSeasonUIHandler.<CheckAndReloadLeaderboardAsync>d__14>(ref <CheckAndReloadLeaderboardAsync>d__);
		}

		// Token: 0x06008E88 RID: 36488 RVA: 0x00153178 File Offset: 0x00151378
		private void ReloadLeaderboard()
		{
			UserRankData userRankData = this.DataSystem.Get<UserRankData>("off-season");
			this._view.scrollViewLeaderboard.FuncItemType = ((int _) => "rank");
			this._view.scrollViewLeaderboard.ActionItemDisplay = new Action<ScrollViewItem>(this.OnLeaderboardItemDisplayed);
			this._view.scrollViewLeaderboard.DataSource = userRankData.Items;
			this._view.scrollViewLeaderboard.Rebuild(RebuildType.All);
			this._view.yourEntry.SetInfo(userRankData.yourRank);
			this._view.yourEntry.gameObject.SetActive(true);
		}

		// Token: 0x06008E89 RID: 36489 RVA: 0x00153234 File Offset: 0x00151434
		private void OnLeaderboardItemDisplayed(ScrollViewItem viewItem)
		{
			LeaderboardEntry component = viewItem.GetComponent<LeaderboardEntry>();
			UserRank info = (UserRank)this._view.scrollViewLeaderboard.DataSource[viewItem.Index];
			component.SetInfo(info);
		}

		// Token: 0x04004465 RID: 17509
		private const string kDataKey = "off-season";

		// Token: 0x04004466 RID: 17510
		private IEnumerable<SeasonEndRewardInfo> _listSeasonRewards;

		// Token: 0x04004467 RID: 17511
		private Env.Leaderboard _config;

		// Token: 0x04004468 RID: 17512
		private bool _isFocusing;

		// Token: 0x04004469 RID: 17513
		private bool _needReload = true;
	}
}
