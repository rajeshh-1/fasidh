using System;
using System.Collections.Generic;
using Axie.CharmFilter;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B89 RID: 2953
	public class CharmFilterPopup : BaseUIView
	{
		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06006C30 RID: 27696 RVA: 0x000E43FC File Offset: 0x000E25FC
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06006C31 RID: 27697 RVA: 0x000E440A File Offset: 0x000E260A
		public Button BtnClear
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06006C32 RID: 27698 RVA: 0x000E4418 File Offset: 0x000E2618
		public TextMeshProUGUI TextTotal
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06006C33 RID: 27699 RVA: 0x000E4426 File Offset: 0x000E2626
		public ComponentLinker LinkerRarityCommon
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06006C34 RID: 27700 RVA: 0x000E4434 File Offset: 0x000E2634
		public ComponentLinker LinkerRarityRare
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(4);
			}
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06006C35 RID: 27701 RVA: 0x000E4442 File Offset: 0x000E2642
		public ComponentLinker LinkerRarityEpic
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(5);
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06006C36 RID: 27702 RVA: 0x000E4450 File Offset: 0x000E2650
		public ComponentLinker LinkerRarityMystic
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(6);
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06006C37 RID: 27703 RVA: 0x000E445E File Offset: 0x000E265E
		public ComponentLinker LinkerCrafting
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(7);
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06006C38 RID: 27704 RVA: 0x000E446C File Offset: 0x000E266C
		public ComponentLinker LinkerOwning
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(8);
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06006C39 RID: 27705 RVA: 0x000E447A File Offset: 0x000E267A
		public ComponentLinker LinkerRonin
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(9);
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06006C3A RID: 27706 RVA: 0x000E4489 File Offset: 0x000E2689
		public ComponentLinker LinkerOldRarity
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(10);
			}
		}

		// Token: 0x06006C3B RID: 27707 RVA: 0x000E4498 File Offset: 0x000E2698
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnClear.AddClickListener(new UnityAction(this.OnClearClicked));
		}

		// Token: 0x06006C3C RID: 27708 RVA: 0x000E44C8 File Offset: 0x000E26C8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (CharmFilterPopup.ViewData)initData;
			DataFilter<CharmInfo> filter = this._viewData.filter;
			filter.OnChange = (Action)Delegate.Combine(filter.OnChange, new Action(this.UpdateTextTotal));
			this._subViews.Add(new CharmFilter_OldRaritySubView(this.LinkerOldRarity, this._viewData.filter));
			this._subViews.Add(new CharmFilter_CraftingSubView(this.LinkerCrafting, this._viewData.filter));
			this._subViews.Add(new CharmFilter_RoninSubView(this.LinkerRonin, this._viewData.filter));
			if (this._viewData.showOwningGroup)
			{
				this._subViews.Add(new CharmFilter_OwningSubView(this.LinkerOwning, this._viewData.filter));
			}
			else
			{
				this.LinkerOwning.gameObject.SetActive(false);
			}
			this.UpdateTextTotal();
		}

		// Token: 0x06006C3D RID: 27709 RVA: 0x000E45BE File Offset: 0x000E27BE
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			DataFilter<CharmInfo> filter = this._viewData.filter;
			filter.OnChange = (Action)Delegate.Remove(filter.OnChange, new Action(this.UpdateTextTotal));
		}

		// Token: 0x06006C3E RID: 27710 RVA: 0x000E45F4 File Offset: 0x000E27F4
		private void UpdateTextTotal()
		{
			this.TextTotal.text = I2L.number_charm_found.Replace("{number}", this._viewData.filter.Count.ToString());
		}

		// Token: 0x06006C3F RID: 27711 RVA: 0x000E4634 File Offset: 0x000E2834
		private void OnClearClicked()
		{
			this._viewData.filter.GetRulesAndModify().ForEach(delegate(DataFilterRule<CharmInfo> rule)
			{
				ICharmFilterToggle charmFilterToggle = rule as ICharmFilterToggle;
				if (charmFilterToggle != null)
				{
					charmFilterToggle.Reset();
				}
			});
			this._viewData.filter.Apply();
			this._subViews.ForEach(delegate(ICharmFilterSubView subView)
			{
				subView.UpdateUI();
			});
		}

		// Token: 0x04002BA0 RID: 11168
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002BA1 RID: 11169
		private CharmFilterPopup.ViewData _viewData;

		// Token: 0x04002BA2 RID: 11170
		private List<ICharmFilterSubView> _subViews = new List<ICharmFilterSubView>();

		// Token: 0x02000B8A RID: 2954
		public class ViewData
		{
			// Token: 0x04002BA3 RID: 11171
			public DataFilter<CharmInfo> filter;

			// Token: 0x04002BA4 RID: 11172
			public bool showOwningGroup = true;
		}
	}
}
