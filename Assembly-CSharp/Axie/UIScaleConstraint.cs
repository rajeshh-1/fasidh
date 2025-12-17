using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x0200090F RID: 2319
	[ExecuteInEditMode]
	public class UIScaleConstraint : UIBehaviour
	{
		// Token: 0x0600615E RID: 24926 RVA: 0x000BE2E3 File Offset: 0x000BC4E3
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			this.UpdateScale();
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x000BE2F4 File Offset: 0x000BC4F4
		private void UpdateScale()
		{
			if (this._rtTarget == null || this._rtScaler == null)
			{
				return;
			}
			Vector2 b = this._rtTarget.rect.size / this._designSize;
			this._rtScaler.localScale = Vector3.one * this._defaultScale * b;
		}

		// Token: 0x0400222E RID: 8750
		[SerializeField]
		private RectTransform _rtTarget;

		// Token: 0x0400222F RID: 8751
		[SerializeField]
		private RectTransform _rtScaler;

		// Token: 0x04002230 RID: 8752
		[SerializeField]
		private Vector2 _designSize;

		// Token: 0x04002231 RID: 8753
		[SerializeField]
		private float _defaultScale = 1f;
	}
}
