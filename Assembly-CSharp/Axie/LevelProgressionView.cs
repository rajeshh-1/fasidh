using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Axie.LevelReward;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CD0 RID: 3280
	public class LevelProgressionView : BaseUIView
	{
		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x060072BE RID: 29374 RVA: 0x000FBDBC File Offset: 0x000F9FBC
		private int level
		{
			get
			{
				return GameServerAPI.ProfileState.level;
			}
		}

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x060072BF RID: 29375 RVA: 0x000FBDC8 File Offset: 0x000F9FC8
		private int exp
		{
			get
			{
				UserItem userItem = GameServerAPI.UserItems.Find("exp");
				if (userItem == null)
				{
					return 0;
				}
				return userItem.quantity;
			}
		}

		// Token: 0x060072C0 RID: 29376 RVA: 0x000FBDE4 File Offset: 0x000F9FE4
		private void Start()
		{
			this.scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollChange));
		}

		// Token: 0x060072C1 RID: 29377 RVA: 0x000FBE02 File Offset: 0x000FA002
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<UserLevelRewardsData>(new Action<UserLevelRewardsData, UserLevelRewardsData>(this.OnDataChanged));
		}

		// Token: 0x060072C2 RID: 29378 RVA: 0x000FBE15 File Offset: 0x000FA015
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserLevelRewardsData>(new Action<UserLevelRewardsData, UserLevelRewardsData>(this.OnDataChanged));
		}

		// Token: 0x060072C3 RID: 29379 RVA: 0x000FBE28 File Offset: 0x000FA028
		private void OnDataChanged(UserLevelRewardsData _, UserLevelRewardsData newData)
		{
			this.Refresh();
		}

		// Token: 0x060072C4 RID: 29380 RVA: 0x000FBE30 File Offset: 0x000FA030
		protected override void OnShown()
		{
			Utils.ShowCachedViews<ProgressionRewardData, Image>(this.templateArrow, this.rewards, this.arrows, null);
			this.Refresh();
		}

		// Token: 0x060072C5 RID: 29381 RVA: 0x000FBE50 File Offset: 0x000FA050
		[Button]
		private void Refresh()
		{
			GameServerAPI.ProfileState.ReloadLevel();
			this.tmpLevel.SafeText(this.level);
			this.rewards.Clear();
			ReadOnlyCollection<UserLevelReward> items = GameServerAPI.UserLevelRewards.Items;
			ExpLevelInfos expLevelInfos = Locator<DataSystem>.Instance.Get<ExpLevelInfos>(null);
			foreach (UserLevelReward userLevelReward in items)
			{
				ExpLevelInfo expLevelInfo;
				if (expLevelInfos.TryGet(userLevelReward.level, out expLevelInfo) && expLevelInfo.enable)
				{
					ProgressionRewardData item = new ProgressionRewardData
					{
						userRewardData = userLevelReward,
						expLevel = expLevelInfo
					};
					this.rewards.Add(item);
				}
			}
			this.rewards.Sort((ProgressionRewardData a, ProgressionRewardData b) => a.expLevel.level.CompareTo(b.expLevel.level));
			this.isUnlockedAll = !this.rewards.Any((ProgressionRewardData x) => x.Level > this.level);
			ProgressionRewardData currentReward = this.rewards.FirstOrDefault((ProgressionRewardData x) => x.expLevel.level == this.level);
			ProgressionRewardData progressionRewardData = this.rewards.FirstOrDefault((ProgressionRewardData x) => x.expLevel.level == this.level + 1);
			if (progressionRewardData == null)
			{
				progressionRewardData = currentReward;
			}
			int nextRewardLevel = (progressionRewardData != null) ? progressionRewardData.expLevel.level : 1;
			ExpLevelInfos.LevelProgress levelProgress = expLevelInfos.GetLevelProgress(this.exp);
			this.tmpExp.SafeText(string.Format("{0}/{1}", levelProgress.CurrentExp, levelProgress.LevelExp));
			this.expSlider.value = levelProgress.Progress;
			if (this.isUnlockedAll)
			{
				this.tmpExpToNextLevel.SafeText(I2L.unlock_all_reward_message);
			}
			else
			{
				this.tmpExpToNextLevel.SafeText(I2L.exp_to_next_level.Replace("{x}", (levelProgress.LevelExp - levelProgress.CurrentExp).ToString()));
			}
			this.UpdateBigRewardView();
			List<ProgressionRewardData> claimableRewards = (from x in this.rewards
			where !x.userRewardData.isClaimed && x.Level <= this.level
			select x).ToList<ProgressionRewardData>();
			this.buttonClaimAll.SafeInteractable(claimableRewards.Count > 0);
			Utils.ShowCachedViews<ProgressionRewardData, ItemView_Reward>(this.templateRewardView, this.rewards, this.rewardViews, delegate(ItemView_Reward view, ProgressionRewardData reward)
			{
				view.OnClicked.RemoveListener(new UnityAction<ItemView_Reward>(this.OnClickReward));
				view.OnClicked.AddListener(new UnityAction<ItemView_Reward>(this.OnClickReward));
				view.Setup(reward);
				view.gameObject.name = this.templateRewardView.name + "_" + reward.Level.ToString();
				if (currentReward == reward)
				{
					this.currentRewardView = view;
				}
			});
			this.initialized = false;
			if (claimableRewards.Count == 0)
			{
				ItemView_Reward itemView_Reward = this.rewardViews.FirstOrDefault((ItemView_Reward x) => x.data.Level == nextRewardLevel);
				this.SelectReward(itemView_Reward, false);
				this.ScrollToCell((itemView_Reward != null) ? itemView_Reward.data : null);
			}
			else
			{
				ItemView_Reward itemView_Reward2 = this.rewardViews.FirstOrDefault((ItemView_Reward x) => x.data.Level == claimableRewards[0].Level);
				this.SelectReward(itemView_Reward2, false);
				this.ScrollToCell((itemView_Reward2 != null) ? itemView_Reward2.data : null);
			}
			if (currentReward != null)
			{
				int num = this.rewards.IndexOf(currentReward);
				this.currentRewardProgress = (float)num / (float)(this.rewardViews.Count - 1);
			}
			this.OnScrollChange(Vector2.one);
			this.initialized = true;
		}

		// Token: 0x060072C6 RID: 29382 RVA: 0x000FC184 File Offset: 0x000FA384
		[Button]
		private void RefreshCenterReward()
		{
			this.centerReward.SafeActive(this.selectedReward != null);
			if (this.selectedReward != null)
			{
				this.centerReward.Setup(this.selectedReward.data);
			}
		}

		// Token: 0x060072C7 RID: 29383 RVA: 0x000FC1C1 File Offset: 0x000FA3C1
		public void OnClickReward(ItemView_Reward view)
		{
			this.SelectReward(view, true);
		}

		// Token: 0x060072C8 RID: 29384 RVA: 0x000FC1CC File Offset: 0x000FA3CC
		private void SelectReward(ItemView_Reward view, bool forceClaim = false)
		{
			this.selectedReward = view;
			if (this.selectedReward != null)
			{
				foreach (ItemView_Reward itemView_Reward in this.rewardViews)
				{
					itemView_Reward.selected = (itemView_Reward.data.Level == this.selectedReward.data.Level);
				}
				if (forceClaim && !this.selectedReward.data.userRewardData.isClaimed && this.selectedReward.data.Level <= this.level && this.initialized)
				{
					GameServerAPI.Dispatch(FluxActions.ClaimUserLevelRewards(this.selectedReward.data.Level));
				}
			}
			this.RefreshCenterReward();
		}

		// Token: 0x060072C9 RID: 29385 RVA: 0x000FC2AC File Offset: 0x000FA4AC
		[Button]
		public void Claim(int level)
		{
			GameServerAPI.Dispatch(FluxActions.ClaimUserLevelRewards(level));
		}

		// Token: 0x060072CA RID: 29386 RVA: 0x000FC2BC File Offset: 0x000FA4BC
		[Button]
		public void OnClickClaimAll()
		{
			if ((from x in this.rewards
			where !x.userRewardData.isClaimed && x.Level <= this.level
			select x.Level).ToArray<int>().Length == 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.not_claimable, true, null, true);
				this.buttonClaimAll.SafeInteractable(false);
				return;
			}
			GameServerAPI.Dispatch(FluxActions.ClaimUserLevelRewards(0));
		}

		// Token: 0x060072CB RID: 29387 RVA: 0x000FC33C File Offset: 0x000FA53C
		public void OnClick_ScrollLeft()
		{
			DOTween.To(() => this.scrollRect.horizontalNormalizedPosition, delegate(float x)
			{
				this.scrollRect.horizontalNormalizedPosition = x;
			}, this.currentRewardProgress, 0.3f).OnComplete(delegate
			{
				this.SelectReward(this.currentRewardView, false);
			});
		}

		// Token: 0x060072CC RID: 29388 RVA: 0x000FC378 File Offset: 0x000FA578
		public void OnClick_ScrollRight()
		{
			DOTween.To(() => this.scrollRect.horizontalNormalizedPosition, delegate(float x)
			{
				this.scrollRect.horizontalNormalizedPosition = x;
			}, this.currentRewardProgress, 0.3f).OnComplete(delegate
			{
				this.SelectReward(this.currentRewardView, false);
			});
		}

		// Token: 0x060072CD RID: 29389 RVA: 0x000FC3B4 File Offset: 0x000FA5B4
		private void OnScrollChange(Vector2 value)
		{
			this.CheckArrow();
			this.UpdateBigRewardView();
		}

		// Token: 0x060072CE RID: 29390 RVA: 0x000FC3C4 File Offset: 0x000FA5C4
		private void ScrollToCell(ProgressionRewardData reward)
		{
			if (reward != null)
			{
				float endValue = (float)this.rewards.IndexOf(reward) / (float)(this.rewardViews.Count - 1);
				DOTween.To(() => this.scrollRect.horizontalNormalizedPosition, delegate(float x)
				{
					this.scrollRect.horizontalNormalizedPosition = x;
				}, endValue, 0.3f);
			}
		}

		// Token: 0x060072CF RID: 29391 RVA: 0x000FC418 File Offset: 0x000FA618
		private void CheckArrow()
		{
			int num = 0;
			if (this.currentRewardView != null)
			{
				num = this.IsCellVisible(this.currentRewardView.Transform);
			}
			this.btnArrowLeft.SafeActive(num < 0);
			this.btnArrowRight.SafeActive(num > 0);
		}

		// Token: 0x060072D0 RID: 29392 RVA: 0x000FC468 File Offset: 0x000FA668
		private int IsCellVisible(RectTransform rtCell)
		{
			if (rtCell == null)
			{
				return 0;
			}
			RectTransform rectTransform = (RectTransform)this.scrollRect.transform;
			Rect rect = rectTransform.rect;
			if (rtCell.position.x < rectTransform.position.x + rect.xMin)
			{
				return -1;
			}
			if (rtCell.position.x > rectTransform.position.x + rect.xMax)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060072D1 RID: 29393 RVA: 0x000FC4E0 File Offset: 0x000FA6E0
		private void UpdateBigRewardView()
		{
			RectTransform rtParent = (RectTransform)this.scrollRect.transform;
			Rect rParent = rtParent.rect;
			bool flag = this.scrollRect.horizontalNormalizedPosition < 0.98f;
			ItemView_Reward itemView_Reward = (from x in this.rewardViews
			where x.Position.x + x.Rect.width < rtParent.position.x + rParent.xMax
			select x).LastOrDefault<ItemView_Reward>();
			if (itemView_Reward != null)
			{
				int lastLevel = itemView_Reward.data.expLevel.level;
				this.bigReward = this.rewards.FirstOrDefault((ProgressionRewardData x) => x.Level > lastLevel && x.expLevel.highlight);
				this.nextBigReward.Setup(this.bigReward);
				flag &= (this.bigReward != null);
				flag &= !this.isUnlockedAll;
			}
			this.SetBigRewardActive(flag);
		}

		// Token: 0x060072D2 RID: 29394 RVA: 0x000FC5BC File Offset: 0x000FA7BC
		private void SetBigRewardActive(bool active)
		{
			this.nextBigRewardParent.SafeActive(active);
			this.nextBigReward.SafeActive(active);
		}

		// Token: 0x0400300D RID: 12301
		public ScrollRect scrollRect;

		// Token: 0x0400300E RID: 12302
		public ItemView_Reward centerReward;

		// Token: 0x0400300F RID: 12303
		public TextMeshProUGUI tmpLevel;

		// Token: 0x04003010 RID: 12304
		public TextMeshProUGUI tmpExp;

		// Token: 0x04003011 RID: 12305
		public Slider expSlider;

		// Token: 0x04003012 RID: 12306
		public Button buttonClaimAll;

		// Token: 0x04003013 RID: 12307
		public ItemView_Reward nextBigReward;

		// Token: 0x04003014 RID: 12308
		public ItemView_Reward currentRewardView;

		// Token: 0x04003015 RID: 12309
		public Transform nextBigRewardParent;

		// Token: 0x04003016 RID: 12310
		public ItemView_Reward templateRewardView;

		// Token: 0x04003017 RID: 12311
		private List<ItemView_Reward> rewardViews = new List<ItemView_Reward>();

		// Token: 0x04003018 RID: 12312
		public Image templateArrow;

		// Token: 0x04003019 RID: 12313
		private List<Image> arrows = new List<Image>();

		// Token: 0x0400301A RID: 12314
		public TextMeshProUGUI tmpExpToNextLevel;

		// Token: 0x0400301B RID: 12315
		public Button btnArrowLeft;

		// Token: 0x0400301C RID: 12316
		public Button btnArrowRight;

		// Token: 0x0400301D RID: 12317
		private List<ProgressionRewardData> rewards = new List<ProgressionRewardData>();

		// Token: 0x0400301E RID: 12318
		private ItemView_Reward selectedReward;

		// Token: 0x0400301F RID: 12319
		private bool initialized;

		// Token: 0x04003020 RID: 12320
		private float currentRewardProgress;

		// Token: 0x04003021 RID: 12321
		private bool isUnlockedAll;

		// Token: 0x04003022 RID: 12322
		private ProgressionRewardData bigReward;
	}
}
