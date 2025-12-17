using System;
using Axie;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x020000E0 RID: 224
	public class BuffItemView : MonoBehaviour
	{
		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x000127F6 File Offset: 0x000109F6
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x000127FE File Offset: 0x000109FE
		public string BuffId { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00012807 File Offset: 0x00010A07
		public BuffItemView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new BuffItemView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040003E6 RID: 998
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040003E8 RID: 1000
		private BuffItemView.LinkerView _view;

		// Token: 0x020000E1 RID: 225
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060006C6 RID: 1734 RVA: 0x00012828 File Offset: 0x00010A28
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700031D RID: 797
			// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00012837 File Offset: 0x00010A37
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x1700031E RID: 798
			// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00012845 File Offset: 0x00010A45
			public Image imgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x1700031F RID: 799
			// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00012853 File Offset: 0x00010A53
			public Image imgSelected
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x17000320 RID: 800
			// (get) Token: 0x060006CA RID: 1738 RVA: 0x00012861 File Offset: 0x00010A61
			public TooltipSource tooltipSource
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(3);
				}
			}

			// Token: 0x040003E9 RID: 1001
			private ComponentLinker _linker;
		}
	}
}
