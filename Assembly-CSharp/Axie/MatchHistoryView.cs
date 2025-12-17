using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C24 RID: 3108
	public class MatchHistoryView : BaseUIView
	{
		// Token: 0x06006F0F RID: 28431 RVA: 0x000EE654 File Offset: 0x000EC854
		public static void ShowPopupPvP()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/MatchHistory", LayerType.Popup, ViewTransitionType.Active, null, MatchHistoryView.HistoryType.PvP, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006F10 RID: 28432 RVA: 0x000EE688 File Offset: 0x000EC888
		public static void ShowPopupPvE()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/MatchHistory", LayerType.Popup, ViewTransitionType.Active, null, MatchHistoryView.HistoryType.PvE, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006F11 RID: 28433 RVA: 0x000EE6BC File Offset: 0x000EC8BC
		private void Awake()
		{
			this.limit = HttpConstants.Current.home.historyPageSize;
			this.enableV2 = HttpConstants.Current.common.enableBattleHistoryV2;
			this.scrollNavigation.ReachedMaxEvent.AddListener(new UnityAction(this.OnReachedMax));
			this.scrollView2.SafeActive(this.enableV2);
			this.scrollView.SafeActive(!this.enableV2);
			if (this.enableV2)
			{
				ScrollRect component = this.scrollView2.GetComponent<ScrollRect>();
				this.scrollNavigation.SetScrollRect(component);
				this.scrollView2.FuncItemType = ((int i) => "log_template");
				this.scrollView2.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay2);
				return;
			}
			ScrollRect component2 = this.scrollView.GetComponent<ScrollRect>();
			this.scrollNavigation.SetScrollRect(component2);
			this.scrollView.FuncItemType = ((int i) => "log_template");
			this.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
		}

		// Token: 0x06006F12 RID: 28434 RVA: 0x000EE7EF File Offset: 0x000EC9EF
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			if (initData != null)
			{
				this._type = (MatchHistoryView.HistoryType)initData;
			}
		}

		// Token: 0x06006F13 RID: 28435 RVA: 0x000EE808 File Offset: 0x000ECA08
		protected override void OnShown()
		{
			UnitySingleton<StageManager>.instance.PushStage(new HomeStage());
			this.currentPage = (this.enableV2 ? 0 : 1);
			this.nextPage = this.currentPage + 1;
			this.historyInfos.Clear();
			this.historyInfos2.Clear();
			this.QueryPage(this.currentPage);
		}

		// Token: 0x06006F14 RID: 28436 RVA: 0x000EE866 File Offset: 0x000ECA66
		private void JoinData(List<BattleHistoryInfo> battles)
		{
			this.historyInfos.AddRange(battles);
			this.ReloadData(this.historyInfos);
		}

		// Token: 0x06006F15 RID: 28437 RVA: 0x000EE880 File Offset: 0x000ECA80
		private void JoinData(List<BattleHistories.HistoryInfo> infos)
		{
			foreach (BattleHistories.HistoryInfo historyInfo in infos)
			{
				if (this._type == MatchHistoryView.HistoryType.PvE)
				{
					if (historyInfo.gameData.gameMode == BattleHistories.GameMode.PVE)
					{
						this.historyInfos2.Add(historyInfo);
					}
				}
				else if (historyInfo.gameData.gameMode != BattleHistories.GameMode.PVE)
				{
					this.historyInfos2.Add(historyInfo);
				}
			}
			this.ReloadData(this.historyInfos2);
		}

		// Token: 0x06006F16 RID: 28438 RVA: 0x000EE914 File Offset: 0x000ECB14
		private void ReloadData(List<BattleHistoryInfo> battles)
		{
			if (battles == null)
			{
				battles = new List<BattleHistoryInfo>();
			}
			this.empty.SafeActive(battles.Count == 0);
			this.scrollView.DataSource = this.historyInfos;
			this.scrollView.Rebuild(RebuildType.All);
			this.scrollNavigation.Refresh();
		}

		// Token: 0x06006F17 RID: 28439 RVA: 0x000EE967 File Offset: 0x000ECB67
		private void ReloadData(List<BattleHistories.HistoryInfo> infos)
		{
			this.empty.SafeActive(infos.Count == 0);
			this.scrollView2.DataSource = infos;
			this.scrollView2.Rebuild(RebuildType.All);
			this.scrollNavigation.Refresh();
		}

		// Token: 0x06006F18 RID: 28440 RVA: 0x000EE9A0 File Offset: 0x000ECBA0
		private void OnItemDisplay(ScrollViewItem item)
		{
			int index = item.Index;
			MatchHistoryEntry component = item.GetComponent<MatchHistoryEntry>();
			BattleHistoryInfo info = this.historyInfos[index];
			component.SetInfo(info);
		}

		// Token: 0x06006F19 RID: 28441 RVA: 0x000EE9D0 File Offset: 0x000ECBD0
		private void OnItemDisplay2(ScrollViewItem item)
		{
			int index = item.Index;
			MatchHistoryEntry component = item.GetComponent<MatchHistoryEntry>();
			BattleHistories.HistoryInfo info = this.historyInfos2[index];
			component.SetInfo(info);
		}

		// Token: 0x06006F1A RID: 28442 RVA: 0x000EE9FD File Offset: 0x000ECBFD
		private void OnReachedMax()
		{
			if (this.currentPage < this.nextPage)
			{
				this.currentPage = this.nextPage;
				this.QueryPage(this.currentPage);
			}
		}

		// Token: 0x06006F1B RID: 28443 RVA: 0x000EEA28 File Offset: 0x000ECC28
		private void QueryPage(int page)
		{
			MatchHistoryView.<QueryPage>d__25 <QueryPage>d__;
			<QueryPage>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<QueryPage>d__.<>4__this = this;
			<QueryPage>d__.page = page;
			<QueryPage>d__.<>1__state = -1;
			<QueryPage>d__.<>t__builder.Start<MatchHistoryView.<QueryPage>d__25>(ref <QueryPage>d__);
		}

		// Token: 0x04002DB3 RID: 11699
		public ScrollView scrollView;

		// Token: 0x04002DB4 RID: 11700
		public ScrollView scrollView2;

		// Token: 0x04002DB5 RID: 11701
		public GameObject empty;

		// Token: 0x04002DB6 RID: 11702
		public ScrollNavigation scrollNavigation;

		// Token: 0x04002DB7 RID: 11703
		private readonly List<MatchHistoryEntry> battleViews = new List<MatchHistoryEntry>();

		// Token: 0x04002DB8 RID: 11704
		private int currentPage = 1;

		// Token: 0x04002DB9 RID: 11705
		private int nextPage = 1;

		// Token: 0x04002DBA RID: 11706
		private int limit = 10;

		// Token: 0x04002DBB RID: 11707
		private List<BattleHistoryInfo> historyInfos = new List<BattleHistoryInfo>();

		// Token: 0x04002DBC RID: 11708
		private List<BattleHistories.HistoryInfo> historyInfos2 = new List<BattleHistories.HistoryInfo>();

		// Token: 0x04002DBD RID: 11709
		private bool enableV2;

		// Token: 0x04002DBE RID: 11710
		private MatchHistoryView.HistoryType _type = MatchHistoryView.HistoryType.PvP;

		// Token: 0x02000C25 RID: 3109
		public enum HistoryType
		{
			// Token: 0x04002DC0 RID: 11712
			PvP = 1,
			// Token: 0x04002DC1 RID: 11713
			PvE
		}
	}
}
