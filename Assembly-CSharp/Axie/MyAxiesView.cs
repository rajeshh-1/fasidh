using System;
using System.Runtime.CompilerServices;
using Axie.UITransition;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B1A RID: 2842
	public class MyAxiesView : BaseUIView
	{
		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060069A0 RID: 27040 RVA: 0x000DB5DB File Offset: 0x000D97DB
		public MyAxiesView.ViewData GetViewData
		{
			get
			{
				return this._viewData;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060069A1 RID: 27041 RVA: 0x000DB5E3 File Offset: 0x000D97E3
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060069A2 RID: 27042 RVA: 0x000DB5F1 File Offset: 0x000D97F1
		public Button BtnFilter
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060069A3 RID: 27043 RVA: 0x000DB5FF File Offset: 0x000D97FF
		public RectTransform ImgFilterNoti
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060069A4 RID: 27044 RVA: 0x000DB60D File Offset: 0x000D980D
		public Button BtnFilterUpgrade
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060069A5 RID: 27045 RVA: 0x000DB61B File Offset: 0x000D981B
		public TextMeshProUGUI TextFilterUpgrade
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(4);
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060069A6 RID: 27046 RVA: 0x000DB629 File Offset: 0x000D9829
		public Image ImgFilterUpgrade
		{
			get
			{
				return this._linker.UnsafeGet<Image>(5);
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060069A7 RID: 27047 RVA: 0x000DB637 File Offset: 0x000D9837
		public Button BtnGuide
		{
			get
			{
				return this._linker.UnsafeGet<Button>(6);
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060069A8 RID: 27048 RVA: 0x000DB645 File Offset: 0x000D9845
		public Button BtnToggleView
		{
			get
			{
				return this._linker.UnsafeGet<Button>(7);
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060069A9 RID: 27049 RVA: 0x000DB653 File Offset: 0x000D9853
		public Image ImgToggleIcon
		{
			get
			{
				return this._linker.UnsafeGet<Image>(8);
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060069AA RID: 27050 RVA: 0x000DB661 File Offset: 0x000D9861
		public Button BtnSync
		{
			get
			{
				return this._linker.UnsafeGet<Button>(9);
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060069AB RID: 27051 RVA: 0x000DB670 File Offset: 0x000D9870
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(10);
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060069AC RID: 27052 RVA: 0x000DB67F File Offset: 0x000D987F
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(11);
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060069AD RID: 27053 RVA: 0x000DB68E File Offset: 0x000D988E
		public ScrollView ScrollViewCompact
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(12);
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x060069AE RID: 27054 RVA: 0x000DB69D File Offset: 0x000D989D
		public ScrollView ScrollViewDetail
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(13);
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x060069AF RID: 27055 RVA: 0x000DB6AC File Offset: 0x000D98AC
		public RectTransform TitleCollection
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(14);
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060069B0 RID: 27056 RVA: 0x000DB6BB File Offset: 0x000D98BB
		public RectTransform TitleSelection
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(15);
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x060069B1 RID: 27057 RVA: 0x000DB6CA File Offset: 0x000D98CA
		public RectTransform JugglingWarning
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(16);
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060069B2 RID: 27058 RVA: 0x000DB6D9 File Offset: 0x000D98D9
		public TMP_Text TxtJugglingWarning
		{
			get
			{
				return this._linker.UnsafeGet<TMP_Text>(17);
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060069B3 RID: 27059 RVA: 0x000DB6E8 File Offset: 0x000D98E8
		public Button BtnHideWarning
		{
			get
			{
				return this._linker.UnsafeGet<Button>(18);
			}
		}

		// Token: 0x060069B4 RID: 27060 RVA: 0x000DB6F8 File Offset: 0x000D98F8
		private void Awake()
		{
			this.BtnClose.onClick.AddListener(new UnityAction(this.Hide));
			this.BtnFilter.onClick.AddListener(new UnityAction(this.OnFilterClicked));
			this.BtnGuide.onClick.AddListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Axie", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			});
			this.BtnFilterUpgrade.onClick.AddListener(new UnityAction(this.OnFilterUpgradableClicked));
			this.BtnToggleView.onClick.AddListener(new UnityAction(this.OnToggleViewClicked));
			this.BtnSync.onClick.AddListener(new UnityAction(this.OnSyncClicked));
			this.BtnHideWarning.onClick.AddListener(new UnityAction(this.OnClick_HideWarningJuggling));
			this.InputSearch.onValueChanged.AddListener(new UnityAction<string>(this.OnInputSearchChanged));
			this.ScrollViewCompact.FuncItemType = ((int _) => "axie");
			this.ScrollViewCompact.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.ScrollViewCompact.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.ScrollViewDetail.FuncItemType = ((int _) => "axie");
			this.ScrollViewDetail.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.ScrollViewDetail.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
		}

		// Token: 0x060069B5 RID: 27061 RVA: 0x000DB8AC File Offset: 0x000D9AAC
		protected override void OnBeforeShow(object initData)
		{
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieDataChanged));
			GameServerAPI.RegisterStateChangeEvent<AxieConfigsData>(new Action<AxieConfigsData, AxieConfigsData>(this.OnAxieDataChanged));
			this._viewData = (MyAxiesView.ViewData)initData;
			if (this._viewData == null)
			{
				this._viewData = new MyAxiesView.ViewData();
			}
			if (this._filterData == null)
			{
				this._filterData = new MyAxiesView.FilterData();
			}
			this._filterData.isFiltering = false;
			this.TitleCollection.SafeActive(this._viewData.showMode == MyAxiesView.ShowMode.Collection);
			this.TitleSelection.SafeActive(this._viewData.showMode == MyAxiesView.ShowMode.Selection);
			this.InputSearch.SetTextWithoutNotify(string.Empty);
			this.UpdateJugglingWarning();
			this.UpdateData();
			this.UpdateFilterNoti();
			this.UpdateStarterFilterButton();
			this.UpdateSyncButton();
			this.UpdateToggleViewButton();
			this.RebuildScrollView();
		}

		// Token: 0x060069B6 RID: 27062 RVA: 0x000DB985 File Offset: 0x000D9B85
		protected override void OnHided()
		{
			this.UnregisterEvents();
		}

		// Token: 0x060069B7 RID: 27063 RVA: 0x000DB985 File Offset: 0x000D9B85
		private void OnDestroy()
		{
			this.UnregisterEvents();
		}

		// Token: 0x060069B8 RID: 27064 RVA: 0x000DB98D File Offset: 0x000D9B8D
		private void UnregisterEvents()
		{
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxieDataChanged));
			GameServerAPI.UnregisterStateChangeEvent<AxieConfigsData>(new Action<AxieConfigsData, AxieConfigsData>(this.OnAxieDataChanged));
		}

		// Token: 0x060069B9 RID: 27065 RVA: 0x000DB9B4 File Offset: 0x000D9BB4
		private void UpdateJugglingWarning()
		{
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			int num = (int)(DateTime.Now.Ticks / 864000000000L);
			long lastShownJugglingDayInAxies = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null).lastShownJugglingDayInAxies;
			bool flag = currentSeason != null && (long)num > lastShownJugglingDayInAxies;
			if (currentSeason != null)
			{
				double num2 = TimestampUtils.Offset_Days(currentSeason.endDate, DateTime.UtcNow);
				string text = TimestampUtils.Format_Remaining(currentSeason.endDate, DateTime.UtcNow, " ", 2);
				string text2 = I2L.SafeGet("text_jugging_warning_axies", null, null).Replace("{time}", text ?? "");
				this.TxtJugglingWarning.SafeText(text2);
				flag &= (num2 < 3.0);
			}
			this.JugglingWarning.SafeActive(flag);
		}

		// Token: 0x060069BA RID: 27066 RVA: 0x000DBA7C File Offset: 0x000D9C7C
		private void UpdateData()
		{
			GameServerAPI.AxiesData.SortAxieList();
			this._viewData.filter.SetItems(GameServerAPI.AxiesData.Items, true);
			this._upgradableStarterFilter.SetItems(GameServerAPI.AxiesData.Items, true);
		}

		// Token: 0x060069BB RID: 27067 RVA: 0x000DBAB9 File Offset: 0x000D9CB9
		private void UpdateFilterNoti()
		{
			this.ImgFilterNoti.gameObject.SetActive(this._filterData.isFiltering);
		}

		// Token: 0x060069BC RID: 27068 RVA: 0x000DBAD8 File Offset: 0x000D9CD8
		private void UpdateStarterFilterButton()
		{
			this._upgradableStarterFilter.GetRuleAndModify<AxieFilterByUpgradableStarter>();
			this._upgradableStarterFilter.Apply();
			int count = this._upgradableStarterFilter.FilteredItems.Count;
			this.TextFilterUpgrade.text = count.ToString();
			this.BtnFilterUpgrade.gameObject.SetActive(count > 0 && this._viewData.showFilterUpgradable);
			this.ImgFilterUpgrade.color = (this._viewData.isFilterUpgradableAxies ? new Color(0.6f, 0.6f, 0.6f) : Color.white);
		}

		// Token: 0x060069BD RID: 27069 RVA: 0x000DBB78 File Offset: 0x000D9D78
		private void UpdateSyncButton()
		{
			bool flag = !string.IsNullOrEmpty(GameServerAPI.LoginState.payload.roninAddress);
			this.BtnSync.SafeActive(this._viewData.showSyncButton && flag);
		}

		// Token: 0x060069BE RID: 27070 RVA: 0x000DBBB8 File Offset: 0x000D9DB8
		private void UpdateToggleViewButton()
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			string address = (MyAxiesView.sViewType == MyAxiesView.ViewType.Compact) ? "icons/grid" : "icons/setting";
			this.ImgToggleIcon.sprite = instance.Get<Sprite>(address);
		}

		// Token: 0x060069BF RID: 27071 RVA: 0x000DBBF4 File Offset: 0x000D9DF4
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			AxieData axieData = this._viewData.filter.FilteredItems[viewItem.Index];
			if (MyAxiesView.sViewType == MyAxiesView.ViewType.Compact)
			{
				viewItem.GetComponent<AxieCellView>().Setup(axieData);
				return;
			}
			viewItem.GetComponent<AxieWithCardsView>().Setup(axieData);
		}

		// Token: 0x060069C0 RID: 27072 RVA: 0x000DBC40 File Offset: 0x000D9E40
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			AxieData arg = this._viewData.filter.FilteredItems[viewItem.Index];
			Action<MyAxiesView, AxieData> onSelectAxie = this._viewData.onSelectAxie;
			if (onSelectAxie == null)
			{
				return;
			}
			onSelectAxie(this, arg);
		}

		// Token: 0x060069C1 RID: 27073 RVA: 0x000DBC80 File Offset: 0x000D9E80
		private void OnFilterClicked()
		{
			this._filterData.dataFilter = this._viewData.filter;
			UnitySingleton<UIManager>.instance.Show("NewUI/AxiesFilter", LayerType.Popup, ViewTransitionType.Active, null, this._filterData, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
			{
				this.RebuildScrollView();
				this.UpdateFilterNoti();
			});
		}

		// Token: 0x060069C2 RID: 27074 RVA: 0x000DBCD4 File Offset: 0x000D9ED4
		private void OnFilterUpgradableClicked()
		{
			this._viewData.isFilterUpgradableAxies = !this._viewData.isFilterUpgradableAxies;
			this.UpdateStarterFilterButton();
			this._viewData.filter.GetRuleAndModify<AxieFilterByUpgradableStarter>().Enable = this._viewData.isFilterUpgradableAxies;
			this._viewData.filter.Apply();
			this.RebuildScrollView();
		}

		// Token: 0x060069C3 RID: 27075 RVA: 0x000DBD38 File Offset: 0x000D9F38
		private void OnSyncClicked()
		{
			MyAxiesView.<OnSyncClicked>d__60 <OnSyncClicked>d__;
			<OnSyncClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnSyncClicked>d__.<>4__this = this;
			<OnSyncClicked>d__.<>1__state = -1;
			<OnSyncClicked>d__.<>t__builder.Start<MyAxiesView.<OnSyncClicked>d__60>(ref <OnSyncClicked>d__);
		}

		// Token: 0x060069C4 RID: 27076 RVA: 0x000DBD70 File Offset: 0x000D9F70
		private void OnClick_HideWarningJuggling()
		{
			this.JugglingWarning.SafeActive(false);
			int num = (int)(DateTime.Now.Ticks / 864000000000L);
			UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			userFeatureMarkerData.lastShownJugglingDayInAxies = (long)num;
			userFeatureMarkerData.MarkDirty();
		}

		// Token: 0x060069C5 RID: 27077 RVA: 0x000DBDBA File Offset: 0x000D9FBA
		private void OnInputSearchChanged(string value)
		{
			this._viewData.filter.GetRuleAndModify<AxieFilterByKeyword>().keyword = value.Trim();
			this._viewData.filter.Apply();
			this.RebuildScrollView();
		}

		// Token: 0x060069C6 RID: 27078 RVA: 0x000DBDF0 File Offset: 0x000D9FF0
		private void OnToggleViewClicked()
		{
			if (MyAxiesView.sViewType == MyAxiesView.ViewType.Compact)
			{
				MyAxiesView.sViewType = MyAxiesView.ViewType.Detail;
			}
			else
			{
				MyAxiesView.sViewType = MyAxiesView.ViewType.Compact;
			}
			this.UpdateToggleViewButton();
			this.RebuildScrollView();
			UITransitionController uitransitionController;
			if (base.TryGetComponent<UITransitionController>(out uitransitionController))
			{
				uitransitionController.TriggerTransition("transition_switch");
			}
		}

		// Token: 0x060069C7 RID: 27079 RVA: 0x000DBE33 File Offset: 0x000DA033
		private void OnAxieDataChanged(AxiesData _, AxiesData __)
		{
			this.UpdateData();
			this.RebuildScrollView();
		}

		// Token: 0x060069C8 RID: 27080 RVA: 0x000DBE33 File Offset: 0x000DA033
		private void OnAxieDataChanged(AxieConfigsData _, AxieConfigsData __)
		{
			this.UpdateData();
			this.RebuildScrollView();
		}

		// Token: 0x060069C9 RID: 27081 RVA: 0x000DBE44 File Offset: 0x000DA044
		private void RebuildScrollView()
		{
			this.ScrollViewCompact.gameObject.SetActive(MyAxiesView.sViewType == MyAxiesView.ViewType.Compact);
			this.ScrollViewDetail.gameObject.SetActive(MyAxiesView.sViewType == MyAxiesView.ViewType.Detail);
			ScrollView scrollView = (MyAxiesView.sViewType == MyAxiesView.ViewType.Compact) ? this.ScrollViewCompact : this.ScrollViewDetail;
			scrollView.DataSource = this._viewData.filter.FilteredItems;
			scrollView.Rebuild(RebuildType.All);
			this.TextInfo.gameObject.SetActive(false);
			if (scrollView.DataSource.Count == 0)
			{
				this.TextInfo.text = I2L.axie_filter_empty;
				this.TextInfo.gameObject.SetActive(true);
			}
		}

		// Token: 0x04002A04 RID: 10756
		private static MyAxiesView.ViewType sViewType;

		// Token: 0x04002A05 RID: 10757
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002A06 RID: 10758
		private readonly DataFilter<AxieData> _upgradableStarterFilter = new DataFilter<AxieData>();

		// Token: 0x04002A07 RID: 10759
		private MyAxiesView.ViewData _viewData;

		// Token: 0x04002A08 RID: 10760
		private MyAxiesView.FilterData _filterData;

		// Token: 0x02000B1B RID: 2843
		public class FilterData
		{
			// Token: 0x04002A09 RID: 10761
			public DataFilter<AxieData> dataFilter;

			// Token: 0x04002A0A RID: 10762
			public bool isFiltering;
		}

		// Token: 0x02000B1C RID: 2844
		public enum ViewType
		{
			// Token: 0x04002A0C RID: 10764
			Compact,
			// Token: 0x04002A0D RID: 10765
			Detail
		}

		// Token: 0x02000B1D RID: 2845
		public enum ShowMode
		{
			// Token: 0x04002A0F RID: 10767
			Collection,
			// Token: 0x04002A10 RID: 10768
			Selection
		}

		// Token: 0x02000B1E RID: 2846
		public class ViewData
		{
			// Token: 0x04002A11 RID: 10769
			public DataFilter<AxieData> filter = new DataFilter<AxieData>();

			// Token: 0x04002A12 RID: 10770
			public bool isFilterUpgradableAxies;

			// Token: 0x04002A13 RID: 10771
			public bool showSyncButton = true;

			// Token: 0x04002A14 RID: 10772
			public bool showFilterUpgradable = true;

			// Token: 0x04002A15 RID: 10773
			public MyAxiesView.ShowMode showMode;

			// Token: 0x04002A16 RID: 10774
			[JsonIgnore]
			public Action<MyAxiesView, AxieData> onSelectAxie;
		}
	}
}
