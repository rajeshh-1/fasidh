using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Axie.UITransition;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000B5F RID: 2911
	public class CardCollectionView : BaseUIView
	{
		// Token: 0x06006B54 RID: 27476 RVA: 0x000E13A8 File Offset: 0x000DF5A8
		private void Awake()
		{
			this.scrollView.FuncItemType = ((int _) => "card");
			this.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.scrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.scrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
		}

		// Token: 0x06006B55 RID: 27477 RVA: 0x000E1424 File Offset: 0x000DF624
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			TooltipSource tooltipSource = viewItem.gameObject.AddComponent<TooltipSource>();
			tooltipSource.type = TooltipType.CardView;
			tooltipSource.width = 350f;
			tooltipSource.cardScale = 1.4f;
			tooltipSource.side = TooltipSide.Auto;
		}

		// Token: 0x06006B56 RID: 27478 RVA: 0x000E1458 File Offset: 0x000DF658
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			CardView component = viewItem.GetComponent<CardView>();
			int index = viewItem.Index;
			CardInfo cardInfo = this.cardFilter.Get(index);
			component.SetCardInfo(cardInfo, new CardViewOptions
			{
				grayscaleCard = !this.ownCardIds.Contains(cardInfo.Id)
			});
		}

		// Token: 0x06006B57 RID: 27479 RVA: 0x000E14A4 File Offset: 0x000DF6A4
		protected override void OnBeforeShow(object initData)
		{
			CardCollectionView.ViewData viewData;
			if ((viewData = (CardCollectionView.ViewData)initData) == null)
			{
				(viewData = new CardCollectionView.ViewData()).myAxieOnly = false;
			}
			this.viewData = viewData;
			HomeCentreView.collectionView = "NewUI/CardCollection";
			this.InitFilterIfNeed();
			this.UpdateOwnCardIds();
		}

		// Token: 0x06006B58 RID: 27480 RVA: 0x000E14D8 File Offset: 0x000DF6D8
		private void InitFilterIfNeed()
		{
			if (this.cardFilter != null)
			{
				return;
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			CardInfos cardInfos = instance.Get<CardInfos>(null);
			ToolCardInfos toolCardInfos = instance.Get<ToolCardInfos>(null);
			List<CardInfo> list = new List<CardInfo>(cardInfos.Count + toolCardInfos.Count);
			list.AddRange(cardInfos);
			list.AddRange(toolCardInfos);
			this.allCardInfos.SetItems(list);
			this.cardFilter = new DataFilter<CardInfo>();
			this.cardFilter.SetItems(this.allCardInfos.Items, true);
		}

		// Token: 0x06006B59 RID: 27481 RVA: 0x000E1551 File Offset: 0x000DF751
		private void OnDestroy()
		{
			bool quitting = Main.quitting;
		}

		// Token: 0x06006B5A RID: 27482 RVA: 0x000E1559 File Offset: 0x000DF759
		private void SetupNotifications()
		{
			this.tmpWarningUnlimitedAxies.SafeActive(false);
			this.tmpWarningUnlimitedAxies.SafeText(I2L.show_uncollected_card_disabled.Replace("{MaxLoad}", HttpConstants.Current.common.axieMaxLoad.ToString()));
		}

		// Token: 0x06006B5B RID: 27483 RVA: 0x000E1595 File Offset: 0x000DF795
		protected override void OnShown()
		{
			this.SetupNotifications();
			this.ReloadCardData(true);
			base.GetComponent<UITransitionController>().TriggerTransition(this.viewData.transitionInName);
		}

		// Token: 0x06006B5C RID: 27484 RVA: 0x000E15BC File Offset: 0x000DF7BC
		private void ReloadCardData(bool isUpdateView = true)
		{
			AbilityCardFilterParams cardFilterParam = ClientData.CommonData.cardFilterParam;
			string keyword = this.inputSearch.text.Trim().ToLower();
			this.cardFilter.GetRuleAndModify<CardFilterByCollectionDisplay>().collectionDisplay = true;
			this.cardFilter.GetRuleAndModify<CardFilterByKeyword>().keyword = keyword;
			this.cardFilter.GetRuleAndModify<CardFilterByParams>().param = ClientData.CommonData.cardFilterParam;
			this.cardFilter.Apply();
			if (isUpdateView)
			{
				this.ReloadCardScrollView();
			}
			int totalFiltersApply = cardFilterParam.GetTotalFiltersApply();
			this.filterCountTxt.transform.parent.SafeActive(totalFiltersApply > 0);
			this.filterCountTxt.SafeText(totalFiltersApply.ToString());
			this.filterCountTxt.SafeActive(false);
			UnityAction<ReadOnlyCollection<CardInfo>> onCompleteFilter = this.OnCompleteFilter;
			if (onCompleteFilter == null)
			{
				return;
			}
			onCompleteFilter(this.cardFilter.FilteredItems);
		}

		// Token: 0x06006B5D RID: 27485 RVA: 0x000E1692 File Offset: 0x000DF892
		private void ReloadCardScrollView()
		{
			this.scrollView.DataSource = this.cardFilter.FilteredItems;
			this.scrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006B5E RID: 27486 RVA: 0x000E16B6 File Offset: 0x000DF8B6
		public void OnSubmitSearch()
		{
			this.ReloadCardData(true);
		}

		// Token: 0x06006B5F RID: 27487 RVA: 0x000E16C0 File Offset: 0x000DF8C0
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			if (this.viewData.onSelected == null)
			{
				return;
			}
			CardInfo obj = this.cardFilter.FilteredItems[viewItem.Index];
			this.viewData.onSelected(obj);
			this.Hide();
		}

		// Token: 0x06006B60 RID: 27488 RVA: 0x000E170C File Offset: 0x000DF90C
		public void OnClickCardFilter()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/CardFilter", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				CardFilterView cardFilterView = view as CardFilterView;
				if (cardFilterView != null)
				{
					cardFilterView.OnUpdateFilter = delegate(AbilityCardFilterParams filterParam)
					{
						ClientData.CommonData.cardFilterParam = filterParam;
						this.ReloadCardData(false);
					};
					cardFilterView.OnHide = delegate(bool isFilterChange)
					{
						if (isFilterChange)
						{
							this.ReloadCardScrollView();
						}
					};
					this.OnCompleteFilter = new UnityAction<ReadOnlyCollection<CardInfo>>(cardFilterView.OnCompleteFilter);
					UnityAction<ReadOnlyCollection<CardInfo>> onCompleteFilter = this.OnCompleteFilter;
					if (onCompleteFilter == null)
					{
						return;
					}
					onCompleteFilter(this.cardFilter.FilteredItems);
				}
			}, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006B61 RID: 27489 RVA: 0x000E1744 File Offset: 0x000DF944
		private void UpdateOwnCardIds()
		{
			foreach (AxieData axieData in GameServerAPI.AxiesData.Items)
			{
				foreach (Part part in axieData.parts)
				{
					CardInfo cardInfo = this.allCardInfos.Get(part.abilityStageId);
					if (cardInfo != null)
					{
						this.ownCardIds.Add(cardInfo.Id);
					}
				}
			}
		}

		// Token: 0x06006B62 RID: 27490 RVA: 0x000E17F0 File Offset: 0x000DF9F0
		public void ShowLoadTotalAxieGuide()
		{
			UnitySingleton<UIManager>.instance.Show("Home/FullTextDialog", LayerType.Popup, ViewTransitionType.Active, null, new FullTextDialog.ViewData
			{
				title = I2L.guide_total_axie_title,
				content = I2L.guide_total_axie_content.Replace("{MaxLoad}", HttpConstants.Current.common.axieMaxLoad.ToString())
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002B22 RID: 11042
		public ScrollView scrollView;

		// Token: 0x04002B23 RID: 11043
		public TMP_InputField inputSearch;

		// Token: 0x04002B24 RID: 11044
		public TextMeshProUGUI filterCountTxt;

		// Token: 0x04002B25 RID: 11045
		public TextMeshProUGUI tmpWarningUnlimitedAxies;

		// Token: 0x04002B26 RID: 11046
		private CardCollectionView.ViewData viewData;

		// Token: 0x04002B27 RID: 11047
		private DataFilter<CardInfo> cardFilter;

		// Token: 0x04002B28 RID: 11048
		private CardInfos allCardInfos = new CardInfos();

		// Token: 0x04002B29 RID: 11049
		private HashSet<string> ownCardIds = new HashSet<string>();

		// Token: 0x04002B2A RID: 11050
		private UnityAction<ReadOnlyCollection<CardInfo>> OnCompleteFilter;

		// Token: 0x02000B60 RID: 2912
		public class ViewData
		{
			// Token: 0x04002B2B RID: 11051
			public Action<CardInfo> onSelected;

			// Token: 0x04002B2C RID: 11052
			public bool myAxieOnly;

			// Token: 0x04002B2D RID: 11053
			public string transitionInName = "transition_in";
		}
	}
}
