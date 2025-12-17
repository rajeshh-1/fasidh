using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D0B RID: 3339
	public class MetamorphCardPickerPopup : BaseUIView
	{
		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06007461 RID: 29793 RVA: 0x00101A73 File Offset: 0x000FFC73
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06007462 RID: 29794 RVA: 0x00101A81 File Offset: 0x000FFC81
		public Button BtnFilter
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06007463 RID: 29795 RVA: 0x00101A8F File Offset: 0x000FFC8F
		public Button BtnRevert
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06007464 RID: 29796 RVA: 0x00101A9D File Offset: 0x000FFC9D
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(3);
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06007465 RID: 29797 RVA: 0x00101AAB File Offset: 0x000FFCAB
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(4);
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06007466 RID: 29798 RVA: 0x00101AB9 File Offset: 0x000FFCB9
		public CardView BaseCard
		{
			get
			{
				return this._linker.UnsafeGet<CardView>(5);
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06007467 RID: 29799 RVA: 0x00101AC7 File Offset: 0x000FFCC7
		public Image ImagePart
		{
			get
			{
				return this._linker.UnsafeGet<Image>(6);
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06007468 RID: 29800 RVA: 0x00101AD5 File Offset: 0x000FFCD5
		public TextMeshProUGUI TextPart
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(7);
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06007469 RID: 29801 RVA: 0x00101AE3 File Offset: 0x000FFCE3
		public TextMeshProUGUI TextTotalCard
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(8);
			}
		}

		// Token: 0x0600746A RID: 29802 RVA: 0x00101AF4 File Offset: 0x000FFCF4
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.OnCloseClicked));
			this.BtnRevert.AddClickListener(new UnityAction(this.OnRevertClicked));
			this.InputSearch.onValueChanged.AddListener(new UnityAction<string>(this.OnSearchChanged));
			this.ScrollView.FuncItemType = ((int _) => "card");
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.ScrollView.DataSource = this._filter.FilteredItems;
		}

		// Token: 0x0600746B RID: 29803 RVA: 0x00101BB9 File Offset: 0x000FFDB9
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphCardPickerPopup.ViewData)initData;
			this.UpdateBaseCard();
			this.UpdateFilter();
			this.UpdateScrollView();
		}

		// Token: 0x0600746C RID: 29804 RVA: 0x00101BE0 File Offset: 0x000FFDE0
		private void UpdateFilter()
		{
			Part originPart = this._viewData.model.PartData.OriginPart;
			Part fromPart = this._viewData.model.PartData.FromPart;
			CardInfos cardInfos = Locator<DataSystem>.Instance.Get<CardInfos>(null);
			this._filter.SetItems(cardInfos.Items, true);
			this._filter.GetRuleAndModify<CardFilterByPartType>().partType = fromPart.type;
			this._filter.GetRuleAndModify<CardFilterByOwned>().allowAxieTypes = new List<AxieType>
			{
				AxieType.ronin
			};
			this._filter.Apply();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (CardInfo cardInfo in this._filter.FilteredItems)
			{
				hashSet.Add(cardInfo.abilityId);
			}
			hashSet.Remove(fromPart.abilityId);
			hashSet.Remove(originPart.abilityId);
			List<CardInfo> list = new List<CardInfo>();
			foreach (string abilityId in hashSet)
			{
				CardInfo item = cardInfos.Get(abilityId, fromPart.stage);
				list.Add(item);
			}
			this._filter.RemoveAllRule();
			this._filter.SetItems(list.AsReadOnly(), true);
		}

		// Token: 0x0600746D RID: 29805 RVA: 0x00101D60 File Offset: 0x000FFF60
		private void UpdateBaseCard()
		{
			DataDict<CardInfo> dataDict = Locator<DataSystem>.Instance.Get<CardInfos>(null);
			Part fromPart = this._viewData.model.PartData.FromPart;
			Part originPart = this._viewData.model.PartData.OriginPart;
			CardInfo cardInfo = dataDict.Get(originPart.abilityStageId);
			this.BaseCard.SetCardInfo(cardInfo, new CardViewOptions
			{
				isMorphed = originPart.isMorphed,
				axieType = AxieType.ronin.ToString(),
				skin = originPart.skin
			});
			this.ImagePart.sprite = originPart.GetSprite();
			this.TextPart.text = originPart.type.LName();
			this.BtnRevert.gameObject.SetActive(fromPart.isMorphed);
		}

		// Token: 0x0600746E RID: 29806 RVA: 0x00101E2C File Offset: 0x0010002C
		private void UpdateScrollView()
		{
			this.TextTotalCard.text = I2L.SafeGet("metamorph_select_card_total", null, null).Replace("{num}", this._filter.Count.ToString());
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x0600746F RID: 29807 RVA: 0x00101E79 File Offset: 0x00100079
		private void OnCloseClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(null);
		}

		// Token: 0x06007470 RID: 29808 RVA: 0x00101E90 File Offset: 0x00100090
		private void OnRevertClicked()
		{
			base.HideAndDestroy();
			BaseAxieData axie = this._viewData.model.Axie;
			Part morphedPart = this._viewData.model.PartData.FromPart;
			Part part2 = axie.parts.FirstOrDefault((Part part) => part.type == morphedPart.type);
			CardInfo cardInfo = Locators.DataSystem.Get<CardInfos>(null).Get(part2.abilityStageId);
			this._viewData.Complete(cardInfo);
		}

		// Token: 0x06007471 RID: 29809 RVA: 0x00101F0E File Offset: 0x0010010E
		private void OnSearchChanged(string _)
		{
			this._filter.GetRuleAndModify<CardFilterByKeyword>().keyword = this.InputSearch.text;
			this._filter.Apply();
			this.UpdateScrollView();
		}

		// Token: 0x06007472 RID: 29810 RVA: 0x00101F40 File Offset: 0x00100140
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			CardView component = viewItem.GetComponent<CardView>();
			int index = viewItem.Index;
			CardInfo cardInfo = this._filter.Get(index);
			bool flag = this._viewData.model.Axie.IsOriginalPart(cardInfo.ToPart());
			component.SetCardInfo(cardInfo, new CardViewOptions
			{
				isMorphed = !flag,
				axieType = AxieType.ronin.ToString(),
				skin = this._viewData.model.PartData.FromPart.skin
			});
		}

		// Token: 0x06007473 RID: 29811 RVA: 0x00101FD0 File Offset: 0x001001D0
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			base.HideAndDestroy();
			CardInfo cardInfo = this._filter.Get(viewItem.Index);
			this._viewData.Complete(cardInfo);
		}

		// Token: 0x040030F0 RID: 12528
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040030F1 RID: 12529
		private MetamorphCardPickerPopup.ViewData _viewData;

		// Token: 0x040030F2 RID: 12530
		private DataFilter<CardInfo> _filter = new DataFilter<CardInfo>();

		// Token: 0x02000D0C RID: 3340
		public class ViewData
		{
			// Token: 0x06007475 RID: 29813 RVA: 0x00102014 File Offset: 0x00100214
			public Task<CardInfo> WaitForResult()
			{
				MetamorphCardPickerPopup.ViewData.<WaitForResult>d__3 <WaitForResult>d__;
				<WaitForResult>d__.<>t__builder = AsyncTaskMethodBuilder<CardInfo>.Create();
				<WaitForResult>d__.<>4__this = this;
				<WaitForResult>d__.<>1__state = -1;
				<WaitForResult>d__.<>t__builder.Start<MetamorphCardPickerPopup.ViewData.<WaitForResult>d__3>(ref <WaitForResult>d__);
				return <WaitForResult>d__.<>t__builder.Task;
			}

			// Token: 0x06007476 RID: 29814 RVA: 0x00102057 File Offset: 0x00100257
			public void Complete(CardInfo cardInfo)
			{
				this.resultCardInfo = cardInfo;
				this.isCompleted = true;
			}

			// Token: 0x040030F3 RID: 12531
			public MetamorphDetailView.Model model;

			// Token: 0x040030F4 RID: 12532
			private bool isCompleted;

			// Token: 0x040030F5 RID: 12533
			private CardInfo resultCardInfo;
		}
	}
}
