using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Axie;
using Axie.Shopping;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000162 RID: 354
	public class Content_LoginReward : MonoBehaviour
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x0001A562 File Offset: 0x00018762
		private void Awake()
		{
			this.View.ScrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScoll_ValueChanged));
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0001A585 File Offset: 0x00018785
		private void OnEnable()
		{
			this.View.Currencies.ShowCurrencies(this._currencyIds);
			this.RebuildLayout_ForChildren(base.transform.ToRectTransform(), null);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0001A5B0 File Offset: 0x000187B0
		public void Init()
		{
			Content_LoginReward.<Init>d__9 <Init>d__;
			<Init>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Init>d__.<>4__this = this;
			<Init>d__.<>1__state = -1;
			<Init>d__.<>t__builder.Start<Content_LoginReward.<Init>d__9>(ref <Init>d__);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0001A5E8 File Offset: 0x000187E8
		public void Close()
		{
			Content_LoginReward.<Close>d__10 <Close>d__;
			<Close>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Close>d__.<>4__this = this;
			<Close>d__.<>1__state = -1;
			<Close>d__.<>t__builder.Start<Content_LoginReward.<Close>d__10>(ref <Close>d__);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0001A620 File Offset: 0x00018820
		public void OnShown()
		{
			if (!this._firstShown)
			{
				this._firstShown = true;
				Axie.Runner.RunAfterSeconds(0.1f, delegate
				{
					foreach (RewardTitleItem rewardTitleItem in this._titleViews)
					{
						rewardTitleItem.Toggle.isOn = false;
					}
				}, null);
				Axie.Runner.RunAfterSeconds(0.2f, delegate
				{
					RewardTitleItem rewardTitleItem = this._titleViews.FirstOrDefault((RewardTitleItem e) => e.gameObject.activeSelf);
					if (rewardTitleItem != null)
					{
						rewardTitleItem.Toggle.isOn = true;
					}
				}, null);
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0001A66C File Offset: 0x0001886C
		private void InitTitles()
		{
			Content_LoginReward.<InitTitles>d__13 <InitTitles>d__;
			<InitTitles>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<InitTitles>d__.<>4__this = this;
			<InitTitles>d__.<>1__state = -1;
			<InitTitles>d__.<>t__builder.Start<Content_LoginReward.<InitTitles>d__13>(ref <InitTitles>d__);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0001A6A4 File Offset: 0x000188A4
		private Task InitBackground()
		{
			Content_LoginReward.<InitBackground>d__14 <InitBackground>d__;
			<InitBackground>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<InitBackground>d__.<>4__this = this;
			<InitBackground>d__.<>1__state = -1;
			<InitBackground>d__.<>t__builder.Start<Content_LoginReward.<InitBackground>d__14>(ref <InitBackground>d__);
			return <InitBackground>d__.<>t__builder.Task;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001A6E8 File Offset: 0x000188E8
		private void ShowDailyRewardItem()
		{
			Content_LoginReward.<ShowDailyRewardItem>d__15 <ShowDailyRewardItem>d__;
			<ShowDailyRewardItem>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<ShowDailyRewardItem>d__.<>4__this = this;
			<ShowDailyRewardItem>d__.<>1__state = -1;
			<ShowDailyRewardItem>d__.<>t__builder.Start<Content_LoginReward.<ShowDailyRewardItem>d__15>(ref <ShowDailyRewardItem>d__);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0001A720 File Offset: 0x00018920
		private void OnSelectTitle(object infoItem)
		{
			Content_LoginReward.<OnSelectTitle>d__16 <OnSelectTitle>d__;
			<OnSelectTitle>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnSelectTitle>d__.<>4__this = this;
			<OnSelectTitle>d__.infoItem = infoItem;
			<OnSelectTitle>d__.<>1__state = -1;
			<OnSelectTitle>d__.<>t__builder.Start<Content_LoginReward.<OnSelectTitle>d__16>(ref <OnSelectTitle>d__);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0001A75F File Offset: 0x0001895F
		private IEnumerator ScrollToToday()
		{
			yield return new WaitForSeconds(0.1f);
			DailyEventDataDetail dailyEventDataDetail = this._infoItem.items.FirstOrDefault((DailyEventDataDetail r) => r.state == DailyRewardState.Claimable);
			if (dailyEventDataDetail != null)
			{
				this.View.ScrollRect.SmoothScrollHorizontal((float)dailyEventDataDetail.day / (float)this._infoItem.items.Count, 0.3f);
			}
			yield break;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0001A770 File Offset: 0x00018970
		private void OnScoll_ValueChanged(Vector2 value)
		{
			if (this._infoItem.items.Count <= 7)
			{
				return;
			}
			this.View.TxtTotalDay.transform.parent.SafeActive((double)this.View.ScrollRect.horizontalNormalizedPosition < 0.9);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0001A7C8 File Offset: 0x000189C8
		private void OnClaimDailyReward(DailyLoginRewardItem item)
		{
			string eventId = this._infoItem.eventID;
			DailyEventService.ClaimDailyReward(item.DataDetail.id, eventId, delegate
			{
				this._eventData = GameServerAPI.DailyEventData.userDailyEventDatas[eventId];
				this.RefreshItem();
			});
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0001A818 File Offset: 0x00018A18
		private void OnReclaimDailyReward(DailyLoginRewardItem item)
		{
			string eventId = this._infoItem.eventID;
			DailyEventService.ReclaimDailyReward(item.DataDetail.date, eventId, delegate
			{
				this._eventData = GameServerAPI.DailyEventData.userDailyEventDatas[eventId];
				this.RefreshItem();
			});
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0001A868 File Offset: 0x00018A68
		private void RefreshItem()
		{
			UserDailyEventDetail userDailyEventDetail = this._eventData.items.FirstOrDefault((UserDailyEventDetail r) => r.status == DailyRewardState.Missed);
			using (List<UserDailyEventDetail>.Enumerator enumerator = this._eventData.items.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UserDailyEventDetail item = enumerator.Current;
					DailyLoginRewardItem dailyLoginRewardItem = this._itemViews.Find((DailyLoginRewardItem r) => r.DataDetail.id == item.id);
					dailyLoginRewardItem.CurrentState = item.status;
					dailyLoginRewardItem.Reclaimable = (((userDailyEventDetail != null) ? userDailyEventDetail.id : null) == dailyLoginRewardItem.DataDetail.id);
					dailyLoginRewardItem.Refresh();
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0001A948 File Offset: 0x00018B48
		public Content_LoginReward.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new Content_LoginReward.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04000579 RID: 1401
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400057A RID: 1402
		private DailyLoginInfoItem _infoItem;

		// Token: 0x0400057B RID: 1403
		private UserDailyEventData _eventData;

		// Token: 0x0400057C RID: 1404
		private List<DailyLoginRewardItem> _itemViews = new List<DailyLoginRewardItem>();

		// Token: 0x0400057D RID: 1405
		private List<RewardTitleItem> _titleViews = new List<RewardTitleItem>();

		// Token: 0x0400057E RID: 1406
		private List<DailyLoginInfoItem> _infoItems = new List<DailyLoginInfoItem>();

		// Token: 0x0400057F RID: 1407
		private List<string> _currencyIds = new List<string>();

		// Token: 0x04000580 RID: 1408
		private bool _firstShown;

		// Token: 0x04000581 RID: 1409
		private Content_LoginReward.LinkerView _view;

		// Token: 0x02000163 RID: 355
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06000960 RID: 2400 RVA: 0x0001AAB1 File Offset: 0x00018CB1
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003D6 RID: 982
			// (get) Token: 0x06000961 RID: 2401 RVA: 0x0001AAC0 File Offset: 0x00018CC0
			public Image Background
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x06000962 RID: 2402 RVA: 0x0001AACE File Offset: 0x00018CCE
			public AspectRatioFitter AspecRatio
			{
				get
				{
					return this._linker.UnsafeGet<AspectRatioFitter>(1);
				}
			}

			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x06000963 RID: 2403 RVA: 0x0001AADC File Offset: 0x00018CDC
			public DailyLoginRewardItem Template
			{
				get
				{
					return this._linker.UnsafeGet<DailyLoginRewardItem>(2);
				}
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x06000964 RID: 2404 RVA: 0x0001AAEA File Offset: 0x00018CEA
			public TextMeshProUGUI TxtTotalDay
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x170003DA RID: 986
			// (get) Token: 0x06000965 RID: 2405 RVA: 0x0001AAF8 File Offset: 0x00018CF8
			public Image ImgTotalDay
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x170003DB RID: 987
			// (get) Token: 0x06000966 RID: 2406 RVA: 0x0001AB06 File Offset: 0x00018D06
			public RewardTitleItem TitleTemplate
			{
				get
				{
					return this._linker.UnsafeGet<RewardTitleItem>(5);
				}
			}

			// Token: 0x170003DC RID: 988
			// (get) Token: 0x06000967 RID: 2407 RVA: 0x0001AB14 File Offset: 0x00018D14
			public CurrencyViews Currencies
			{
				get
				{
					return this._linker.UnsafeGet<CurrencyViews>(6);
				}
			}

			// Token: 0x170003DD RID: 989
			// (get) Token: 0x06000968 RID: 2408 RVA: 0x0001AB22 File Offset: 0x00018D22
			public TextMeshProUGUI TxtCaption
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(7);
				}
			}

			// Token: 0x170003DE RID: 990
			// (get) Token: 0x06000969 RID: 2409 RVA: 0x0001AB30 File Offset: 0x00018D30
			public SmoothScrollRect ScrollRect
			{
				get
				{
					return this._linker.UnsafeGet<SmoothScrollRect>(8);
				}
			}

			// Token: 0x170003DF RID: 991
			// (get) Token: 0x0600096A RID: 2410 RVA: 0x0001AB3E File Offset: 0x00018D3E
			public TextMeshProUGUI TxtEventTime
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(9);
				}
			}

			// Token: 0x04000582 RID: 1410
			private ComponentLinker _linker;
		}
	}
}
