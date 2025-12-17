using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CCA RID: 3274
	public class SimpleRuneView : MonoBehaviour, ICollectionRuneView
	{
		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06007287 RID: 29319 RVA: 0x000FB634 File Offset: 0x000F9834
		public ComponentLinker Linker
		{
			get
			{
				return this._linker;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06007288 RID: 29320 RVA: 0x000FB63C File Offset: 0x000F983C
		public RuneInfo RuneInfo
		{
			get
			{
				return this._runeInfo;
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06007289 RID: 29321 RVA: 0x000FB644 File Offset: 0x000F9844
		public TextMeshProUGUI TxtName
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtName");
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x0600728A RID: 29322 RVA: 0x000FB656 File Offset: 0x000F9856
		public TextMeshProUGUI TxtDesc
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtDesc");
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x0600728B RID: 29323 RVA: 0x000FB668 File Offset: 0x000F9868
		public TextMeshProUGUI TxtSeason
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtSeason");
			}
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x0600728C RID: 29324 RVA: 0x000FB67A File Offset: 0x000F987A
		public TextMeshProUGUI TxtRarity
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtRarity");
			}
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x0600728D RID: 29325 RVA: 0x000FB68C File Offset: 0x000F988C
		public Image ImgIcon
		{
			get
			{
				return this._linker.Get<Image>("ImgIcon");
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600728E RID: 29326 RVA: 0x000FB69E File Offset: 0x000F989E
		public Image ImgStar
		{
			get
			{
				return this._linker.Get<Image>("ImgStar");
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600728F RID: 29327 RVA: 0x000FB6B0 File Offset: 0x000F98B0
		public Image ImgRonin
		{
			get
			{
				return this._linker.Get<Image>("ImgRonin");
			}
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06007290 RID: 29328 RVA: 0x000FB6C2 File Offset: 0x000F98C2
		public Image ImgNonCraftable
		{
			get
			{
				return this._linker.Get<Image>("ImgNonCraftable");
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06007291 RID: 29329 RVA: 0x000FB6D4 File Offset: 0x000F98D4
		public Image ImgUndisenchantable
		{
			get
			{
				return this._linker.Get<Image>("ImgUndisenchantable");
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06007292 RID: 29330 RVA: 0x000FB6E6 File Offset: 0x000F98E6
		public Image ImgRarity
		{
			get
			{
				return this._linker.Get<Image>("ImgRarity");
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06007293 RID: 29331 RVA: 0x000FB6F8 File Offset: 0x000F98F8
		public Image ImgBG
		{
			get
			{
				return this._linker.Get<Image>("ImgBG");
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06007294 RID: 29332 RVA: 0x000FB70A File Offset: 0x000F990A
		public Image ImgClass
		{
			get
			{
				return this._linker.Get<Image>("ImgClass");
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06007295 RID: 29333 RVA: 0x000FB71C File Offset: 0x000F991C
		public TooltipSource TooltipSource
		{
			get
			{
				return this._linker.Get<TooltipSource>("TooltipSource");
			}
		}

		// Token: 0x06007296 RID: 29334 RVA: 0x000FB730 File Offset: 0x000F9930
		public void Setup(RuneInfo runeInfo)
		{
			if (runeInfo == null)
			{
				return;
			}
			this._runeInfo = runeInfo;
			AssetDB assetDB = Locators.AssetDB;
			ItemInfo itemInfo = runeInfo.Item();
			this.TxtName.SafeText(itemInfo.LName());
			this.TxtDesc.SafeText(itemInfo.LDesc());
			TMP_Text txtSeason = this.TxtSeason;
			SeasonInfo seasonInfo = runeInfo.Season();
			txtSeason.SafeText(((seasonInfo != null) ? seasonInfo.LShortName() : null) ?? I2L.season_none);
			this.TxtRarity.SafeText(runeInfo.GetRarityText());
			this.ImgIcon.SafeSprite(itemInfo.GetSprite());
			this.ImgRarity.SafeSprite(itemInfo.GetRaritySprite());
			this.ImgClass.SafeSprite(runeInfo.@class.GetSprite());
			this.ImgRonin.SafeActive(itemInfo.isNft);
			this.ImgNonCraftable.SafeActive(!runeInfo.craftable);
			this.ImgUndisenchantable.SafeActive(!runeInfo.disenchantable);
			this.ImgStar.SafeSprite(assetDB.Get<Sprite>("rarity/" + runeInfo.starImg));
			this.ImgStar.SafeActive(this.ImgStar.sprite != null);
			this.ImgBG.SafeSprite(runeInfo.GetSeasonalBGSprite());
			this.TooltipSource.staticText = itemInfo.id;
		}

		// Token: 0x04003000 RID: 12288
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003001 RID: 12289
		private RuneInfo _runeInfo;
	}
}
