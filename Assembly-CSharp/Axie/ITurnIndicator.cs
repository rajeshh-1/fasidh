using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200079A RID: 1946
	public class ITurnIndicator : MonoBehaviour
	{
		// Token: 0x06005AB3 RID: 23219 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Reverse()
		{
		}

		// Token: 0x06005AB4 RID: 23220 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void SetCurrentTurn(uint playerIndex, bool yourTurn, Action onComplete = null)
		{
		}

		// Token: 0x06005AB5 RID: 23221 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void SetTurnNumber(uint turnNumber)
		{
		}
	}
}
