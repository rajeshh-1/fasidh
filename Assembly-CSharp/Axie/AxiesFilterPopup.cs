using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B15 RID: 2837
	public class AxiesFilterPopup : BaseUIView
	{
		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06006979 RID: 27001 RVA: 0x000DB030 File Offset: 0x000D9230
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x0600697A RID: 27002 RVA: 0x000DB03E File Offset: 0x000D923E
		public Button BtnClear
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600697B RID: 27003 RVA: 0x000DB04C File Offset: 0x000D924C
		public TextMeshProUGUI TextTotalAxie
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600697C RID: 27004 RVA: 0x000DB05A File Offset: 0x000D925A
		public ComponentLinker LinkerPart
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x0600697D RID: 27005 RVA: 0x000DB068 File Offset: 0x000D9268
		public ComponentLinker LinkerCollection
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(4);
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x0600697E RID: 27006 RVA: 0x000DB076 File Offset: 0x000D9276
		public ComponentLinker LinkerAxieType
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(5);
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x0600697F RID: 27007 RVA: 0x000DB084 File Offset: 0x000D9284
		public ComponentLinker LinkerPureness
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(6);
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06006980 RID: 27008 RVA: 0x000DB092 File Offset: 0x000D9292
		public ComponentLinker LinkerClass
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(7);
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06006981 RID: 27009 RVA: 0x000DB0A0 File Offset: 0x000D92A0
		public ComponentLinker LinkerEquipment
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(8);
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06006982 RID: 27010 RVA: 0x000DB0AE File Offset: 0x000D92AE
		public ComponentLinker LinkerStatus
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(9);
			}
		}

		// Token: 0x06006983 RID: 27011 RVA: 0x000DB0BD File Offset: 0x000D92BD
		private void Awake()
		{
			this.BtnClose.onClick.AddListener(new UnityAction(this.OnCloseClicked));
			this.BtnClear.onClick.AddListener(new UnityAction(this.OnClearClicked));
		}

		// Token: 0x06006984 RID: 27012 RVA: 0x000DB0F7 File Offset: 0x000D92F7
		private void OnDestroy()
		{
			DataFilter<AxieData> filter = this._filter;
			filter.OnChange = (Action)Delegate.Remove(filter.OnChange, new Action(this.OnFilterChanged));
			this._filterData.isFiltering = true;
		}

		// Token: 0x06006985 RID: 27013 RVA: 0x000DB12C File Offset: 0x000D932C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._filterData = (MyAxiesView.FilterData)initData;
			this._filter = this._filterData.dataFilter;
			DataFilter<AxieData> filter = this._filter;
			filter.OnChange = (Action)Delegate.Combine(filter.OnChange, new Action(this.OnFilterChanged));
			this._filterViews.Add(new AxieFilterByPartView(this.LinkerPart, this._filter));
			this._filterViews.Add(new AxieFilterByCollectionView(this.LinkerCollection, this._filter));
			this._filterViews.Add(new AxieFilterByAxieTypeView(this.LinkerAxieType, this._filter));
			this._filterViews.Add(new AxieFilterByClassView(this.LinkerClass, this._filter));
			this._filterViews.Add(new AxieFilterByPurenessView(this.LinkerPureness, this._filter));
			this._filterViews.Add(new AxieFilterByEquipmentView(this.LinkerEquipment, this._filter));
			this._filterViews.Add(new AxieFilterByStatusView(this.LinkerStatus, this._filter));
			this._filterViews.ForEach(delegate(IAxieFilterView view)
			{
				view.Init();
			});
			this._filterViews.ForEach(delegate(IAxieFilterView view)
			{
				view.UpdateView();
			});
			this.OnFilterChanged();
		}

		// Token: 0x06006986 RID: 27014 RVA: 0x000DB2A4 File Offset: 0x000D94A4
		private void OnFilterChanged()
		{
			this.TextTotalAxie.text = I2L.axie_found.Replace("{number}", this._filter.FilteredItems.Count.ToString());
		}

		// Token: 0x06006987 RID: 27015 RVA: 0x000DB2E3 File Offset: 0x000D94E3
		private void OnCloseClicked()
		{
			this._filterData.isFiltering = this._filterViews.Any((IAxieFilterView view) => view.IsDirty());
			base.HideAndDestroy();
		}

		// Token: 0x06006988 RID: 27016 RVA: 0x000DB320 File Offset: 0x000D9520
		private void OnClearClicked()
		{
			this._filterViews.ForEach(delegate(IAxieFilterView view)
			{
				view.Clear();
			});
			this._filter.Apply();
			this._filterViews.ForEach(delegate(IAxieFilterView view)
			{
				view.UpdateView();
			});
			this._filterData.isFiltering = false;
		}

		// Token: 0x040029F4 RID: 10740
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040029F5 RID: 10741
		private MyAxiesView.FilterData _filterData;

		// Token: 0x040029F6 RID: 10742
		private DataFilter<AxieData> _filter;

		// Token: 0x040029F7 RID: 10743
		private List<IAxieFilterView> _filterViews = new List<IAxieFilterView>();

		// Token: 0x02000B16 RID: 2838
		public class ViewData
		{
			// Token: 0x040029F8 RID: 10744
			public DataFilter<AxieData> dataFilter;
		}
	}
}
