using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011D0 RID: 4560
	public class ClickOutside : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x060087AA RID: 34730 RVA: 0x0013BE4B File Offset: 0x0013A04B
		private void Update()
		{
			if (Input.GetMouseButtonDown(0) && !this._isEnter)
			{
				Button.ButtonClickedEvent buttonClickedEvent = this.onClickOutside;
				if (buttonClickedEvent == null)
				{
					return;
				}
				buttonClickedEvent.Invoke();
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x060087AB RID: 34731 RVA: 0x0013BE6D File Offset: 0x0013A06D
		// (set) Token: 0x060087AC RID: 34732 RVA: 0x0013BE75 File Offset: 0x0013A075
		public Button.ButtonClickedEvent onClick
		{
			get
			{
				return this.onClickOutside;
			}
			set
			{
				this.onClickOutside = value;
			}
		}

		// Token: 0x060087AD RID: 34733 RVA: 0x0013BE7E File Offset: 0x0013A07E
		public void OnPointerEnter(PointerEventData eventData)
		{
			this._isEnter = true;
		}

		// Token: 0x060087AE RID: 34734 RVA: 0x0013BE87 File Offset: 0x0013A087
		public void OnPointerExit(PointerEventData eventData)
		{
			this._isEnter = false;
		}

		// Token: 0x04004038 RID: 16440
		[SerializeField]
		private Button.ButtonClickedEvent onClickOutside;

		// Token: 0x04004039 RID: 16441
		private bool _isEnter;
	}
}
