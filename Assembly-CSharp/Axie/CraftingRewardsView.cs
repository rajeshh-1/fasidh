using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UIManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Axie
{
	// Token: 0x02000A7C RID: 2684
	public class CraftingRewardsView : BaseUIView
	{
		// Token: 0x06006641 RID: 26177 RVA: 0x000CED60 File Offset: 0x000CCF60
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (CraftingRewardsView.ViewData)initData;
			this.SelectShowingItemInfo();
			this.canvasGroupButtonClose.alpha = 0f;
			this.animator.Play(this.showingItemInfo.animName);
			this.animState = CraftingRewardsView.AnimState.Rolling;
			Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = true;
		}

		// Token: 0x06006642 RID: 26178 RVA: 0x000CEDBC File Offset: 0x000CCFBC
		private void SelectShowingItemInfo()
		{
			List<Rarity> list = this.viewData.items.Select(delegate(UserItem userItem)
			{
				Axie.ItemInfo itemInfo;
				Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(userItem.itemID, out itemInfo);
				return itemInfo.rarity;
			}).Distinct<Rarity>().ToList<Rarity>();
			for (int i = 0; i < this.itemInfos.Count; i++)
			{
				if (list.Contains(this.itemInfos[i].rarity))
				{
					this.showingItemInfo = this.itemInfos[i];
					break;
				}
			}
			if (this.showingItemInfo == null)
			{
				this.showingItemInfo = this.itemInfos.Last<CraftingRewardsView.ItemInfo>();
			}
		}

		// Token: 0x06006643 RID: 26179 RVA: 0x000CEE5F File Offset: 0x000CD05F
		public void PlaySFX()
		{
			UnitySingleton<AudioManager>.instance.PlaySfxSound(this.showingItemInfo.soundName, null);
		}

		// Token: 0x06006644 RID: 26180 RVA: 0x000CEE78 File Offset: 0x000CD078
		public void SpawnItems()
		{
			List<Vector2> itemTargetPositions = this.GetItemTargetPositions(this.viewData.items.Count);
			this.sequenceAnim = DOTween.Sequence();
			for (int i = 0; i < this.viewData.items.Count; i++)
			{
				Axie.ItemInfo item;
				Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this.viewData.items[i].itemID, out item);
				CraftingRewardItemView prefab = this.GetPrefab(item);
				CraftingRewardItemView craftItemView = UnityEngine.Object.Instantiate<CraftingRewardItemView>(prefab, this.visualInfo.tfContent);
				RectTransform rt = craftItemView.GetComponent<RectTransform>();
				craftItemView.itemView.Setup(this.viewData.items[i]);
				float atPosition = (float)i * this.visualInfo.delayTimePerItem;
				this.sequenceAnim.Insert(atPosition, rt.DOAnchorPos(itemTargetPositions[i], this.visualInfo.itemTransitionTime, false).OnStart(delegate
				{
					craftItemView.gameObject.SetActive(true);
					rt.anchoredPosition = Vector2.zero;
				}));
			}
			this.sequenceAnim.Append(this.canvasGroupButtonClose.DOFade(1f, 0.25f));
			this.animState = CraftingRewardsView.AnimState.SpawningItems;
			this.sequenceAnim.OnComplete(delegate
			{
				this.animState = CraftingRewardsView.AnimState.Done;
			});
		}

		// Token: 0x06006645 RID: 26181 RVA: 0x000CEFD8 File Offset: 0x000CD1D8
		private void SpawnItemsImmediately()
		{
			this.animState = CraftingRewardsView.AnimState.SpawningItems;
			List<Vector2> itemTargetPositions = this.GetItemTargetPositions(this.viewData.items.Count);
			for (int i = 0; i < this.viewData.items.Count; i++)
			{
				Axie.ItemInfo item;
				Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this.viewData.items[i].itemID, out item);
				CraftingRewardItemView craftingRewardItemView = UnityEngine.Object.Instantiate<CraftingRewardItemView>(this.GetPrefab(item), this.visualInfo.tfContent);
				RectTransform component = craftingRewardItemView.GetComponent<RectTransform>();
				craftingRewardItemView.itemView.Setup(this.viewData.items[i]);
				craftingRewardItemView.gameObject.SetActive(true);
				component.anchoredPosition = itemTargetPositions[i];
			}
			Sequence s = DOTween.Sequence();
			s.AppendInterval(this.visualInfo.itemAnimTime);
			s.Join(this.canvasGroupButtonClose.DOFade(1f, 0.25f));
			s.AppendCallback(delegate
			{
				this.animState = CraftingRewardsView.AnimState.Done;
			});
		}

		// Token: 0x06006646 RID: 26182 RVA: 0x000CF0E1 File Offset: 0x000CD2E1
		public void OnUserTap()
		{
			if (this.animState == CraftingRewardsView.AnimState.Rolling)
			{
				this.animator.Play(this.skipAnimName);
				this.SpawnItemsImmediately();
				return;
			}
			if (this.animState == CraftingRewardsView.AnimState.SpawningItems)
			{
				this.sequenceAnim.Complete(true);
				return;
			}
			this.Close();
		}

		// Token: 0x06006647 RID: 26183 RVA: 0x000CF11F File Offset: 0x000CD31F
		public void Close()
		{
			base.HideAndDestroy(ViewTransitionType.None, 0f);
			Action onHide = this.viewData.onHide;
			if (onHide != null)
			{
				onHide();
			}
			Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = false;
		}

		// Token: 0x06006648 RID: 26184 RVA: 0x000CF154 File Offset: 0x000CD354
		private List<Vector2> GetItemTargetPositions(int total)
		{
			List<Vector2> list = new List<Vector2>();
			int num = 0;
			for (int i = 1; i <= 4; i++)
			{
				num = Mathf.CeilToInt((float)total / (float)i);
				if (num <= this.visualInfo.maxItemPerLine)
				{
					break;
				}
			}
			int num2 = Mathf.CeilToInt((float)total / (float)num);
			for (int j = 0; j < num; j++)
			{
				float num3 = (float)(Mathf.Min(num, total - j * num) - 1) / 2f;
				float num4 = (float)(num2 - 1) / 2f;
				Vector2 a = new Vector2(-num3 * this.visualInfo.horizontalSpacing, num4 * this.visualInfo.verticalSpacing);
				for (int k = 0; k < num; k++)
				{
					if (j * num + k < total)
					{
						list.Add(a + new Vector2((float)k * this.visualInfo.horizontalSpacing, (float)(-(float)j) * this.visualInfo.verticalSpacing));
					}
				}
			}
			return list;
		}

		// Token: 0x06006649 RID: 26185 RVA: 0x000CF244 File Offset: 0x000CD444
		private CraftingRewardItemView GetPrefab(Axie.ItemInfo item)
		{
			if (item.category == ItemCategory.Special)
			{
				CraftingRewardItemView result;
				if (this.IsRune(item) && this.TryGetItemInfo(CraftingRewardsView.ItemType.Rune, item.rarity, out result))
				{
					return result;
				}
				CraftingRewardItemView result2;
				if (this.IsCharm(item) && this.TryGetItemInfo(CraftingRewardsView.ItemType.Charm, item.rarity, out result2))
				{
					return result2;
				}
			}
			return this.itemInfos.Last<CraftingRewardsView.ItemInfo>().prefab;
		}

		// Token: 0x0600664A RID: 26186 RVA: 0x000CF2A4 File Offset: 0x000CD4A4
		private bool TryGetItemInfo(CraftingRewardsView.ItemType type, Rarity rarity, out CraftingRewardItemView prefab)
		{
			CraftingRewardsView.ItemInfo itemInfo = this.itemInfos.Find((CraftingRewardsView.ItemInfo item) => item.type == type && item.rarity == rarity);
			prefab = ((itemInfo != null) ? itemInfo.prefab : null);
			return prefab != null;
		}

		// Token: 0x0600664B RID: 26187 RVA: 0x000CF2F4 File Offset: 0x000CD4F4
		private bool IsRune(Axie.ItemInfo item)
		{
			return Locator<DataSystem>.Instance.Get<RuneInfos>(null).Any((RuneInfo info) => info.itemId == item.id);
		}

		// Token: 0x0600664C RID: 26188 RVA: 0x000CF32C File Offset: 0x000CD52C
		private bool IsCharm(Axie.ItemInfo item)
		{
			return Locator<DataSystem>.Instance.Get<CharmInfos>(null).Any((CharmInfo info) => info.itemId == item.id);
		}

		// Token: 0x0600664D RID: 26189 RVA: 0x000CF362 File Offset: 0x000CD562
		public void PauseParticleBG()
		{
			this.particleBGs.ForEach(delegate(ParticleSystem particle)
			{
				particle.Pause(false);
			});
		}

		// Token: 0x0400276E RID: 10094
		[SerializeField]
		private List<CraftingRewardsView.ItemInfo> itemInfos;

		// Token: 0x0400276F RID: 10095
		[SerializeField]
		private CraftingRewardsView.VisualInfo visualInfo;

		// Token: 0x04002770 RID: 10096
		[SerializeField]
		private string skipAnimName;

		// Token: 0x04002771 RID: 10097
		[SerializeField]
		private Animator animator;

		// Token: 0x04002772 RID: 10098
		[SerializeField]
		private CanvasGroup canvasGroupButtonClose;

		// Token: 0x04002773 RID: 10099
		[SerializeField]
		private List<ParticleSystem> particleBGs;

		// Token: 0x04002774 RID: 10100
		private CraftingRewardsView.ViewData viewData;

		// Token: 0x04002775 RID: 10101
		private Sequence sequenceAnim;

		// Token: 0x04002776 RID: 10102
		private CraftingRewardsView.AnimState animState;

		// Token: 0x04002777 RID: 10103
		private CraftingRewardsView.ItemInfo showingItemInfo;

		// Token: 0x02000A7D RID: 2685
		public class ViewData
		{
			// Token: 0x04002778 RID: 10104
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x04002779 RID: 10105
			public Action onHide;
		}

		// Token: 0x02000A7E RID: 2686
		public enum ItemType
		{
			// Token: 0x0400277B RID: 10107
			Rune,
			// Token: 0x0400277C RID: 10108
			Charm,
			// Token: 0x0400277D RID: 10109
			Other
		}

		// Token: 0x02000A7F RID: 2687
		[Serializable]
		public class ItemInfo
		{
			// Token: 0x0400277E RID: 10110
			public CraftingRewardsView.ItemType type;

			// Token: 0x0400277F RID: 10111
			public Rarity rarity;

			// Token: 0x04002780 RID: 10112
			public CraftingRewardItemView prefab;

			// Token: 0x04002781 RID: 10113
			public string soundName;

			// Token: 0x04002782 RID: 10114
			public string animName;
		}

		// Token: 0x02000A80 RID: 2688
		[Serializable]
		public class VisualInfo
		{
			// Token: 0x04002783 RID: 10115
			public int maxItemPerLine;

			// Token: 0x04002784 RID: 10116
			public float horizontalSpacing;

			// Token: 0x04002785 RID: 10117
			public float verticalSpacing;

			// Token: 0x04002786 RID: 10118
			public float delayTimePerItem;

			// Token: 0x04002787 RID: 10119
			public float itemTransitionTime;

			// Token: 0x04002788 RID: 10120
			public float itemAnimTime;

			// Token: 0x04002789 RID: 10121
			public Transform tfContent;
		}

		// Token: 0x02000A81 RID: 2689
		public enum AnimState
		{
			// Token: 0x0400278B RID: 10123
			Rolling,
			// Token: 0x0400278C RID: 10124
			SpawningItems,
			// Token: 0x0400278D RID: 10125
			Done
		}
	}
}
