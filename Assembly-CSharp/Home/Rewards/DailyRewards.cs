using System;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000172 RID: 370
	public class DailyRewards : BaseUIView
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x0001B700 File Offset: 0x00019900
		public static void ShowPopup(DailyRewards.ShowMode mode, Action onHided = null)
		{
			UnitySingleton<UIManager>.instance.Show("Home/DailyRewards", LayerType.Popup, ViewTransitionType.Active, null, mode, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView view)
			{
				Action onHided2 = onHided;
				if (onHided2 == null)
				{
					return;
				}
				onHided2();
			});
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0001B74C File Offset: 0x0001994C
		private void Awake()
		{
			this.View.TabLogin.onValueChanged.AddListener(new UnityAction<bool>(this.OnShowDailyLogin));
			this.View.TabAxieCheckin.onValueChanged.AddListener(new UnityAction<bool>(this.OnShowAxieCheckin));
			this.View.BtnInfo.onClick.AddListener(new UnityAction(this.OnShowInfo));
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0001B7BC File Offset: 0x000199BC
		protected override void OnBeforeShow(object initData)
		{
			this._mode = (DailyRewards.ShowMode)initData;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0001B7CC File Offset: 0x000199CC
		protected override void OnShown()
		{
			base.OnShown();
			List<DailyLoginInfoItem> listEventDailyDataAvailable = DailyEventService.GetListEventDailyDataAvailable();
			List<int> eventIds = Locator<AxieCheckinSystem>.Instance.EventIds;
			bool flag = !listEventDailyDataAvailable.IsNullOrEmpty<DailyLoginInfoItem>();
			bool flag2 = !eventIds.IsNullOrEmpty<int>();
			this.View.TabLogin.SafeActive(flag);
			this.View.TabAxieCheckin.SafeActive(flag2);
			this.View.DailyLogin.SafeActive(false);
			this.View.AxieCheckin.SafeActive(false);
			if (flag)
			{
				this.View.DailyLogin.Init();
			}
			if (flag2)
			{
				this.View.AxieCheckin.Init();
			}
			bool flag3 = (this._mode == DailyRewards.ShowMode.AxieCheckin || !flag) && flag2;
			bool flag4 = (this._mode == DailyRewards.ShowMode.DailyLogin || !flag2) && flag;
			if (!flag3)
			{
				if (flag4)
				{
					this.View.DailyLogin.SafeActive(true);
					if (!this.View.TabLogin.isOn)
					{
						this.View.TabLogin.isOn = true;
						return;
					}
					this.OnShowDailyLogin(true);
				}
				return;
			}
			this.View.AxieCheckin.SafeActive(true);
			if (!this.View.TabAxieCheckin.isOn)
			{
				this.View.TabAxieCheckin.isOn = true;
				return;
			}
			this.OnShowAxieCheckin(true);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001B90E File Offset: 0x00019B0E
		protected override void OnHided()
		{
			base.OnHided();
			this.View.DailyLogin.Close();
			this.View.AxieCheckin.Close();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0001B936 File Offset: 0x00019B36
		private void OnShowDailyLogin(bool isOn)
		{
			if (isOn)
			{
				this.View.DailyLogin.OnShown();
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0001B94B File Offset: 0x00019B4B
		private void OnShowAxieCheckin(bool isOn)
		{
			if (isOn)
			{
				this.View.AxieCheckin.OnShown();
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0001B960 File Offset: 0x00019B60
		private void OnShowInfo()
		{
			GuideDialog_DailyRewards.ShowPopup();
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0001B967 File Offset: 0x00019B67
		public DailyRewards.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new DailyRewards.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040005AF RID: 1455
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040005B0 RID: 1456
		private DailyRewards.ShowMode _mode;

		// Token: 0x040005B1 RID: 1457
		private DailyRewards.LinkerView _view;

		// Token: 0x02000173 RID: 371
		public enum ShowMode
		{
			// Token: 0x040005B3 RID: 1459
			DailyLogin,
			// Token: 0x040005B4 RID: 1460
			AxieCheckin
		}

		// Token: 0x02000174 RID: 372
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060009A0 RID: 2464 RVA: 0x0001B988 File Offset: 0x00019B88
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003E7 RID: 999
			// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0001B997 File Offset: 0x00019B97
			public Content_LoginReward DailyLogin
			{
				get
				{
					return this._linker.UnsafeGet<Content_LoginReward>(0);
				}
			}

			// Token: 0x170003E8 RID: 1000
			// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0001B9A5 File Offset: 0x00019BA5
			public Content_AxieCheckin AxieCheckin
			{
				get
				{
					return this._linker.UnsafeGet<Content_AxieCheckin>(1);
				}
			}

			// Token: 0x170003E9 RID: 1001
			// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001B9B3 File Offset: 0x00019BB3
			public Toggle TabAxieCheckin
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(2);
				}
			}

			// Token: 0x170003EA RID: 1002
			// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0001B9C1 File Offset: 0x00019BC1
			public Toggle TabLogin
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(3);
				}
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0001B9CF File Offset: 0x00019BCF
			public Button BtnInfo
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x040005B5 RID: 1461
			private ComponentLinker _linker;
		}
	}
}
