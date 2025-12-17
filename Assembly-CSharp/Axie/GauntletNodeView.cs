using System;
using System.Collections.Generic;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D77 RID: 3447
	public class GauntletNodeView : ComponentLinker
	{
		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060076BB RID: 30395 RVA: 0x00108340 File Offset: 0x00106540
		private Image ImgNode
		{
			get
			{
				return base.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060076BC RID: 30396 RVA: 0x00108349 File Offset: 0x00106549
		private RectTransform TfRewardGroup
		{
			get
			{
				return base.UnsafeGet<RectTransform>(1);
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x060076BD RID: 30397 RVA: 0x00108352 File Offset: 0x00106552
		private ComponentLinker PrefabRewardItem
		{
			get
			{
				return base.UnsafeGet<ComponentLinker>(2);
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x060076BE RID: 30398 RVA: 0x0010835B File Offset: 0x0010655B
		public Image RewardBG
		{
			get
			{
				return base.UnsafeGet<Image>(3);
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x060076BF RID: 30399 RVA: 0x00108364 File Offset: 0x00106564
		public Image RewardPointer
		{
			get
			{
				return base.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x060076C0 RID: 30400 RVA: 0x0010836D File Offset: 0x0010656D
		private void Awake()
		{
			this.PrefabRewardItem.gameObject.SetActive(false);
		}

		// Token: 0x060076C1 RID: 30401 RVA: 0x00108380 File Offset: 0x00106580
		public void SetNodeSprite(Sprite sprite)
		{
			this.ImgNode.sprite = sprite;
		}

		// Token: 0x060076C2 RID: 30402 RVA: 0x00108390 File Offset: 0x00106590
		public void SetReward(List<GauntletRewardInfo> rewards)
		{
			this.TfRewardGroup.gameObject.SetActive(false);
			if (rewards == null || rewards.Count <= 0)
			{
				return;
			}
			if (this._poolRewardItem == null)
			{
				this._poolRewardItem = new MonoPool<ComponentLinker>(() => UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabRewardItem, this.TfRewardGroup));
			}
			this._poolRewardItem.ReleaseActiveItems();
			this.TfRewardGroup.gameObject.SetActive(true);
			if (rewards.Count == 1)
			{
				this.PopulateSingleReward(rewards[0], false);
				return;
			}
			if (rewards[0].GetRewardItems().Count == 1)
			{
				rewards.ForEach(delegate(GauntletRewardInfo reward)
				{
					this.PopulateSingleReward(reward, true);
				});
				return;
			}
			this.PopulateChestRewards(rewards);
		}

		// Token: 0x060076C3 RID: 30403 RVA: 0x00108444 File Offset: 0x00106644
		private void PopulateSingleReward(GauntletRewardInfo reward, bool withCondition = false)
		{
			foreach (ItemPackEntry itemPackEntry in reward.GetRewardItems())
			{
				ItemInfo item = itemPackEntry.Item();
				GauntletNodeView.RewardItemView rewardItemView = new GauntletNodeView.RewardItemView(this._poolRewardItem.Get());
				rewardItemView.LayoutGroup.childAlignment = TextAnchor.MiddleLeft;
				rewardItemView.SetItem(item, itemPackEntry.minQuantity);
				if (withCondition)
				{
					rewardItemView.SetLoseCondition(reward);
				}
			}
		}

		// Token: 0x060076C4 RID: 30404 RVA: 0x001084CC File Offset: 0x001066CC
		private void PopulateChestRewards(List<GauntletRewardInfo> rewards)
		{
			foreach (GauntletRewardInfo gauntletRewardInfo in rewards)
			{
				GauntletNodeView.RewardItemView rewardItemView = new GauntletNodeView.RewardItemView(this._poolRewardItem.Get());
				rewardItemView.LayoutGroup.childAlignment = TextAnchor.MiddleRight;
				rewardItemView.SetLoseCondition(gauntletRewardInfo);
				rewardItemView.Chest.gameObject.SetActive(true);
				rewardItemView.Chest.SetReward(gauntletRewardInfo);
			}
		}

		// Token: 0x040031F0 RID: 12784
		private MonoPool<ComponentLinker> _poolRewardItem;

		// Token: 0x040031F1 RID: 12785
		private List<GauntletRewardInfo> _gauntletRewrds;

		// Token: 0x02000D78 RID: 3448
		private class RewardItemView
		{
			// Token: 0x170014B0 RID: 5296
			// (get) Token: 0x060076C8 RID: 30408 RVA: 0x00108571 File Offset: 0x00106771
			public RectTransform TextLose
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x170014B1 RID: 5297
			// (get) Token: 0x060076C9 RID: 30409 RVA: 0x0010857F File Offset: 0x0010677F
			public Image ImgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x170014B2 RID: 5298
			// (get) Token: 0x060076CA RID: 30410 RVA: 0x0010858D File Offset: 0x0010678D
			public TextMeshProUGUI TextQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x170014B3 RID: 5299
			// (get) Token: 0x060076CB RID: 30411 RVA: 0x0010859B File Offset: 0x0010679B
			public TooltipSource Tooltip
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(3);
				}
			}

			// Token: 0x170014B4 RID: 5300
			// (get) Token: 0x060076CC RID: 30412 RVA: 0x001085A9 File Offset: 0x001067A9
			public GauntletNodeChestView Chest
			{
				get
				{
					return this._linker.UnsafeGet<GauntletNodeChestView>(4);
				}
			}

			// Token: 0x170014B5 RID: 5301
			// (get) Token: 0x060076CD RID: 30413 RVA: 0x001085B7 File Offset: 0x001067B7
			public HorizontalLayoutGroup LayoutGroup
			{
				get
				{
					return this._linker.UnsafeGet<HorizontalLayoutGroup>(5);
				}
			}

			// Token: 0x170014B6 RID: 5302
			// (get) Token: 0x060076CE RID: 30414 RVA: 0x001085C5 File Offset: 0x001067C5
			public RectTransform Lose0
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x170014B7 RID: 5303
			// (get) Token: 0x060076CF RID: 30415 RVA: 0x001085D3 File Offset: 0x001067D3
			public RectTransform Lose1
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(7);
				}
			}

			// Token: 0x060076D0 RID: 30416 RVA: 0x001085E4 File Offset: 0x001067E4
			public RewardItemView(ComponentLinker linker)
			{
				this._linker = linker;
				this.TextLose.gameObject.SetActive(false);
				this.TextQuantity.gameObject.SetActive(false);
				this.ImgIcon.gameObject.SetActive(false);
				this.Chest.gameObject.SetActive(false);
			}

			// Token: 0x060076D1 RID: 30417 RVA: 0x00108644 File Offset: 0x00106844
			public void SetLoseCondition(GauntletRewardInfo reward)
			{
				this.TextLose.gameObject.SetActive(true);
				int num;
				if (reward.minBattleLoseAmount == reward.maxBattleLoseAmount)
				{
					num = reward.minBattleLoseAmount;
				}
				else
				{
					num = reward.minBattleLoseAmount - reward.maxBattleLoseAmount;
				}
				this.Lose0.SafeActive(false);
				this.Lose1.SafeActive(false);
				if (num == 0)
				{
					this.Lose0.SafeActive(true);
				}
				if (num == 1)
				{
					this.Lose1.SafeActive(true);
				}
			}

			// Token: 0x060076D2 RID: 30418 RVA: 0x001086C0 File Offset: 0x001068C0
			public void SetItem(ItemInfo item, int quantity)
			{
				this.ImgIcon.gameObject.SetActive(true);
				this.TextQuantity.gameObject.SetActive(true);
				this.ImgIcon.LoadSpriteAsync(item.image, null);
				this.TextQuantity.text = quantity.ToString();
				this.Tooltip.staticText = item.id;
			}

			// Token: 0x040031F2 RID: 12786
			private ComponentLinker _linker;
		}
	}
}
