using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AF5 RID: 2805
	public class AxieCellView : MonoBehaviour
	{
		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060068B9 RID: 26809 RVA: 0x000D8F64 File Offset: 0x000D7164
		public MorphClassView ClassView
		{
			get
			{
				return this._linker.UnsafeGet<MorphClassView>(0);
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060068BA RID: 26810 RVA: 0x000D8F72 File Offset: 0x000D7172
		public Image ImgRune
		{
			get
			{
				return this._linker.UnsafeGet<Image>(1);
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060068BB RID: 26811 RVA: 0x000D8F80 File Offset: 0x000D7180
		public Image ImgAxieType
		{
			get
			{
				return this._linker.UnsafeGet<Image>(2);
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060068BC RID: 26812 RVA: 0x000D8F8E File Offset: 0x000D718E
		public Image ImgFavorite
		{
			get
			{
				return this._linker.UnsafeGet<Image>(3);
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060068BD RID: 26813 RVA: 0x000D8F9C File Offset: 0x000D719C
		public RectTransform TFUpgradable
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(4);
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060068BE RID: 26814 RVA: 0x000D8FAA File Offset: 0x000D71AA
		public TextMeshProUGUI TextLevel
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(5);
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060068BF RID: 26815 RVA: 0x000D8FB8 File Offset: 0x000D71B8
		public TextMeshProUGUI TextName
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(6);
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060068C0 RID: 26816 RVA: 0x000D8FC6 File Offset: 0x000D71C6
		public SpineRenderer SpineRenderer
		{
			get
			{
				return this._linker.UnsafeGet<SpineRenderer>(7);
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x060068C1 RID: 26817 RVA: 0x000D8FD4 File Offset: 0x000D71D4
		public BanAxieView BanView
		{
			get
			{
				return this._linker.UnsafeGet<BanAxieView>(8);
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x060068C2 RID: 26818 RVA: 0x000D8FE2 File Offset: 0x000D71E2
		public RectTransform Delegating
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(9);
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x060068C3 RID: 26819 RVA: 0x000D8FF1 File Offset: 0x000D71F1
		public TimeIcon Delegated
		{
			get
			{
				return this._linker.UnsafeGet<TimeIcon>(10);
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x060068C4 RID: 26820 RVA: 0x000D9000 File Offset: 0x000D7200
		public Image ImgRCRemove
		{
			get
			{
				return this._linker.UnsafeGet<Image>(11);
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x060068C5 RID: 26821 RVA: 0x000D900F File Offset: 0x000D720F
		public MetamorphPetalView MorphPetal
		{
			get
			{
				return this._linker.UnsafeGet<MetamorphPetalView>(12);
			}
		}

		// Token: 0x060068C6 RID: 26822 RVA: 0x000D9020 File Offset: 0x000D7220
		public void Setup(AxieData axieData)
		{
			this._axieData = axieData;
			this.TextName.text = this._axieData.Name();
			this.ClassView.SetClass(this._axieData.morphOrOriginClass).ShowFrameMorph(this._axieData.IsClassMorphed());
			this.ImgAxieType.sprite = this._axieData.GetAxieTypeSprite();
			this.ImgFavorite.gameObject.SetActive(ClientData.CommonData.IsFavoriteAxie(this._axieData.id));
			this.BanView.BanInfo = axieData.bannedInfo;
			this.TFUpgradable.gameObject.SetActive(axieData.IsStarterUpgradable());
			this.SpineRenderer.RenderAsync(axieData);
			this.ImgRCRemove.gameObject.SetActive(axieData.ShouldShowRCWarning());
			this.MorphPetal.SetupIfWarning(axieData, true);
			this.UpdateRune();
			this.UpdateTextLevel();
			this.UpdateDelegation();
		}

		// Token: 0x060068C7 RID: 26823 RVA: 0x000D9114 File Offset: 0x000D7314
		private void UpdateRune()
		{
			AssetDB instance = Locator<AssetDB>.Instance;
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(this._axieData.Id);
			string text;
			if (axieConfig == null)
			{
				text = null;
			}
			else
			{
				List<string> runes = axieConfig.runes;
				text = ((runes != null) ? runes.FirstOrDefault<string>() : null);
			}
			string text2 = text;
			if (!string.IsNullOrEmpty(text2))
			{
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(text2);
				this.ImgRune.sprite = instance.Get<Sprite>(itemInfo.image);
				TooltipSource tooltipSource;
				if (this.ImgRune.TryGetComponent<TooltipSource>(out tooltipSource))
				{
					tooltipSource.staticText = text2;
				}
			}
			this.ImgRune.gameObject.SetActive(!string.IsNullOrEmpty(text2));
		}

		// Token: 0x060068C8 RID: 26824 RVA: 0x000D91B8 File Offset: 0x000D73B8
		private void UpdateTextLevel()
		{
			if (this._axieData.axieType.IsRonin())
			{
				this.TextLevel.text = I2L.level_number.Replace("{number}", this._axieData.xp.currentLevel.ToString());
			}
			this.TextLevel.gameObject.SetActive(this._axieData.axieType.IsRonin());
		}

		// Token: 0x060068C9 RID: 26825 RVA: 0x000D9228 File Offset: 0x000D7428
		private void UpdateDelegation()
		{
			TooltipAxieView component = this.Delegating.GetComponent<TooltipAxieView>();
			TooltipAxieView component2 = this.Delegated.GetComponent<TooltipAxieView>();
			component.AxieId = this._axieData.PackedId;
			component2.AxieId = this._axieData.PackedId;
			this.Delegating.SafeActive(this._axieData.IsDelegating());
			this.Delegated.SafeActive(this._axieData.IsDelegated());
			if (this._axieData.IsDelegated())
			{
				double hour = TimestampUtils.Offset_Hours(TimestampUtils.FromSeconds(this._axieData.ownership.ExpiredTime), DateTime.UtcNow);
				this.Delegated.SetHour(hour);
			}
		}

		// Token: 0x040029B9 RID: 10681
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040029BA RID: 10682
		private AxieData _axieData;
	}
}
