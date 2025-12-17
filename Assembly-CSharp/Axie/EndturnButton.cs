using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x02000835 RID: 2101
	public class EndturnButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		// Token: 0x06005CE6 RID: 23782 RVA: 0x000AE9EF File Offset: 0x000ACBEF
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.PostCardBattleEvent(CardBattleEventID.OnHoverEndturn);
		}

		// Token: 0x06005CE7 RID: 23783 RVA: 0x000AE9F9 File Offset: 0x000ACBF9
		public void OnClick()
		{
			if (Time.realtimeSinceStartup - this.lastClickedAt <= 3f)
			{
				return;
			}
			this.lastClickedAt = Time.realtimeSinceStartup;
			UnityEvent unityEvent = this.onClick;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x04001E0A RID: 7690
		public UnityEvent onClick;

		// Token: 0x04001E0B RID: 7691
		private float lastClickedAt;
	}
}
