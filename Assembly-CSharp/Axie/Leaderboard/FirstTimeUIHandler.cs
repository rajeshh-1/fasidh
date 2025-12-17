using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;

namespace Axie.Leaderboard
{
	// Token: 0x0200130B RID: 4875
	public class FirstTimeUIHandler : BaseUIHandler
	{
		// Token: 0x06008E6F RID: 36463 RVA: 0x00152C60 File Offset: 0x00150E60
		public override void OnShown()
		{
			this._view.txtNoLeaderboard.gameObject.SetActive(true);
			this._view.txtNoLeaderboard.text = I2L.no_available_leaderboard;
			this._view.scrollViewLeaderboard.Clear();
			this._view.scrollviewReward.FuncItemType = ((int _) => "first_time");
			this._view.scrollviewReward.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this._view.scrollviewReward.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this._view.scrollviewReward.Clear();
			this.ReloadTextInfo();
			this.ReloadRewards();
		}

		// Token: 0x06008E70 RID: 36464 RVA: 0x00152D2B File Offset: 0x00150F2B
		public override void OnHidden()
		{
			base.OnHidden();
			this._view.txtNoLeaderboard.gameObject.SetActive(false);
			this._view.scrollviewReward.ActionItemSelection = null;
		}

		// Token: 0x06008E71 RID: 36465 RVA: 0x00152D5C File Offset: 0x00150F5C
		private void ReloadRewards()
		{
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			if (recentSeason == null)
			{
				this._view.txtInfo.text = I2L.off_season_description;
				return;
			}
			List<SeasonRankRewardInfo> listSeasonRankReward = UnitySingleton<SeasonService>.instance.GetListSeasonRankReward(recentSeason);
			this._view.scrollviewReward.DataSource = listSeasonRankReward;
			this._view.scrollviewReward.Rebuild(RebuildType.All);
		}

		// Token: 0x06008E72 RID: 36466 RVA: 0x00152DBC File Offset: 0x00150FBC
		private void ReloadTextInfo()
		{
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			this._view.txtInfo.text = ((currentSeason != null) ? I2L.season_first_time_reward_description : I2L.first_time_reward_passed);
		}

		// Token: 0x06008E73 RID: 36467 RVA: 0x00152DF4 File Offset: 0x00150FF4
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			FirstTimeRewardView component = viewItem.GetComponent<FirstTimeRewardView>();
			SeasonRankRewardInfo reward = (SeasonRankRewardInfo)this._view.scrollviewReward.DataSource[viewItem.Index];
			component.Setup(reward);
		}

		// Token: 0x06008E74 RID: 36468 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnItemSelected(ScrollViewItem viewItem)
		{
		}
	}
}
