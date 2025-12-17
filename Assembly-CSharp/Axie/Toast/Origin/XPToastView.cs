using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Toast.Core;
using Core;
using TMPro;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012B2 RID: 4786
	public class XPToastView : ToastViewBase<XPToast>
	{
		// Token: 0x06008C48 RID: 35912 RVA: 0x0014C38C File Offset: 0x0014A58C
		protected override void OnFilledData()
		{
			this.txtXp.SafeText(string.Format("+{0}", this.data.data.gainedXP));
			this.txtLevel.SafeText(I2L.level_number.Replace("{number}", this.data.data.nextLevel.ToString()));
			this.maxIcon.SafeActive(this.data.data.isMax);
			AxieData axieData = GameServerAPI.AxiesData.Items.FirstOrDefault((AxieData x) => AxieTypeUtils.IsRonin(x.axieType) && x.id == (long)this.data.data.axieID);
			if (axieData != null)
			{
				this.txtLevel.SafeActive(this.data.data.level < this.data.data.nextLevel);
				this.spineRenderer.SafeActive(true);
				this.spineRenderer.RenderAsync(axieData);
			}
			else
			{
				this.txtLevel.SafeActive(false);
				this.spineRenderer.SafeActive(false);
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			BlessingInfos blessingInfos = instance.Get<BlessingInfos>(null);
			ValueTuple<UserBlessing, BlessingInfo> valueTuple = instance.Get<UserBlessingData>(null).Select(delegate(UserBlessing userBlessing)
			{
				BlessingInfo item = blessingInfos.Get(userBlessing.blessingID);
				return new ValueTuple<UserBlessing, BlessingInfo>(userBlessing, item);
			}).FirstOrDefault(([TupleElementNames(new string[]
			{
				"userBlessing",
				"blessing"
			})] ValueTuple<UserBlessing, BlessingInfo> x) => x.Item2.GetBoosters().Count > 0);
			this.blessingIcon.SafeActive(valueTuple.Item2 != null);
			this.RebuildLayout_ForChildren(base.GetComponent<RectTransform>(), null);
		}

		// Token: 0x06008C49 RID: 35913 RVA: 0x0014C509 File Offset: 0x0014A709
		public void OnClickButton()
		{
			this.data.OnClick.Invoke(this.data);
		}

		// Token: 0x0400430C RID: 17164
		[SerializeField]
		private SpineRenderer spineRenderer;

		// Token: 0x0400430D RID: 17165
		[SerializeField]
		private GameObject maxIcon;

		// Token: 0x0400430E RID: 17166
		[SerializeField]
		private GameObject blessingIcon;

		// Token: 0x0400430F RID: 17167
		[SerializeField]
		private TextMeshProUGUI txtXp;

		// Token: 0x04004310 RID: 17168
		[SerializeField]
		private TextMeshProUGUI txtLevel;
	}
}
