using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Home.Rewards;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AC9 RID: 2761
	public class DailyRewardView : BaseUIView
	{
		// Token: 0x060067F2 RID: 26610 RVA: 0x000D6097 File Offset: 0x000D4297
		private void Awake()
		{
			this.template.SafeActive(false);
			this.scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnValueChangeScroll));
		}

		// Token: 0x060067F3 RID: 26611 RVA: 0x000D60C4 File Offset: 0x000D42C4
		protected override void OnBeforeShow(object initData)
		{
			DailyRewardView.ViewData viewData = initData as DailyRewardView.ViewData;
			if (viewData == null)
			{
				this.Hide();
				return;
			}
			this.viewData = viewData;
			Runner.StartCoroutine(this.InitView(), null);
		}

		// Token: 0x060067F4 RID: 26612 RVA: 0x000D60F6 File Offset: 0x000D42F6
		private IEnumerator InitView()
		{
			this.BG.SafeActive(false);
			UnitySingleton<UIManager>.instance.ShowLoading(base.name, -1f, null);
			if (this.viewData.config.eventImage != null)
			{
				int total = 3;
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.viewData.config.eventImage.background, delegate(string _, Sprite sprite)
				{
					if (sprite != null)
					{
						this.backgroundDailyReward.SafeSprite(sprite);
						this.aspectRatioFitter.aspectRatio = sprite.bounds.size.x / sprite.bounds.size.y;
					}
					int total = total;
					total--;
				}, this.viewData.config.eventImage.background);
				this.template.BackgroundItem.LoadSpriteAsync(this.viewData.config.eventImage.backgroundItem, delegate
				{
					int total = total;
					total--;
				});
				this.template.BackgroundClaimableItem.LoadSpriteAsync(this.viewData.config.eventImage.backgroundItem.Replace(".png", "_claimable.png"), delegate
				{
					int total = total;
					total--;
				});
				yield return new WaitUntil(() => total == 0);
			}
			UnitySingleton<UIManager>.instance.HideLoading(base.name);
			this.BG.SafeActive(true);
			this.listData = this.viewData.config.items;
			this.userDailyEventData = this.viewData.userData;
			this.ShowDailyRewardItem();
			this.txtTitle.SafeText(this.viewData.config.title2L);
			this.txtDescription.SafeText(this.viewData.config.description2L);
			this.RebuildLayout_ForChildren(base.transform.ToRectTransform(), null);
			yield break;
		}

		// Token: 0x060067F5 RID: 26613 RVA: 0x000D6105 File Offset: 0x000D4305
		protected override void OnHided()
		{
			this.HideAllDailyRewardItem();
			base.StopAllCoroutines();
		}

		// Token: 0x060067F6 RID: 26614 RVA: 0x000D6114 File Offset: 0x000D4314
		private void ShowDailyRewardItem()
		{
			int day = 0;
			UserDailyEventDetail dayCanReclaim = this.userDailyEventData.items.FirstOrDefault((UserDailyEventDetail r) => r.status == DailyRewardState.Missed);
			DateTime datetime = TimestampUtils.FromSeconds(this.viewData.config.eventFrom);
			DateTime datetime2 = TimestampUtils.FromSeconds(this.viewData.config.eventTo);
			string str = TimestampUtils.Format_Event(datetime, "MMM dd, yyyy");
			string str2 = TimestampUtils.Format_Event(datetime2, "MMM dd, yyyy");
			this.txtEventTime.SafeText(str + " - " + str2);
			Utils.ShowCachedViews<DailyEventDataDetail, DailyLoginRewardItem>(this.template, this.listData, this.listDailyRewardItem, delegate(DailyLoginRewardItem item, DailyEventDataDetail data)
			{
				int day = day;
				day++;
				UserDailyEventDetail userDailyEventDetail = this.userDailyEventData.items.Find((UserDailyEventDetail r) => r.id == data.id);
				data.day = day;
				data.state = ((userDailyEventDetail != null) ? userDailyEventDetail.status : DailyRewardState.UnClaimable);
				item.DataDetail = data;
				item.CurrentState = data.state;
				RewardItemBase item2 = item;
				UserDailyEventDetail dayCanReclaim = dayCanReclaim;
				item2.Reclaimable = (((dayCanReclaim != null) ? dayCanReclaim.id : null) == data.id);
				item.Refresh();
				item.ClaimRewardEvent.RemoveAllListeners();
				item.ReclaimRewardEvent.RemoveAllListeners();
				item.ClaimRewardEvent.AddListener(delegate
				{
					this.ClaimDailyReward(item);
				});
				item.ReclaimRewardEvent.AddListener(delegate
				{
					this.ReclaimDailyReward(item);
				});
			});
			this.txtTotalDay.transform.parent.SafeActive(this.listData.Count > 7);
			this.txtTotalDay.SafeText(I2L.day_x.Replace("{x}", this.listData.Count.ToString()));
			DailyEventDataDetail dailyEventDataDetail = this.listData.Last<DailyEventDataDetail>();
			if (dailyEventDataDetail.items.Count > 0)
			{
				UserItem userItem = dailyEventDataDetail.items.First<UserItem>();
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(userItem.itemID);
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(itemInfo.image, delegate(string s, Sprite sprite)
				{
					if (sprite != null)
					{
						this.imgLastDayItem.sprite = sprite;
					}
				}, itemInfo.image);
			}
			DailyEventDataDetail dailyEventDataDetail2 = this.listData.FirstOrDefault((DailyEventDataDetail r) => r.state == DailyRewardState.Claimable);
			if (dailyEventDataDetail2 != null)
			{
				this.scrollRect.horizontalNormalizedPosition = (float)dailyEventDataDetail2.day / (float)this.listData.Count;
			}
		}

		// Token: 0x060067F7 RID: 26615 RVA: 0x000D62EE File Offset: 0x000D44EE
		private void OnValueChangeScroll(Vector2 value)
		{
			if (this.listData.Count <= 7)
			{
				return;
			}
			this.txtTotalDay.transform.parent.SafeActive((double)this.scrollRect.horizontalNormalizedPosition < 0.9);
		}

		// Token: 0x060067F8 RID: 26616 RVA: 0x000D632C File Offset: 0x000D452C
		private void RefreshUi()
		{
			UserDailyEventDetail userDailyEventDetail = this.userDailyEventData.items.FirstOrDefault((UserDailyEventDetail r) => r.status == DailyRewardState.Missed);
			using (List<UserDailyEventDetail>.Enumerator enumerator = this.userDailyEventData.items.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UserDailyEventDetail item = enumerator.Current;
					DailyLoginRewardItem dailyLoginRewardItem = this.listDailyRewardItem.Find((DailyLoginRewardItem r) => r.DataDetail.id == item.id);
					dailyLoginRewardItem.CurrentState = item.status;
					dailyLoginRewardItem.Reclaimable = (((userDailyEventDetail != null) ? userDailyEventDetail.id : null) == dailyLoginRewardItem.DataDetail.id);
					dailyLoginRewardItem.Refresh();
				}
			}
		}

		// Token: 0x060067F9 RID: 26617 RVA: 0x000D640C File Offset: 0x000D460C
		private void HideAllDailyRewardItem()
		{
			this.listDailyRewardItem.ForEach(delegate(DailyLoginRewardItem r)
			{
				r.SafeActive(false);
			});
		}

		// Token: 0x060067FA RID: 26618 RVA: 0x000D6438 File Offset: 0x000D4638
		private void ClaimDailyReward(DailyLoginRewardItem item)
		{
			string eventId = this.viewData.config.eventID;
			DailyEventService.ClaimDailyReward(item.DataDetail.id, eventId, delegate
			{
				this.userDailyEventData = GameServerAPI.DailyEventData.userDailyEventDatas[eventId];
				this.RefreshUi();
			});
		}

		// Token: 0x060067FB RID: 26619 RVA: 0x000D648C File Offset: 0x000D468C
		private void ReclaimDailyReward(DailyLoginRewardItem item)
		{
			string eventId = this.viewData.config.eventID;
			DailyEventService.ReclaimDailyReward(item.DataDetail.date, eventId, delegate
			{
				this.userDailyEventData = GameServerAPI.DailyEventData.userDailyEventDatas[eventId];
				this.RefreshUi();
			});
		}

		// Token: 0x04002916 RID: 10518
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x04002917 RID: 10519
		[SerializeField]
		private Image backgroundDailyReward;

		// Token: 0x04002918 RID: 10520
		[SerializeField]
		private DailyLoginRewardItem template;

		// Token: 0x04002919 RID: 10521
		[SerializeField]
		private Transform content;

		// Token: 0x0400291A RID: 10522
		[SerializeField]
		private TextMeshProUGUI txtTitle;

		// Token: 0x0400291B RID: 10523
		[SerializeField]
		private TextMeshProUGUI txtDescription;

		// Token: 0x0400291C RID: 10524
		[SerializeField]
		private GameObject BG;

		// Token: 0x0400291D RID: 10525
		[SerializeField]
		private Image imgLastDayItem;

		// Token: 0x0400291E RID: 10526
		[SerializeField]
		private TextMeshProUGUI txtTotalDay;

		// Token: 0x0400291F RID: 10527
		[SerializeField]
		private AspectRatioFitter aspectRatioFitter;

		// Token: 0x04002920 RID: 10528
		[SerializeField]
		private TMP_Text txtEventTime;

		// Token: 0x04002921 RID: 10529
		private List<DailyLoginRewardItem> listDailyRewardItem = new List<DailyLoginRewardItem>();

		// Token: 0x04002922 RID: 10530
		private List<DailyEventDataDetail> listData = new List<DailyEventDataDetail>();

		// Token: 0x04002923 RID: 10531
		private UserDailyEventData userDailyEventData = new UserDailyEventData();

		// Token: 0x04002924 RID: 10532
		private EventType eventType;

		// Token: 0x04002925 RID: 10533
		private DailyRewardView.ViewData viewData;

		// Token: 0x02000ACA RID: 2762
		public class ViewData
		{
			// Token: 0x04002926 RID: 10534
			public DailyLoginInfoItem config;

			// Token: 0x04002927 RID: 10535
			public UserDailyEventData userData;
		}
	}
}
