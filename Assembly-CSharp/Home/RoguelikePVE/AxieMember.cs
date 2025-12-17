using System;
using System.Collections.Generic;
using Axie;
using Coffee.UIExtensions;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x0200010F RID: 271
	public class AxieMember : MonoBehaviour
	{
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00015BE3 File Offset: 0x00013DE3
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00015BEB File Offset: 0x00013DEB
		public string PackedId { get; set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00015BF4 File Offset: 0x00013DF4
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00015BFC File Offset: 0x00013DFC
		public AxieData AxieData { get; set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00015C05 File Offset: 0x00013E05
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00015C0D File Offset: 0x00013E0D
		public List<string> BuffIds { get; set; } = new List<string>();

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00015C16 File Offset: 0x00013E16
		public RectTransform Hp
		{
			get
			{
				return this.View.hp;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00015C23 File Offset: 0x00013E23
		public AxieMember.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new AxieMember.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04000476 RID: 1142
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400047A RID: 1146
		private AxieMember.LinkerView _view;

		// Token: 0x02000110 RID: 272
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060007CC RID: 1996 RVA: 0x00015C57 File Offset: 0x00013E57
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x060007CD RID: 1997 RVA: 0x00015C66 File Offset: 0x00013E66
			public SpineRenderer axieFigure
			{
				get
				{
					return this._linker.UnsafeGet<SpineRenderer>(0);
				}
			}

			// Token: 0x1700037A RID: 890
			// (get) Token: 0x060007CE RID: 1998 RVA: 0x00015C74 File Offset: 0x00013E74
			public Image hpProgress
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x1700037B RID: 891
			// (get) Token: 0x060007CF RID: 1999 RVA: 0x00015C82 File Offset: 0x00013E82
			public UIGradient hpGradient
			{
				get
				{
					return this._linker.UnsafeGet<UIGradient>(2);
				}
			}

			// Token: 0x1700037C RID: 892
			// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00015C90 File Offset: 0x00013E90
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00015C9E File Offset: 0x00013E9E
			public CursorSource cursor
			{
				get
				{
					return this._linker.UnsafeGet<CursorSource>(4);
				}
			}

			// Token: 0x1700037E RID: 894
			// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00015CAC File Offset: 0x00013EAC
			public HoverZoom hoverZoom
			{
				get
				{
					return this._linker.UnsafeGet<HoverZoom>(5);
				}
			}

			// Token: 0x1700037F RID: 895
			// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00015CBA File Offset: 0x00013EBA
			public RectTransform hp
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x0400047B RID: 1147
			private ComponentLinker _linker;
		}
	}
}
