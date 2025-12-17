using System;
using UnityEngine.UI;

namespace UIManagement.Helper
{
	// Token: 0x020001E1 RID: 481
	public class NonDrawingGraphic : Graphic
	{
		// Token: 0x06000C02 RID: 3074 RVA: 0x000072EE File Offset: 0x000054EE
		public override void SetMaterialDirty()
		{
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000072EE File Offset: 0x000054EE
		public override void SetVerticesDirty()
		{
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x000226B0 File Offset: 0x000208B0
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
