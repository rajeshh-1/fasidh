using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CC9 RID: 3273
	public class SimpleCharmView : MonoBehaviour
	{
		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06007275 RID: 29301 RVA: 0x000FB3C2 File Offset: 0x000F95C2
		public ComponentLinker Linker
		{
			get
			{
				return this._linker;
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x06007276 RID: 29302 RVA: 0x000FB3CA File Offset: 0x000F95CA
		public CharmInfo CharmInfo
		{
			get
			{
				return this._charmInfo;
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06007277 RID: 29303 RVA: 0x000FB3D2 File Offset: 0x000F95D2
		public TextMeshProUGUI TxtName
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtName");
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06007278 RID: 29304 RVA: 0x000FB3E4 File Offset: 0x000F95E4
		public TextMeshProUGUI TxtDesc
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtDesc");
			}
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06007279 RID: 29305 RVA: 0x000FB3F6 File Offset: 0x000F95F6
		public TextMeshProUGUI TxtSeason
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtSeason");
			}
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x0600727A RID: 29306 RVA: 0x000FB408 File Offset: 0x000F9608
		public TextMeshProUGUI TxtRarity
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtRarity");
			}
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x0600727B RID: 29307 RVA: 0x000FB41A File Offset: 0x000F961A
		public TextMeshProUGUI TxtPotentialPoint
		{
			get
			{
				return this._linker.Get<TextMeshProUGUI>("TxtPotentialPoint");
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x0600727C RID: 29308 RVA: 0x000FB42C File Offset: 0x000F962C
		public Image ImgIcon
		{
			get
			{
				return this._linker.Get<Image>("ImgIcon");
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x0600727D RID: 29309 RVA: 0x000FB43E File Offset: 0x000F963E
		public Image ImgStar
		{
			get
			{
				return this._linker.Get<Image>("ImgStar");
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x0600727E RID: 29310 RVA: 0x000FB450 File Offset: 0x000F9650
		public Image ImgRonin
		{
			get
			{
				return this._linker.Get<Image>("ImgRonin");
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x0600727F RID: 29311 RVA: 0x000FB462 File Offset: 0x000F9662
		public Image ImgNonCraftable
		{
			get
			{
				return this._linker.Get<Image>("ImgNonCraftable");
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06007280 RID: 29312 RVA: 0x000FB474 File Offset: 0x000F9674
		public Image ImgUndisenchantable
		{
			get
			{
				return this._linker.Get<Image>("ImgUndisenchantable");
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06007281 RID: 29313 RVA: 0x000FB486 File Offset: 0x000F9686
		public Image ImgRarity
		{
			get
			{
				return this._linker.Get<Image>("ImgRarity");
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06007282 RID: 29314 RVA: 0x000FB498 File Offset: 0x000F9698
		public Image ImgBG
		{
			get
			{
				return this._linker.Get<Image>("ImgBG");
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06007283 RID: 29315 RVA: 0x000FB4AA File Offset: 0x000F96AA
		public Image ImgClass
		{
			get
			{
				return this._linker.Get<Image>("ImgClass");
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06007284 RID: 29316 RVA: 0x000FB4BC File Offset: 0x000F96BC
		public TooltipSource TooltipSource
		{
			get
			{
				return this._linker.Get<TooltipSource>("TooltipSource");
			}
		}

		// Token: 0x06007285 RID: 29317 RVA: 0x000FB4D0 File Offset: 0x000F96D0
		public void Setup(CharmInfo charmInfo)
		{
			if (charmInfo == null)
			{
				return;
			}
			this._charmInfo = charmInfo;
			AssetDB assetDB = Locators.AssetDB;
			ItemInfo itemInfo = charmInfo.Item();
			this.TxtName.SafeText(itemInfo.LName());
			this.TxtDesc.SafeText(itemInfo.LDesc());
			TMP_Text txtSeason = this.TxtSeason;
			SeasonInfo seasonInfo = charmInfo.Season();
			txtSeason.SafeText(((seasonInfo != null) ? seasonInfo.LShortName() : null) ?? I2L.season_none);
			this.TxtRarity.SafeText(charmInfo.GetRarityText());
			this.TxtPotentialPoint.SafeText(charmInfo.potentialPoint);
			this.ImgIcon.SafeSprite(itemInfo.GetSprite());
			this.ImgRarity.SafeSprite(itemInfo.GetRaritySprite());
			this.ImgClass.SafeSprite(charmInfo.@class.GetSprite());
			this.ImgRonin.SafeActive(itemInfo.isNft);
			this.ImgNonCraftable.SafeActive(!charmInfo.craftable);
			this.ImgUndisenchantable.SafeActive(!charmInfo.disenchantable);
			this.ImgStar.SafeSprite(assetDB.Get<Sprite>("rarity/" + charmInfo.starImg));
			this.ImgStar.SafeActive(this.ImgStar.sprite != null);
			this.ImgBG.SafeSprite(charmInfo.GetSeasonalBGSprite());
			this.TooltipSource.staticText = itemInfo.id;
		}

		// Token: 0x04002FFE RID: 12286
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002FFF RID: 12287
		private CharmInfo _charmInfo;
	}
}
