using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000817 RID: 2071
	public class SafeArea : MonoBehaviour
	{
		// Token: 0x06005C6D RID: 23661 RVA: 0x000AD7AC File Offset: 0x000AB9AC
		private void Awake()
		{
			this.rectTransform = base.GetComponent<RectTransform>();
			this.Refresh();
		}

		// Token: 0x06005C6E RID: 23662 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
		private void Update()
		{
			this.Refresh();
		}

		// Token: 0x06005C6F RID: 23663 RVA: 0x000AD7C8 File Offset: 0x000AB9C8
		private void Refresh()
		{
			if (Screen.orientation != this.orientation)
			{
				this.orientation = Screen.orientation;
				this._safeLeft = (this.orientation == ScreenOrientation.Landscape);
				this._safeRight = (this.orientation == ScreenOrientation.LandscapeRight);
				this.ApplySafeArea(Screen.safeArea);
			}
			Rect safeArea = Screen.safeArea;
			if (safeArea != this.lastSafeArea)
			{
				this.ApplySafeArea(safeArea);
			}
		}

		// Token: 0x06005C70 RID: 23664 RVA: 0x000AD834 File Offset: 0x000ABA34
		private void ApplySafeArea(Rect safeArea)
		{
			this.lastSafeArea = safeArea;
			Vector2 position = safeArea.position;
			Vector2 vector = safeArea.position + safeArea.size;
			position.x /= (float)Screen.width;
			position.y /= (float)Screen.height;
			vector.x /= (float)Screen.width;
			vector.y /= (float)Screen.height;
			position.x = (this._safeLeft ? position.x : 0f);
			position.y = (this._safeBottom ? position.y : 0f);
			vector.x = (this._safeRight ? vector.x : 1f);
			vector.y = (this._safeTop ? vector.y : 1f);
			this.rectTransform.anchorMin = position;
			this.rectTransform.anchorMax = vector;
		}

		// Token: 0x04001D70 RID: 7536
		[SerializeField]
		private bool _safeLeft = true;

		// Token: 0x04001D71 RID: 7537
		[SerializeField]
		private bool _safeRight = true;

		// Token: 0x04001D72 RID: 7538
		[SerializeField]
		private bool _safeTop = true;

		// Token: 0x04001D73 RID: 7539
		[SerializeField]
		private bool _safeBottom = true;

		// Token: 0x04001D74 RID: 7540
		private Rect lastSafeArea = Rect.zero;

		// Token: 0x04001D75 RID: 7541
		private RectTransform rectTransform;

		// Token: 0x04001D76 RID: 7542
		private ScreenOrientation orientation = ScreenOrientation.Landscape;
	}
}
