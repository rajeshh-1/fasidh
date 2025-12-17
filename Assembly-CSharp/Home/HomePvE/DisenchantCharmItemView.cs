using System;
using Axie;
using Core;
using TMPro;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x02000178 RID: 376
	public class DisenchantCharmItemView : DisenchantItemView
	{
		// Token: 0x060009D2 RID: 2514 RVA: 0x0001BEB4 File Offset: 0x0001A0B4
		public override void Setup(ItemInfo item)
		{
			base.Setup(item);
			this._charmInfo = Locator<DataSystem>.Instance.Get<CharmInfos>(null).Get(item.id);
			TMP_Text txtPotentialPoint = this._txtPotentialPoint;
			CharmInfo charmInfo = this._charmInfo;
			txtPotentialPoint.SafeText(((charmInfo != null) ? charmInfo.potentialPoint.ToString() : null) ?? "");
			this._txtPotentialPoint.SafeColor(Color.white);
			base.SetupBackground(this._charmInfo.seasonId);
			base.SetSeason(this._charmInfo.Season());
			DisenchantItemView.SetClassImage(this._imgClass, this._charmInfo.@class);
		}

		// Token: 0x040005D4 RID: 1492
		[SerializeField]
		private TMP_Text _txtPotentialPoint;

		// Token: 0x040005D5 RID: 1493
		private CharmInfo _charmInfo;
	}
}
