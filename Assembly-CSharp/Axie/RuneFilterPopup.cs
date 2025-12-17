using System;
using System.Collections.Generic;
using Axie.RuneFilter;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C4F RID: 3151
	public class RuneFilterPopup : BaseUIView
	{
		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x06006FFC RID: 28668 RVA: 0x000F1D2A File Offset: 0x000EFF2A
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x06006FFD RID: 28669 RVA: 0x000F1D38 File Offset: 0x000EFF38
		public Button BtnClear
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06006FFE RID: 28670 RVA: 0x000F1D46 File Offset: 0x000EFF46
		public TextMeshProUGUI TextTotal
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06006FFF RID: 28671 RVA: 0x000F1D54 File Offset: 0x000EFF54
		public ComponentLinker LinkerRarityCommon
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x06007000 RID: 28672 RVA: 0x000F1D62 File Offset: 0x000EFF62
		public ComponentLinker LinkerRarityRare
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(4);
			}
		}

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06007001 RID: 28673 RVA: 0x000F1D70 File Offset: 0x000EFF70
		public ComponentLinker LinkerRarityEpic
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(5);
			}
		}

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06007002 RID: 28674 RVA: 0x000F1D7E File Offset: 0x000EFF7E
		public ComponentLinker LinkerRarityMystic
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(6);
			}
		}

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06007003 RID: 28675 RVA: 0x000F1D8C File Offset: 0x000EFF8C
		public ComponentLinker LinkerCrafting
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(7);
			}
		}

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06007004 RID: 28676 RVA: 0x000F1D9A File Offset: 0x000EFF9A
		public ComponentLinker LinkerOwning
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(8);
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06007005 RID: 28677 RVA: 0x000F1DA8 File Offset: 0x000EFFA8
		public ComponentLinker LinkerRonin
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(9);
			}
		}

		// Token: 0x06007006 RID: 28678 RVA: 0x000F1DB7 File Offset: 0x000EFFB7
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnClear.AddClickListener(new UnityAction(this.OnClearClicked));
		}

		// Token: 0x06007007 RID: 28679 RVA: 0x000F1DE8 File Offset: 0x000EFFE8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (RuneFilterPopup.ViewData)initData;
			DataFilter<RuneInfo> filter = this._viewData.filter;
			filter.OnChange = (Action)Delegate.Combine(filter.OnChange, new Action(this.UpdateTextTotal));
			this._subViews.Add(new RuneFilter_RaritySubView(this.LinkerRarityCommon, this._viewData.filter, Rarity.Common));
			this._subViews.Add(new RuneFilter_RaritySubView(this.LinkerRarityRare, this._viewData.filter, Rarity.Rare));
			this._subViews.Add(new RuneFilter_RaritySubView(this.LinkerRarityEpic, this._viewData.filter, Rarity.Epic));
			this._subViews.Add(new RuneFilter_RaritySubView(this.LinkerRarityMystic, this._viewData.filter, Rarity.Mystic));
			this._subViews.Add(new RuneFilter_CraftingSubView(this.LinkerCrafting, this._viewData.filter));
			this._subViews.Add(new RuneFilter_RoninSubView(this.LinkerRonin, this._viewData.filter));
			if (this._viewData.showOwningGroup)
			{
				this._subViews.Add(new RuneFilter_OwningSubView(this.LinkerOwning, this._viewData.filter));
			}
			else
			{
				this.LinkerOwning.gameObject.SetActive(false);
			}
			this.UpdateTextTotal();
		}

		// Token: 0x06007008 RID: 28680 RVA: 0x000F1F45 File Offset: 0x000F0145
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			DataFilter<RuneInfo> filter = this._viewData.filter;
			filter.OnChange = (Action)Delegate.Remove(filter.OnChange, new Action(this.UpdateTextTotal));
		}

		// Token: 0x06007009 RID: 28681 RVA: 0x000F1F7C File Offset: 0x000F017C
		private void UpdateTextTotal()
		{
			this.TextTotal.text = I2L.number_rune_found.Replace("{number}", this._viewData.filter.Count.ToString());
		}

		// Token: 0x0600700A RID: 28682 RVA: 0x000F1FBC File Offset: 0x000F01BC
		private void OnClearClicked()
		{
			this._viewData.filter.GetRulesAndModify().ForEach(delegate(DataFilterRule<RuneInfo> rule)
			{
				IRuneFilterToggle runeFilterToggle = rule as IRuneFilterToggle;
				if (runeFilterToggle != null)
				{
					runeFilterToggle.Reset();
				}
			});
			this._viewData.filter.GetRuleAndModify<RuneFilterByUpgradable>().Reset();
			this._viewData.filter.Apply();
			this._subViews.ForEach(delegate(IRuneFilterSubView subView)
			{
				subView.UpdateUI();
			});
		}

		// Token: 0x04002E49 RID: 11849
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002E4A RID: 11850
		private RuneFilterPopup.ViewData _viewData;

		// Token: 0x04002E4B RID: 11851
		private List<IRuneFilterSubView> _subViews = new List<IRuneFilterSubView>();

		// Token: 0x02000C50 RID: 3152
		public class ViewData
		{
			// Token: 0x04002E4C RID: 11852
			public DataFilter<RuneInfo> filter;

			// Token: 0x04002E4D RID: 11853
			public bool showOwningGroup = true;
		}
	}
}
