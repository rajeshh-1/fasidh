using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x02000114 RID: 276
	public class RewardLine : MonoBehaviour
	{
		// Token: 0x060007E8 RID: 2024 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00015E22 File Offset: 0x00014022
		public List<RectTransform> Cells
		{
			get
			{
				return this._cells;
			}
		}

		// Token: 0x04000486 RID: 1158
		[SerializeField]
		private List<RectTransform> _cells;

		// Token: 0x04000487 RID: 1159
		private List<TMP_Text> _texts = new List<TMP_Text>();
	}
}
