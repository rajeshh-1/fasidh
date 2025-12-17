using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x0200115F RID: 4447
	public class CursorSource : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x060085DA RID: 34266 RVA: 0x00135B9E File Offset: 0x00133D9E
		private void OnDisable()
		{
			if (this.inside)
			{
				this.inside = false;
				if (CursorManager.instance != null)
				{
					CursorManager.instance.ResetCursor();
				}
			}
		}

		// Token: 0x060085DB RID: 34267 RVA: 0x00135BC6 File Offset: 0x00133DC6
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (CursorManager.instance != null)
			{
				CursorManager.instance.SetCursor(this.cursor);
			}
			this.inside = true;
		}

		// Token: 0x060085DC RID: 34268 RVA: 0x00135BEC File Offset: 0x00133DEC
		public void OnPointerExit(PointerEventData eventData)
		{
			if (CursorManager.instance != null)
			{
				CursorManager.instance.ResetCursor();
			}
			this.inside = false;
		}

		// Token: 0x04003F00 RID: 16128
		public CursorType cursor = CursorType.hand;

		// Token: 0x04003F01 RID: 16129
		private bool inside;
	}
}
