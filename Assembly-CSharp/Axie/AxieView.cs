using System;
using Axie.Notice;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B18 RID: 2840
	public class AxieView : MonoBehaviour
	{
		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06006992 RID: 27026 RVA: 0x000DB3D8 File Offset: 0x000D95D8
		public AxieData Axie
		{
			get
			{
				return this._axie;
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06006993 RID: 27027 RVA: 0x000DB3E0 File Offset: 0x000D95E0
		public SpineRenderer SpineRenderer
		{
			get
			{
				return this._linker.Get<SpineRenderer>("SpineRenderer");
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06006994 RID: 27028 RVA: 0x000DB3F2 File Offset: 0x000D95F2
		public BanAxieView BanView
		{
			get
			{
				return this._linker.Get<BanAxieView>("BanView");
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06006995 RID: 27029 RVA: 0x000DB404 File Offset: 0x000D9604
		public MetamorphPetalView MorphPetal
		{
			get
			{
				return this._linker.Get<MetamorphPetalView>("MorphPetal");
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06006996 RID: 27030 RVA: 0x000DB416 File Offset: 0x000D9616
		public NoticeBubble_UpgradeAxie NoticeUpgrade
		{
			get
			{
				return this._linker.Get<NoticeBubble_UpgradeAxie>("NoticeUpgrade");
			}
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06006997 RID: 27031 RVA: 0x000DB428 File Offset: 0x000D9628
		public NoticeBubble_Delegation NoticeDelegation
		{
			get
			{
				return this._linker.Get<NoticeBubble_Delegation>("NoticeDelegation");
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06006998 RID: 27032 RVA: 0x000DB43A File Offset: 0x000D963A
		public TooltipSource TooltipSource
		{
			get
			{
				return this._linker.Get<TooltipSource>("TooltipSource");
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06006999 RID: 27033 RVA: 0x000DB44C File Offset: 0x000D964C
		public Button Button
		{
			get
			{
				return this._linker.Get<Button>("Button");
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600699A RID: 27034 RVA: 0x000DB45E File Offset: 0x000D965E
		public TooltipAxieView TooltipAxieView
		{
			get
			{
				return this._linker.Get<TooltipAxieView>("TooltipAxieView");
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600699B RID: 27035 RVA: 0x000DB470 File Offset: 0x000D9670
		public AxieLockView LockView
		{
			get
			{
				return this._linker.Get<AxieLockView>("AxieLockView");
			}
		}

		// Token: 0x0600699C RID: 27036 RVA: 0x000DB484 File Offset: 0x000D9684
		public void Setup(AxieData axie)
		{
			this._axie = axie;
			this.SpineRenderer.RenderAsync(axie);
			if (this.BanView)
			{
				this.BanView.BanInfo = axie.bannedInfo;
			}
			if (this.NoticeUpgrade)
			{
				this.NoticeUpgrade.AxiePackedId = axie.PackedId;
			}
			if (this.NoticeDelegation)
			{
				this.NoticeDelegation.AxiePackedId = axie.PackedId;
			}
			if (this.TooltipAxieView)
			{
				this.TooltipAxieView.AxieId = axie.PackedId;
			}
			if (this.LockView)
			{
				this.LockView.Setup(axie);
			}
			if (this.MorphPetal)
			{
				this.MorphPetal.SetupIfWarning(axie, this._showPetalTooltip);
			}
		}

		// Token: 0x040029FF RID: 10751
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002A00 RID: 10752
		[SerializeField]
		private bool _showPetalTooltip = true;

		// Token: 0x04002A01 RID: 10753
		private AxieData _axie;
	}
}
