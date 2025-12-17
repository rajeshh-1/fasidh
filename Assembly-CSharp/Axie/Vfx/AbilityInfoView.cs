using System;
using TMPro;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001378 RID: 4984
	public class AbilityInfoView : MonoBehaviour
	{
		// Token: 0x06009021 RID: 36897 RVA: 0x00159539 File Offset: 0x00157739
		public void Setup(BaseCardInfo cardInfo)
		{
			this.tmpAbilityId.SafeText(cardInfo.abilityId);
			this.tmpAbilityName.SafeText(cardInfo.LName());
			this.tmpAttackType.SafeText(cardInfo.attackType);
		}

		// Token: 0x04004620 RID: 17952
		public TextMeshProUGUI tmpAbilityId;

		// Token: 0x04004621 RID: 17953
		public TextMeshProUGUI tmpAbilityName;

		// Token: 0x04004622 RID: 17954
		public TextMeshProUGUI tmpAttackType;
	}
}
