using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000826 RID: 2086
	public class PickCardParam
	{
		// Token: 0x06005C9A RID: 23706 RVA: 0x000AE3B5 File Offset: 0x000AC5B5
		public PickCardParam(string fighterId, BattleCardInfo cardInfo, Vector2 initPosition, float initScale, float delay = 0f, float duration = 0.25f)
		{
			this.fighterId = fighterId;
			this.cardInfo = cardInfo;
			this.initPosition = initPosition;
			this.initScale = initScale;
			this.delay = delay;
			this.duration = duration;
		}

		// Token: 0x04001DBD RID: 7613
		public string fighterId;

		// Token: 0x04001DBE RID: 7614
		public BattleCardInfo cardInfo;

		// Token: 0x04001DBF RID: 7615
		public float delay;

		// Token: 0x04001DC0 RID: 7616
		public float duration;

		// Token: 0x04001DC1 RID: 7617
		public Vector2 initPosition;

		// Token: 0x04001DC2 RID: 7618
		public float initScale;
	}
}
