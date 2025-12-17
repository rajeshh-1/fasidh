using System;
using Core;
using Spine.Unity;

namespace Axie
{
	// Token: 0x02000C9B RID: 3227
	public class AxieItemView : ItemView
	{
		// Token: 0x06007197 RID: 29079 RVA: 0x000072EE File Offset: 0x000054EE
		protected override void OnValidate()
		{
		}

		// Token: 0x06007198 RID: 29080 RVA: 0x000F81EC File Offset: 0x000F63EC
		public override void Setup(ItemInfo theItem)
		{
			base.Setup(theItem);
			if (!theItem.id.StartsWith("axie"))
			{
				return;
			}
			this.tmpName.SafeText(theItem.LName());
			StarterAxieInfo byItemId = Locator<DataSystem>.Instance.Get<StarterAxieInfos>(null).GetByItemId(theItem.id);
			string userID = GameServerAPI.LoginState.userID;
			string axiePackedId = BaseAxieData.ToPackedId("starter", (long)byItemId.axieId, userID);
			Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.graphic, axiePackedId, byItemId.genes, null, null, false, "", false);
		}

		// Token: 0x04002F44 RID: 12100
		public SkeletonGraphic graphic;
	}
}
