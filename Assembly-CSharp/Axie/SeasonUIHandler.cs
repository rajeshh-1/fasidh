using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Leaderboard;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000BED RID: 3053
	public class SeasonUIHandler : BaseUIHandler
	{
		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06006DD5 RID: 28117 RVA: 0x000A825B File Offset: 0x000A645B
		private DataSystem DataSystem
		{
			get
			{
				return Locator<DataSystem>.Instance;
			}
		}

		// Token: 0x06006DD6 RID: 28118 RVA: 0x000E8E84 File Offset: 0x000E7084
		public override void SetupUI(LeaderboardViewV2.View view)
		{
			base.SetupUI(view);
			this._view.dropdownEra.gameObject.SetActive(false);
			this._config = HttpConstants.Current.leaderboard;
			SeasonInfo season = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			this._listSeasonRewards = from x in this.DataSystem.Get<SeasonEndRewardInfos>(null)
			where x.seasonId == season.id
			select x;
			this._curSelectedEra = UnitySingleton<SeasonService>.instance.GetCurrentEra();
			if (this._curSelectedEra == -1)
			{
				this._curSelectedEra = this._config.seasonEraIds.Last<int>();
			}
		}

		// Token: 0x06006DD7 RID: 28119 RVA: 0x000E8F28 File Offset: 0x000E7128
		public override void OnShown()
		{
			this._isFocusing = true;
			this.RebuildDropdown();
			int valueWithoutNotify = this._config.seasonEraIds.IndexOf(this._curSelectedEra);
			this._view.dropdownEra.SetValueWithoutNotify(valueWithoutNotify);
			this._view.dropdownEra.RefreshShownValue();
			this.ReloadEndTime(this._curSelectedEra);
			this.ReloadRewards(this._curSelectedEra);
			this.CheckAndReloadLeaderboard(this._curSelectedEra);
		}

		// Token: 0x06006DD8 RID: 28120 RVA: 0x000E8FA0 File Offset: 0x000E71A0
		public override void OnHidden()
		{
			base.OnHidden();
			this._isFocusing = false;
			base.ShowLeaderboardLoading(false);
			this._view.yourEntry.gameObject.SetActive(false);
			this._view.dropdownEra.gameObject.SetActive(false);
		}

		// Token: 0x06006DD9 RID: 28121 RVA: 0x000E8FF0 File Offset: 0x000E71F0
		public override void OnClosed()
		{
			base.OnClosed();
			foreach (int num in this._config.seasonEraIds)
			{
				this.DataSystem.Remove<UserRankData>(num.ToString());
			}
		}

		// Token: 0x06006DDA RID: 28122 RVA: 0x000E905C File Offset: 0x000E725C
		private void RebuildDropdown()
		{
			this._view.dropdownEra.gameObject.SetActive(true);
			this._view.dropdownEra.onValueChanged.RemoveAllListeners();
			this._view.dropdownEra.onValueChanged.AddListener(new UnityAction<int>(this.OnEraChanged));
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			L10NSystem instance = Locator<L10NSystem>.Instance;
			this._eraNameAndDates = new List<string>();
			foreach (string text in this._config.seasonEraNameKeys)
			{
				string text2 = string.Format("{0}_{1}", text, recentSeason.id);
				bool flag = instance.HasKey(text2);
				this._eraNameAndDates.Add(instance.GetText(flag ? text2 : text, LanguageCode.none));
			}
			this._view.dropdownEra.ClearOptions();
			this._view.dropdownEra.AddOptions(this._eraNameAndDates);
		}

		// Token: 0x06006DDB RID: 28123 RVA: 0x000E9178 File Offset: 0x000E7378
		private void OnEraChanged(int index)
		{
			this._curSelectedEra = this._config.seasonEraIds[this._view.dropdownEra.value];
			this.ReloadEndTime(this._curSelectedEra);
			this.ReloadRewards(this._curSelectedEra);
			this.CheckAndReloadLeaderboard(this._curSelectedEra);
		}

		// Token: 0x06006DDC RID: 28124 RVA: 0x000E91D0 File Offset: 0x000E73D0
		private void ReloadRewards(int era)
		{
			IEnumerable<SeasonEndRewardInfo> enumerable = from reward in this._listSeasonRewards
			where reward.milestone == era
			select reward;
			ItemPackInfos itemPackInfos = this.DataSystem.Get<ItemPackInfos>(null);
			List<ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>> list = new List<ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>>();
			foreach (SeasonEndRewardInfo seasonEndRewardInfo in enumerable)
			{
				List<ItemPackEntry> item = itemPackInfos.Get(seasonEndRewardInfo.reward).GetGuaranteedEntries().Take(5).ToList<ItemPackEntry>();
				list.Add(new ValueTuple<SeasonEndRewardInfo, List<ItemPackEntry>>(seasonEndRewardInfo, item));
			}
			this._view.scrollviewReward.FuncItemType = ((int _) => "reward");
			this._view.scrollviewReward.ActionItemDisplay = new Action<ScrollViewItem>(this.OnRewardItemDisplayed);
			this._view.scrollviewReward.DataSource = list;
			this._view.scrollviewReward.Rebuild(RebuildType.All);
		}

		// Token: 0x06006DDD RID: 28125 RVA: 0x000E92E4 File Offset: 0x000E74E4
		private void CheckAndReloadLeaderboard(int era)
		{
			SeasonUIHandler.<CheckAndReloadLeaderboard>d__14 <CheckAndReloadLeaderboard>d__;
			<CheckAndReloadLeaderboard>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckAndReloadLeaderboard>d__.<>4__this = this;
			<CheckAndReloadLeaderboard>d__.era = era;
			<CheckAndReloadLeaderboard>d__.<>1__state = -1;
			<CheckAndReloadLeaderboard>d__.<>t__builder.Start<SeasonUIHandler.<CheckAndReloadLeaderboard>d__14>(ref <CheckAndReloadLeaderboard>d__);
		}

		// Token: 0x06006DDE RID: 28126 RVA: 0x000E9324 File Offset: 0x000E7524
		private void ReloadLeaderboard(int era)
		{
			UserRankData userRankData = this.DataSystem.Get<UserRankData>(era.ToString());
			this._view.scrollViewLeaderboard.FuncItemType = ((int _) => "rank");
			this._view.scrollViewLeaderboard.ActionItemDisplay = new Action<ScrollViewItem>(this.OnLeaderboardItemDisplayed);
			this._view.scrollViewLeaderboard.DataSource = userRankData.Items;
			this._view.scrollViewLeaderboard.Rebuild(RebuildType.All);
			this._view.yourEntry.SetInfo(userRankData.yourRank);
			this._view.yourEntry.gameObject.SetActive(true);
		}

		// Token: 0x06006DDF RID: 28127 RVA: 0x000E93E4 File Offset: 0x000E75E4
		private void ReloadEndTime(int era)
		{
			string text = string.Empty;
			string newValue = this._eraNameAndDates[this._view.dropdownEra.value];
			if (UnitySingleton<SeasonService>.instance.GetCurrentSeason() == null)
			{
				text = string.Empty;
			}
			else
			{
				SeasonEndRewardInfo seasonEndRewardInfo = this._listSeasonRewards.FirstOrDefault((SeasonEndRewardInfo reward) => reward.milestone == era);
				long seconds = (long)(seasonEndRewardInfo.endDate - DateTime.UtcNow).TotalSeconds;
				if (DateTime.Compare(seasonEndRewardInfo.endDate, DateTime.UtcNow) < 0)
				{
					text = I2L.season_milestone_reward_passed.Replace("{era}", newValue);
				}
				else
				{
					text = I2L.season_milestone_reward_duration_left.Replace("{time}", seconds.GetDayHourFormat(false)).Replace("{era}", newValue);
				}
			}
			this._view.txtInfo.SafeText(text);
		}

		// Token: 0x06006DE0 RID: 28128 RVA: 0x000E94C0 File Offset: 0x000E76C0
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

		// Token: 0x06006DE1 RID: 28129 RVA: 0x000E9530 File Offset: 0x000E7730
		private void OnLeaderboardItemDisplayed(ScrollViewItem viewItem)
		{
			LeaderboardEntry component = viewItem.GetComponent<LeaderboardEntry>();
			UserRank info = (UserRank)this._view.scrollViewLeaderboard.DataSource[viewItem.Index];
			component.SetInfo(info);
		}

		// Token: 0x04002CC4 RID: 11460
		private IEnumerable<SeasonEndRewardInfo> _listSeasonRewards;

		// Token: 0x04002CC5 RID: 11461
		private bool _isFocusing;

		// Token: 0x04002CC6 RID: 11462
		private Env.Leaderboard _config;

		// Token: 0x04002CC7 RID: 11463
		private int _curSelectedEra;

		// Token: 0x04002CC8 RID: 11464
		private List<string> _eraNameAndDates;
	}
}
