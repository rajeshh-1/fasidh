using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000819 RID: 2073
	public class SafeAreaSpace : MonoBehaviour
	{
		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06005C72 RID: 23666 RVA: 0x000AD966 File Offset: 0x000ABB66
		// (set) Token: 0x06005C73 RID: 23667 RVA: 0x000AD96E File Offset: 0x000ABB6E
		public SafeAreaPosition Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
				this.UpdatePreferredSize();
			}
		}

		// Token: 0x06005C74 RID: 23668 RVA: 0x000AD97D File Offset: 0x000ABB7D
		private void Awake()
		{
			this.UpdatePreferredSize();
		}

		// Token: 0x06005C75 RID: 23669 RVA: 0x000AD988 File Offset: 0x000ABB88
		private void UpdatePreferredSize()
		{
			Rect safeArea = Screen.safeArea;
			Vector2 vector = safeArea.position;
			Vector2 vector2 = safeArea.position + safeArea.size;
			vector.x /= (float)Screen.width;
			vector.y /= (float)Screen.height;
			vector2.x /= (float)Screen.width;
			vector2.y /= (float)Screen.height;
			Vector2 sizeDelta = base.GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>().sizeDelta;
			switch (this.position)
			{
			case SafeAreaPosition.None:
				this._layoutElement.preferredWidth = 0f;
				this._layoutElement.preferredHeight = 0f;
				return;
			case SafeAreaPosition.Top:
				this._layoutElement.preferredWidth = 0f;
				this._layoutElement.minHeight = (this._layoutElement.preferredHeight = vector.y * sizeDelta.y);
				return;
			case SafeAreaPosition.Bottom:
				this._layoutElement.preferredWidth = 0f;
				this._layoutElement.minHeight = (this._layoutElement.preferredHeight = (1f - vector2.y) * sizeDelta.y);
				return;
			case SafeAreaPosition.Left:
				this._layoutElement.minWidth = (this._layoutElement.preferredWidth = vector.x * sizeDelta.x);
				this._layoutElement.preferredHeight = 0f;
				return;
			case SafeAreaPosition.Right:
				this._layoutElement.minWidth = (this._layoutElement.preferredWidth = (1f - vector2.x) * sizeDelta.x);
				this._layoutElement.preferredHeight = 0f;
				return;
			default:
				return;
			}
		}

		// Token: 0x04001D7D RID: 7549
		[SerializeField]
		private SafeAreaPosition position;

		// Token: 0x04001D7E RID: 7550
		[SerializeField]
		private LayoutElement _layoutElement;
	}
}
