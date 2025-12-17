using System;
using Core;
using TMPro;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x02000131 RID: 305
	public class StatisticsLineItem : MonoBehaviour
	{
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00017391 File Offset: 0x00015591
		public StatisticsLineItem.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new StatisticsLineItem.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040004DC RID: 1244
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040004DD RID: 1245
		private StatisticsLineItem.LinkerView _view;

		// Token: 0x02000132 RID: 306
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600086D RID: 2157 RVA: 0x000173B2 File Offset: 0x000155B2
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x0600086E RID: 2158 RVA: 0x000173C1 File Offset: 0x000155C1
			public TextMeshProUGUI txtCaption
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x0600086F RID: 2159 RVA: 0x000173CF File Offset: 0x000155CF
			public TextMeshProUGUI txtValue
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x040004DE RID: 1246
			private ComponentLinker _linker;
		}
	}
}
