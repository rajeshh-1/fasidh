using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200092E RID: 2350
	public class FlowLayoutGroup : LayoutGroup
	{
		// Token: 0x060061F9 RID: 25081 RVA: 0x000C042C File Offset: 0x000BE62C
		public override void CalculateLayoutInputVertical()
		{
			float totalMin = (float)base.padding.vertical;
			base.SetLayoutInputForAxis(totalMin, this.totalHeight, -1f, 1);
		}

		// Token: 0x060061FA RID: 25082 RVA: 0x000C0459 File Offset: 0x000BE659
		public override void SetLayoutHorizontal()
		{
			this.SetCellsAlongAxis();
		}

		// Token: 0x060061FB RID: 25083 RVA: 0x000C0459 File Offset: 0x000BE659
		public override void SetLayoutVertical()
		{
			this.SetCellsAlongAxis();
		}

		// Token: 0x060061FC RID: 25084 RVA: 0x000C0464 File Offset: 0x000BE664
		private void SetCellsAlongAxis()
		{
			float x = base.rectTransform.rect.size.x;
			Vector2 size = base.rectTransform.rect.size;
			Vector2 vector = default(Vector2);
			float num = 0f;
			this.totalHeight = (float)base.padding.top;
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < base.rectChildren.Count; i++)
			{
				float num2 = base.rectChildren[i].rect.width;
				FlowLayoutElement component = base.rectChildren[i].GetComponent<FlowLayoutElement>();
				bool flag = false;
				if (component)
				{
					num2 = component.preferredWidth;
					if (component.lineBreak)
					{
						flag = component.lineBreak;
					}
				}
				if (flag || num + num2 > x)
				{
					num = 0f;
					this.totalHeight += this.cellHeight + this.spacing.y;
				}
				base.SetChildAlongAxis(base.rectChildren[i], 0, vector.x + num, num2);
				base.SetChildAlongAxis(base.rectChildren[i], 1, vector.y + this.totalHeight, this.cellHeight);
				num += num2 + this.spacing.x;
			}
			this.totalHeight += ((base.rectChildren.Count > 0) ? this.cellHeight : 0f) + (float)base.padding.bottom;
			base.rectTransform.sizeDelta = new Vector2(base.rectTransform.sizeDelta.x, this.totalHeight);
		}

		// Token: 0x04002298 RID: 8856
		[SerializeField]
		protected float cellHeight = 50f;

		// Token: 0x04002299 RID: 8857
		[SerializeField]
		protected Vector2 spacing = Vector2.zero;

		// Token: 0x0400229A RID: 8858
		private float totalHeight;
	}
}
