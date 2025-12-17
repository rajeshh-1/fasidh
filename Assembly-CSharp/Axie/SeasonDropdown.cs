using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000934 RID: 2356
	public class SeasonDropdown : StripeDropdown
	{
		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06006216 RID: 25110 RVA: 0x000C0A59 File Offset: 0x000BEC59
		// (set) Token: 0x06006217 RID: 25111 RVA: 0x000C0A8C File Offset: 0x000BEC8C
		public int currentSeason
		{
			get
			{
				if (this.listSeasonIds.Count > this.dropdown.value)
				{
					return this.listSeasonIds[this.dropdown.value];
				}
				return -2;
			}
			set
			{
				if (this.listSeasonIds.Contains(value))
				{
					this.dropdown.value = this.listSeasonIds.IndexOf(value);
				}
			}
		}

		// Token: 0x06006218 RID: 25112 RVA: 0x000C0AB3 File Offset: 0x000BECB3
		private void Awake()
		{
			this.SetupDropdown(null);
		}

		// Token: 0x06006219 RID: 25113 RVA: 0x000C0ABC File Offset: 0x000BECBC
		private void Start()
		{
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.SetupDropdown));
			this.CheckShowNoti();
		}

		// Token: 0x0600621A RID: 25114 RVA: 0x000C0AD5 File Offset: 0x000BECD5
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.SetupDropdown));
		}

		// Token: 0x0600621B RID: 25115 RVA: 0x000C0AF0 File Offset: 0x000BECF0
		private void SetupDropdown(LocalizationUpdateSignal _ = null)
		{
			List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
			this.listSeasonIds = UnitySingleton<SeasonService>.instance.GetDisplaySeasonIds();
			this.listSeasonIds.Sort((int a, int b) => b.CompareTo(a));
			this.listSeasonIds.Insert(0, -2);
			this.listSeasonIds.Insert(1, -1);
			List<SeasonInfo> displaySeasons = UnitySingleton<SeasonService>.instance.GetDisplaySeasons();
			using (List<int>.Enumerator enumerator = this.listSeasonIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int seasonId = enumerator.Current;
					SeasonInfo seasonInfo = displaySeasons.Find((SeasonInfo season) => season.id == seasonId);
					string text = (seasonInfo != null) ? seasonInfo.LShortName() : string.Empty;
					if (seasonId == -2)
					{
						text = I2L.all;
					}
					if (seasonId == -1)
					{
						text = I2L.non_seasonal;
					}
					TMP_Dropdown.OptionData item = new TMP_Dropdown.OptionData(text, null);
					list.Add(item);
				}
			}
			base.SetOptions(list);
		}

		// Token: 0x0600621C RID: 25116 RVA: 0x000C0C10 File Offset: 0x000BEE10
		public void SetSeasonShowNoti(int seasonId)
		{
			this.seasonShowNoti = seasonId;
			this.CheckShowNoti();
		}

		// Token: 0x0600621D RID: 25117 RVA: 0x000C0C1F File Offset: 0x000BEE1F
		public void RemoveSeasonNoti()
		{
			this.seasonShowNoti = -999;
			this.CheckShowNoti();
		}

		// Token: 0x0600621E RID: 25118 RVA: 0x000C0C34 File Offset: 0x000BEE34
		public void ShowCurrentSeason()
		{
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			if (currentSeason != null)
			{
				this.currentSeason = currentSeason.id;
			}
		}

		// Token: 0x0600621F RID: 25119 RVA: 0x000C0C5C File Offset: 0x000BEE5C
		private void CheckShowNoti()
		{
			bool active = this.seasonShowNoti != -999;
			this.notiBadge.SafeActive(active);
		}

		// Token: 0x06006220 RID: 25120 RVA: 0x000C0C88 File Offset: 0x000BEE88
		protected override void OnDropdownReady()
		{
			base.OnDropdownReady();
			this.SetupToggles();
			HoverZoom hoverZoom;
			if (base.TryGetComponent<HoverZoom>(out hoverZoom))
			{
				hoverZoom.enabled = false;
			}
		}

		// Token: 0x06006221 RID: 25121 RVA: 0x000C0CB4 File Offset: 0x000BEEB4
		private void SetupToggles()
		{
			ScrollRect component = this.dropdownListRect.GetComponent<ScrollRect>();
			RectTransform rectTransform = (component != null) ? component.content : null;
			if (rectTransform != null)
			{
				Toggle[] componentsInChildren = rectTransform.GetComponentsInChildren<Toggle>();
				int num = 0;
				while (num < componentsInChildren.Length && num < this.listSeasonIds.Count)
				{
					Toggle toggle = componentsInChildren[num];
					if (!(toggle == null))
					{
						toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChange));
						toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChange));
						Transform transform = toggle.transform.Find("Noti");
						if (transform != null)
						{
							int num2 = this.listSeasonIds[num];
							bool active = this.seasonShowNoti != -999 && this.seasonShowNoti == num2;
							transform.SafeActive(active);
						}
					}
					num++;
				}
			}
		}

		// Token: 0x06006222 RID: 25122 RVA: 0x000C0D98 File Offset: 0x000BEF98
		private void OnToggleChange(bool isOn)
		{
			Action action = this.onToggleSeasonChange;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06006223 RID: 25123 RVA: 0x000C0DAC File Offset: 0x000BEFAC
		protected override void OnDropdownCanceled()
		{
			HoverZoom hoverZoom;
			if (base.TryGetComponent<HoverZoom>(out hoverZoom))
			{
				hoverZoom.enabled = true;
			}
		}

		// Token: 0x040022B0 RID: 8880
		private List<int> listSeasonIds = new List<int>();

		// Token: 0x040022B1 RID: 8881
		private int seasonShowNoti = -999;

		// Token: 0x040022B2 RID: 8882
		public Action onToggleSeasonChange;

		// Token: 0x040022B3 RID: 8883
		[SerializeField]
		private GameObject notiBadge;
	}
}
