using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D75 RID: 3445
	public class GauntletNodeChestView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060076AD RID: 30381 RVA: 0x00108161 File Offset: 0x00106361
		public RectTransform TfRewardGroup
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060076AE RID: 30382 RVA: 0x0010816F File Offset: 0x0010636F
		public ComponentLinker PrefabRewardItem
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(1);
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060076AF RID: 30383 RVA: 0x0010817D File Offset: 0x0010637D
		public Image ImgChestIcon
		{
			get
			{
				return this._linker.UnsafeGet<Image>(2);
			}
		}

		// Token: 0x060076B0 RID: 30384 RVA: 0x0010818B File Offset: 0x0010638B
		private void Awake()
		{
			this.PrefabRewardItem.gameObject.SetActive(false);
		}

		// Token: 0x060076B1 RID: 30385 RVA: 0x001081A0 File Offset: 0x001063A0
		public void SetReward(GauntletRewardInfo reward)
		{
			if (this._poolRewardItem == null)
			{
				this._poolRewardItem = new MonoPool<ComponentLinker>(() => UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabRewardItem, this.TfRewardGroup));
			}
			this._poolRewardItem.ReleaseActiveItems();
			this.TfRewardGroup.gameObject.SetActive(false);
			foreach (ItemPackEntry itemPackEntry in reward.GetRewardItems())
			{
				new GauntletNodeChestView.RewardItemView(this._poolRewardItem.Get()).SetItem(itemPackEntry.Item(), itemPackEntry.minQuantity);
			}
			if (reward.chestIcon.IsOk())
			{
				this.ImgChestIcon.LoadSpriteAsync(reward.chestIcon, null);
			}
		}

		// Token: 0x060076B2 RID: 30386 RVA: 0x00108268 File Offset: 0x00106468
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.TfRewardGroup.gameObject.SetActive(true);
		}

		// Token: 0x060076B3 RID: 30387 RVA: 0x0010827B File Offset: 0x0010647B
		public void OnPointerExit(PointerEventData eventData)
		{
			this.TfRewardGroup.gameObject.SetActive(false);
		}

		// Token: 0x040031ED RID: 12781
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040031EE RID: 12782
		private MonoPool<ComponentLinker> _poolRewardItem;

		// Token: 0x02000D76 RID: 3446
		private class RewardItemView
		{
			// Token: 0x170014A8 RID: 5288
			// (get) Token: 0x060076B6 RID: 30390 RVA: 0x001082A1 File Offset: 0x001064A1
			public Image ImgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x170014A9 RID: 5289
			// (get) Token: 0x060076B7 RID: 30391 RVA: 0x001082AF File Offset: 0x001064AF
			public TextMeshProUGUI TextQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x170014AA RID: 5290
			// (get) Token: 0x060076B8 RID: 30392 RVA: 0x001082BD File Offset: 0x001064BD
			public TooltipSource Tooltip
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(2);
				}
			}

			// Token: 0x060076B9 RID: 30393 RVA: 0x001082CB File Offset: 0x001064CB
			public RewardItemView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x060076BA RID: 30394 RVA: 0x001082DC File Offset: 0x001064DC
			public void SetItem(ItemInfo item, int quantity)
			{
				this.ImgIcon.gameObject.SetActive(true);
				this.TextQuantity.gameObject.SetActive(true);
				this.ImgIcon.LoadSpriteAsync(item.image, null);
				this.TextQuantity.text = quantity.ToString();
				this.Tooltip.staticText = item.id;
			}

			// Token: 0x040031EF RID: 12783
			private ComponentLinker _linker;
		}
	}
}
