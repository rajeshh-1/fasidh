using System;
using System.Runtime.CompilerServices;
using Core;
using Core.UIScrollView;

namespace Axie.Leaderboard
{
	// Token: 0x02001308 RID: 4872
	public class CollectibleUIHandler : BaseUIHandler
	{
		// Token: 0x06008E5E RID: 36446 RVA: 0x0015277C File Offset: 0x0015097C
		public override void OnShown()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			this._rewardInfo = instance.Get<CollectibleRewardInfos>(null);
			this._view.yourEntryCollectible.gameObject.SetActive(false);
			this._isFocusing = true;
			this.ReloadTextInfo();
			this.ReloadRewards();
			this.CheckAndReloadLeaderboard();
		}

		// Token: 0x06008E5F RID: 36447 RVA: 0x001527CB File Offset: 0x001509CB
		public override void OnClosed()
		{
			base.OnClosed();
			this._leaderboard = null;
		}

		// Token: 0x06008E60 RID: 36448 RVA: 0x001527DA File Offset: 0x001509DA
		public override void OnHidden()
		{
			base.OnHidden();
			this._isFocusing = false;
			this._view.yourEntryCollectible.gameObject.SetActive(false);
			base.ShowLeaderboardLoading(false);
		}

		// Token: 0x06008E61 RID: 36449 RVA: 0x00152808 File Offset: 0x00150A08
		private void ReloadTextInfo()
		{
			long num = (long)this._rewardInfo.endTimeSeconds - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			if (num > 0L)
			{
				this._view.txtInfo.text = I2L.event_hub_end_after.Replace("{time}", num.GetDayHourFormat(false));
				return;
			}
			this._view.txtInfo.text = I2L.ended;
		}

		// Token: 0x06008E62 RID: 36450 RVA: 0x00152874 File Offset: 0x00150A74
		private void ReloadRewards()
		{
			this._view.scrollviewReward.FuncItemType = ((int _) => "collectible");
			this._view.scrollviewReward.ActionItemDisplay = new Action<ScrollViewItem>(this.OnRewardItemDisplayed);
			this._view.scrollviewReward.DataSource = this._rewardInfo.Items;
			this._view.scrollviewReward.Rebuild(RebuildType.All);
		}

		// Token: 0x06008E63 RID: 36451 RVA: 0x001528F8 File Offset: 0x00150AF8
		private void CheckAndReloadLeaderboard()
		{
			CollectibleUIHandler.<CheckAndReloadLeaderboard>d__8 <CheckAndReloadLeaderboard>d__;
			<CheckAndReloadLeaderboard>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckAndReloadLeaderboard>d__.<>4__this = this;
			<CheckAndReloadLeaderboard>d__.<>1__state = -1;
			<CheckAndReloadLeaderboard>d__.<>t__builder.Start<CollectibleUIHandler.<CheckAndReloadLeaderboard>d__8>(ref <CheckAndReloadLeaderboard>d__);
		}

		// Token: 0x06008E64 RID: 36452 RVA: 0x00152930 File Offset: 0x00150B30
		private void ReloadLeaderboard()
		{
			this._view.scrollViewLeaderboard.FuncItemType = ((int _) => "collectible");
			this._view.scrollViewLeaderboard.ActionItemDisplay = new Action<ScrollViewItem>(this.OnLeaderboardItemDisplayed);
			this._view.scrollViewLeaderboard.DataSource = this._leaderboard.entries;
			this._view.scrollViewLeaderboard.Rebuild(RebuildType.All);
			int num = this._leaderboard.entries.FindIndex((CollectibleLeaderboardData.Entry entry) => entry.userId == GameServerAPI.LoginState.userID);
			if (num != -1)
			{
				this._view.yourEntryCollectible.textRank.text = (num + 1).ToString();
				this._view.yourEntryCollectible.textName.text = this._leaderboard.entries[num].name;
				this._view.yourEntryCollectible.textScore.text = this._leaderboard.entries[num].score.ToString();
			}
		}

		// Token: 0x06008E65 RID: 36453 RVA: 0x00152A64 File Offset: 0x00150C64
		private void OnRewardItemDisplayed(ScrollViewItem viewItem)
		{
			CollectibleRewardView component = viewItem.GetComponent<CollectibleRewardView>();
			CollectibleRewardInfo reward = (CollectibleRewardInfo)this._view.scrollviewReward.DataSource[viewItem.Index];
			component.Setup(reward);
		}

		// Token: 0x06008E66 RID: 36454 RVA: 0x00152AA0 File Offset: 0x00150CA0
		private void OnLeaderboardItemDisplayed(ScrollViewItem viewItem)
		{
			CollectibleLeaderboardEntry component = viewItem.GetComponent<CollectibleLeaderboardEntry>();
			CollectibleLeaderboardData.Entry entry = (CollectibleLeaderboardData.Entry)this._view.scrollViewLeaderboard.DataSource[viewItem.Index];
			component.textRank.text = (viewItem.Index + 1).ToString();
			component.textName.text = entry.name;
			component.textScore.text = entry.score.ToString();
		}

		// Token: 0x04004457 RID: 17495
		private CollectibleRewardInfos _rewardInfo;

		// Token: 0x04004458 RID: 17496
		private CollectibleLeaderboardData _leaderboard;

		// Token: 0x04004459 RID: 17497
		private bool _isFocusing;
	}
}
