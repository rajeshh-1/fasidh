using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B0F RID: 2831
	public class AxieFilterByPartView : IAxieFilterView
	{
		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06006945 RID: 26949 RVA: 0x000DA910 File Offset: 0x000D8B10
		public RectTransform TFParts
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06006946 RID: 26950 RVA: 0x000DA91E File Offset: 0x000D8B1E
		public ComponentLinker PrefabPart
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(1);
			}
		}

		// Token: 0x06006947 RID: 26951 RVA: 0x000DA92C File Offset: 0x000D8B2C
		public AxieFilterByPartView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x06006948 RID: 26952 RVA: 0x000DA950 File Offset: 0x000D8B50
		public void Init()
		{
			for (int i = 0; i < 6; i++)
			{
				AxieFilterByPartView.PartSlot partSlot = new AxieFilterByPartView.PartSlot(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabPart, this.TFParts));
				int index = i;
				partSlot.ButtonAdd.onClick.AddListener(delegate
				{
					this.OnAddSlotClicked(index);
				});
				partSlot.ButtonRemove.onClick.AddListener(delegate
				{
					this.OnRemoveSlotClicked(index);
				});
				this._slots.Add(partSlot);
			}
			this.PrefabPart.gameObject.SetActive(false);
		}

		// Token: 0x06006949 RID: 26953 RVA: 0x000DA9EC File Offset: 0x000D8BEC
		public void UpdateView()
		{
			AxieFilterByCards axieFilterByCards = this._filter.EnsureRule<AxieFilterByCards>();
			int count = axieFilterByCards.cardInfos.Count;
			for (int i = 0; i < this._slots.Count; i++)
			{
				AxieFilterByPartView.PartSlot partSlot = this._slots[i];
				CardInfo cardInfo = axieFilterByCards.cardInfos.SafeGet(i);
				bool flag = i == count;
				bool flag2 = cardInfo != null;
				partSlot.TfGroupActive.gameObject.SetActive(flag2);
				partSlot.TfGroupAdd.gameObject.SetActive(flag);
				partSlot.TfGroupInactive.gameObject.SetActive(!flag && !flag2);
				if (cardInfo != null)
				{
					partSlot.CardView.SetCardInfo(cardInfo, null);
					partSlot.ImgPart.sprite = cardInfo.partType.GetGoldenSprite();
				}
			}
		}

		// Token: 0x0600694A RID: 26954 RVA: 0x000DAAC0 File Offset: 0x000D8CC0
		private void OnAddSlotClicked(int slotIndex)
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/PartFilter", LayerType.Popup, ViewTransitionType.Active, null, new PartFilterView.ViewData
			{
				onSelected = delegate(CardInfo cardInfo)
				{
					this._filter.GetRuleAndModify<AxieFilterByCards>().cardInfos.Add(cardInfo);
					this._filter.Apply();
					this.UpdateView();
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600694B RID: 26955 RVA: 0x000DAB03 File Offset: 0x000D8D03
		private void OnRemoveSlotClicked(int slotIndex)
		{
			this._filter.GetRuleAndModify<AxieFilterByCards>().cardInfos.RemoveAt(slotIndex);
			this._filter.Apply();
			this.UpdateView();
		}

		// Token: 0x0600694C RID: 26956 RVA: 0x000DAB2D File Offset: 0x000D8D2D
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByCards>();
			this._filter.GetRuleAndModify<AxieFilterByCards>();
		}

		// Token: 0x0600694D RID: 26957 RVA: 0x000DAB46 File Offset: 0x000D8D46
		public bool IsDirty()
		{
			return this._filter.EnsureRule<AxieFilterByCards>().cardInfos.Count > 0;
		}

		// Token: 0x040029E8 RID: 10728
		private const int kTotalPart = 6;

		// Token: 0x040029E9 RID: 10729
		private readonly ComponentLinker _linker;

		// Token: 0x040029EA RID: 10730
		private readonly DataFilter<AxieData> _filter;

		// Token: 0x040029EB RID: 10731
		private readonly List<AxieFilterByPartView.PartSlot> _slots = new List<AxieFilterByPartView.PartSlot>();

		// Token: 0x02000B10 RID: 2832
		private class PartSlot
		{
			// Token: 0x0600694F RID: 26959 RVA: 0x000DAB8A File Offset: 0x000D8D8A
			public PartSlot(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170011F3 RID: 4595
			// (get) Token: 0x06006950 RID: 26960 RVA: 0x000DAB99 File Offset: 0x000D8D99
			public Button ButtonAdd
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x170011F4 RID: 4596
			// (get) Token: 0x06006951 RID: 26961 RVA: 0x000DABA7 File Offset: 0x000D8DA7
			public Button ButtonRemove
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x170011F5 RID: 4597
			// (get) Token: 0x06006952 RID: 26962 RVA: 0x000DABB5 File Offset: 0x000D8DB5
			public CardView CardView
			{
				get
				{
					return this._linker.UnsafeGet<CardView>(2);
				}
			}

			// Token: 0x170011F6 RID: 4598
			// (get) Token: 0x06006953 RID: 26963 RVA: 0x000DABC3 File Offset: 0x000D8DC3
			public Image ImgPart
			{
				get
				{
					return this._linker.UnsafeGet<Image>(3);
				}
			}

			// Token: 0x170011F7 RID: 4599
			// (get) Token: 0x06006954 RID: 26964 RVA: 0x000DABD1 File Offset: 0x000D8DD1
			public RectTransform TfGroupActive
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(4);
				}
			}

			// Token: 0x170011F8 RID: 4600
			// (get) Token: 0x06006955 RID: 26965 RVA: 0x000DABDF File Offset: 0x000D8DDF
			public RectTransform TfGroupInactive
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(5);
				}
			}

			// Token: 0x170011F9 RID: 4601
			// (get) Token: 0x06006956 RID: 26966 RVA: 0x000DABED File Offset: 0x000D8DED
			public RectTransform TfGroupAdd
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x040029EC RID: 10732
			private ComponentLinker _linker;
		}
	}
}
