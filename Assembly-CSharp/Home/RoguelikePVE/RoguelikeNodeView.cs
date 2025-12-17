using System;
using Axie;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x0200010A RID: 266
	public class RoguelikeNodeView : MonoBehaviour
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00015957 File Offset: 0x00013B57
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x0001595F File Offset: 0x00013B5F
		public ChimeraNodeInfo Node { get; set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00015968 File Offset: 0x00013B68
		public RoguelikeNodeView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeNodeView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04000469 RID: 1129
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400046B RID: 1131
		private RoguelikeNodeView.LinkerView _view;

		// Token: 0x0200010B RID: 267
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060007AB RID: 1963 RVA: 0x00015989 File Offset: 0x00013B89
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000366 RID: 870
			// (get) Token: 0x060007AC RID: 1964 RVA: 0x00015998 File Offset: 0x00013B98
			public TextMeshProUGUI txtName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x17000367 RID: 871
			// (get) Token: 0x060007AD RID: 1965 RVA: 0x000159A6 File Offset: 0x00013BA6
			public RectTransform rtAnchorTop
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x17000368 RID: 872
			// (get) Token: 0x060007AE RID: 1966 RVA: 0x000159B4 File Offset: 0x00013BB4
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x060007AF RID: 1967 RVA: 0x000159C2 File Offset: 0x00013BC2
			public UIGrayScale grayscale
			{
				get
				{
					return this._linker.UnsafeGet<UIGrayScale>(3);
				}
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x060007B0 RID: 1968 RVA: 0x000159D0 File Offset: 0x00013BD0
			public Image imgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x1700036B RID: 875
			// (get) Token: 0x060007B1 RID: 1969 RVA: 0x000159DE File Offset: 0x00013BDE
			public Image imgLocked
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x060007B2 RID: 1970 RVA: 0x000159EC File Offset: 0x00013BEC
			public RectTransform rtStamina
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x060007B3 RID: 1971 RVA: 0x000159FA File Offset: 0x00013BFA
			public TextMeshProUGUI txtStamina
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(7);
				}
			}

			// Token: 0x0400046C RID: 1132
			private ComponentLinker _linker;
		}
	}
}
