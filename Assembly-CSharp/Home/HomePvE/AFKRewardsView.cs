using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x02000190 RID: 400
	public class AFKRewardsView : BaseUIView
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x0001DC04 File Offset: 0x0001BE04
		private void Awake()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			this.maxSeconds = 43200;
			this.afkRewards = instance.Get<AfkRewardInfos>(null);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0001DC2F File Offset: 0x0001BE2F
		private void Update()
		{
			if (Time.realtimeSinceStartup - this.localTime > 1f)
			{
				this.localTime = Time.realtimeSinceStartup;
				this.SlowUpdate();
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0001DC55 File Offset: 0x0001BE55
		private void OnEnable()
		{
			this.Reload();
			this.SetLeftTeam(null);
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0001DC64 File Offset: 0x0001BE64
		private void Reload()
		{
			this.firstTime = true;
			this.ShowFixRewards();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform);
			this.RunAfterFrames(3, delegate
			{
				LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform);
			});
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0001DCA0 File Offset: 0x0001BEA0
		public static long GetElapsedSeconds()
		{
			return (long)(DateTime.UtcNow - GameServerAPI.PlayerStats.lastClaimedAfk.FromUnixTimeS()).TotalSeconds;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0001DCD0 File Offset: 0x0001BED0
		private void SlowUpdate()
		{
			long num = AFKRewardsView.GetElapsedSeconds();
			if (!this.firstTime && num > (long)this.maxSeconds)
			{
				return;
			}
			this.firstTime = false;
			num = Math.Min(num, (long)this.maxSeconds);
			int num2 = 0;
			foreach (KeyValuePair<AfkRewardInfo, ItemView> keyValuePair in this.afkRewardViews)
			{
				AfkRewardInfo key = keyValuePair.Key;
				int num3 = (int)Math.Floor((double)num / (double)key.interval);
				int num4 = (int)Math.Floor(key.baseValue * (double)num3);
				num2 += num4;
				keyValuePair.Value.SetQuantity(num4);
				keyValuePair.Value.SafeActive(true);
			}
			this.buttonClaim.SafeInteractable(num2 > 0);
			string newValue = num.FormatTimeFromSeconds();
			this.tmpTimer.text = ((num == (long)this.maxSeconds) ? I2L.afk_timer_max_time.Replace("{Time}", newValue) : I2L.afk_timer_remain_time.Replace("{Time}", newValue));
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0001DDEC File Offset: 0x0001BFEC
		private void ShowFixRewards()
		{
			this.afkRewardViews = new Dictionary<AfkRewardInfo, ItemView>();
			DataSystem instance = Locator<DataSystem>.Instance;
			ItemInfos itemInfos = instance.Get<ItemInfos>(null);
			int totalStar = 0;
			Utils.ShowCachedViews<AfkRewardInfo, ItemView>(this.templateReward, this.afkRewards.ToList<AfkRewardInfo>(), this.rewardViews, delegate(ItemView view, AfkRewardInfo afkReward)
			{
				ItemInfo theItem = itemInfos.Get(afkReward.itemId);
				view.Setup(theItem);
				this.afkRewardViews.Add(afkReward, view);
				view.SafeActive(totalStar >= afkReward.minStar && totalStar <= afkReward.maxStar);
			});
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0001DE53 File Offset: 0x0001C053
		public void OnClickClaim()
		{
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.ClaimAfkReward(), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				this.Reload();
			});
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0001DE88 File Offset: 0x0001C088
		private void SetLeftTeam(TeamData teamData)
		{
			if (teamData == null)
			{
				teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			}
			if (teamData == null)
			{
				return;
			}
			teamData.SortMembers();
			for (int i = 0; i < teamData.fighters.Count; i++)
			{
				TeamMemberData data = teamData.fighters[i];
				this.spineRenderers[i].RenderAsync(data);
			}
			foreach (SpineRenderer spineRenderer in this.spineRenderers)
			{
				if (spineRenderer != null && spineRenderer.Spine != null && spineRenderer.Spine.AnimationState != null)
				{
					spineRenderer.Spine.AnimationState.SetAnimation(0, "action/run", true);
				}
			}
			base.StartCoroutine(this.StartPveAnim());
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0001DF78 File Offset: 0x0001C178
		private IEnumerator StartPveAnim()
		{
			if (this.parallaxMoved)
			{
				yield break;
			}
			this.parallaxMoved = true;
			Vector2 vector = new Vector2(0f, 0f);
			this.loadingBgRect.offsetMin = vector;
			this.loadingBgRect.offsetMax = vector;
			this.loadingFgRect.offsetMin = vector;
			this.loadingFgRect.offsetMax = vector;
			this.loadingMgRect.offsetMin = vector;
			this.loadingMgRect.offsetMax = vector;
			yield return new WaitForEndOfFrame();
			float num = this.loadingBgRect.rect.width / 2f;
			this.loadingBgRect.DOAnchorPosX(-num, this.bgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			this.loadingMgRect.DOAnchorPosX(-num, this.mgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			this.loadingFgRect.DOAnchorPosX(-num, this.fgMoveDuration, false).SetLoops(-1).SetEase(Ease.Linear);
			yield break;
		}

		// Token: 0x04000652 RID: 1618
		public RectTransform rectTransform;

		// Token: 0x04000653 RID: 1619
		public TextMeshProUGUI tmpTimer;

		// Token: 0x04000654 RID: 1620
		public ItemView templateReward;

		// Token: 0x04000655 RID: 1621
		private readonly List<ItemView> rewardViews = new List<ItemView>();

		// Token: 0x04000656 RID: 1622
		public Button buttonClaim;

		// Token: 0x04000657 RID: 1623
		private AfkRewardInfos afkRewards;

		// Token: 0x04000658 RID: 1624
		private Dictionary<AfkRewardInfo, ItemView> afkRewardViews;

		// Token: 0x04000659 RID: 1625
		private bool firstTime = true;

		// Token: 0x0400065A RID: 1626
		private float localTime;

		// Token: 0x0400065B RID: 1627
		private int maxSeconds;

		// Token: 0x0400065C RID: 1628
		public List<SpineRenderer> spineRenderers = new List<SpineRenderer>();

		// Token: 0x0400065D RID: 1629
		public RectTransform loadingBgRect;

		// Token: 0x0400065E RID: 1630
		public RectTransform loadingMgRect;

		// Token: 0x0400065F RID: 1631
		public RectTransform loadingFgRect;

		// Token: 0x04000660 RID: 1632
		public float bgMoveDuration;

		// Token: 0x04000661 RID: 1633
		public float mgMoveDuration;

		// Token: 0x04000662 RID: 1634
		public float fgMoveDuration;

		// Token: 0x04000663 RID: 1635
		public AxiesShownEvent onTeamShown;

		// Token: 0x04000664 RID: 1636
		private bool parallaxMoved;
	}
}
