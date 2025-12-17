using System;
using Axie;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x020000DE RID: 222
	public class AxieAvatarView : MonoBehaviour
	{
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00012720 File Offset: 0x00010920
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00012728 File Offset: 0x00010928
		public long FighterId { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00012731 File Offset: 0x00010931
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00012739 File Offset: 0x00010939
		public string FighterPackedId { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00012742 File Offset: 0x00010942
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0001274A File Offset: 0x0001094A
		public string Genes { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00012753 File Offset: 0x00010953
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0001275B File Offset: 0x0001095B
		public string AxieType { get; set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00012764 File Offset: 0x00010964
		public AxieAvatarView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new AxieAvatarView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040003DF RID: 991
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040003E4 RID: 996
		private AxieAvatarView.LinkerView _view;

		// Token: 0x020000DF RID: 223
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060006BA RID: 1722 RVA: 0x00012785 File Offset: 0x00010985
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000314 RID: 788
			// (get) Token: 0x060006BB RID: 1723 RVA: 0x00012794 File Offset: 0x00010994
			public Button button
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x17000315 RID: 789
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x000127A2 File Offset: 0x000109A2
			public AxieFigure graphicAxie
			{
				get
				{
					return this._linker.UnsafeGet<AxieFigure>(1);
				}
			}

			// Token: 0x17000316 RID: 790
			// (get) Token: 0x060006BD RID: 1725 RVA: 0x000127B0 File Offset: 0x000109B0
			public TooltipSource tooltipSource
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(2);
				}
			}

			// Token: 0x17000317 RID: 791
			// (get) Token: 0x060006BE RID: 1726 RVA: 0x000127BE File Offset: 0x000109BE
			public Image imgSelected
			{
				get
				{
					return this._linker.UnsafeGet<Image>(3);
				}
			}

			// Token: 0x17000318 RID: 792
			// (get) Token: 0x060006BF RID: 1727 RVA: 0x000127CC File Offset: 0x000109CC
			public TextMeshProUGUI txtHp
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x17000319 RID: 793
			// (get) Token: 0x060006C0 RID: 1728 RVA: 0x000127DA File Offset: 0x000109DA
			public Image imgHp
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x1700031A RID: 794
			// (get) Token: 0x060006C1 RID: 1729 RVA: 0x000127E8 File Offset: 0x000109E8
			public TextMeshProUGUI txtDead
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(6);
				}
			}

			// Token: 0x040003E5 RID: 997
			private ComponentLinker _linker;
		}
	}
}
