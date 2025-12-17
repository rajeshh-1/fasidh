using System;
using Axie;
using Core;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x0200017B RID: 379
	public class DisenchantRuneItemView : DisenchantItemView
	{
		// Token: 0x060009E2 RID: 2530 RVA: 0x0001C160 File Offset: 0x0001A360
		public override void Setup(ItemInfo item)
		{
			base.Setup(item);
			this._runeInfo = Locator<DataSystem>.Instance.Get<RuneInfos>(null).Get(item.id);
			Sprite sprite = Locators.AssetDB.Get<Sprite>("rarity/" + this._runeInfo.starImg);
			this._imgStar.SafeSprite(sprite);
			this._imgStar.SafeActive(sprite != null);
			base.SetupBackground(this._runeInfo.GetSeasonalBGSprite());
			base.SetSeason(this._runeInfo.Season());
			DisenchantItemView.SetClassImage(this._imgClass, this._runeInfo.@class);
		}

		// Token: 0x040005E3 RID: 1507
		private RuneInfo _runeInfo;
	}
}
