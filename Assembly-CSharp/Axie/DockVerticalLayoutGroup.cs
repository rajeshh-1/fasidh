using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200091E RID: 2334
	public class DockVerticalLayoutGroup : LayoutGroup
	{
		// Token: 0x060061A2 RID: 24994 RVA: 0x000BF08B File Offset: 0x000BD28B
		public override void CalculateLayoutInputVertical()
		{
			base.SetLayoutInputForAxis(0f, -1f, -1f, 1);
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x000BF0A3 File Offset: 0x000BD2A3
		public override void SetLayoutHorizontal()
		{
			this.SetCellsAlongAxis();
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x000BF0A3 File Offset: 0x000BD2A3
		public override void SetLayoutVertical()
		{
			this.SetCellsAlongAxis();
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x000BF0AC File Offset: 0x000BD2AC
		private void SetCellsAlongAxis()
		{
			float x = base.rectTransform.rect.size.x;
			float y = base.rectTransform.rect.size.y;
			float num = 0f;
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < base.rectChildren.Count; i++)
			{
				float num2 = base.rectChildren[i].rect.height;
				bool flag = i == base.rectChildren.Count - 1;
				if (flag)
				{
					num2 = Mathf.Max(0f, y - num);
				}
				base.SetChildAlongAxis(base.rectChildren[i], 0, 0f, x);
				base.SetChildAlongAxis(base.rectChildren[i], 1, num, num2);
				num += num2 + (flag ? 0f : this.spacing);
			}
		}

		// Token: 0x04002263 RID: 8803
		[SerializeField]
		protected float spacing;
	}
}
