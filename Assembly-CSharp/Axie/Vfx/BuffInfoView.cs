using System;
using TMPro;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200136D RID: 4973
	public class BuffInfoView : MonoBehaviour
	{
		// Token: 0x06008FEE RID: 36846 RVA: 0x00158BB5 File Offset: 0x00156DB5
		public void Setup(BuffInfo info)
		{
			this.tmpId.SafeText(info.id);
			this.tmpName.SafeText(info.name);
			this.tmpType.SafeText(info.type);
		}

		// Token: 0x040045FB RID: 17915
		public TextMeshProUGUI tmpId;

		// Token: 0x040045FC RID: 17916
		public TextMeshProUGUI tmpName;

		// Token: 0x040045FD RID: 17917
		public TextMeshProUGUI tmpType;
	}
}
