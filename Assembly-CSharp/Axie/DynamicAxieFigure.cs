using System;
using System.Numerics;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AE1 RID: 2785
	public class DynamicAxieFigure : MonoBehaviour
	{
		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06006851 RID: 26705 RVA: 0x000D75FD File Offset: 0x000D57FD
		// (set) Token: 0x06006852 RID: 26706 RVA: 0x000D760A File Offset: 0x000D580A
		public bool interactable
		{
			get
			{
				return this.button.enabled;
			}
			set
			{
				this.button.enabled = value;
			}
		}

		// Token: 0x06006853 RID: 26707 RVA: 0x000D7618 File Offset: 0x000D5818
		private void OnValidate()
		{
			if (this.rectTransform == null)
			{
				this.rectTransform = base.GetComponent<RectTransform>();
			}
			if (this.loadingCircle == null)
			{
				this.loadingCircle = base.GetComponentInChildren<LoadingCircle>();
			}
			if (this.spine == null)
			{
				this.spine = base.GetComponentInChildren<SkeletonGraphic>();
			}
			if (this.button == null)
			{
				this.button = base.GetComponentInChildren<Button>();
			}
			if (this.tooltipSource == null)
			{
				this.tooltipSource = base.GetComponentInChildren<TooltipSource>();
			}
		}

		// Token: 0x06006854 RID: 26708 RVA: 0x000D76A7 File Offset: 0x000D58A7
		public void OnClick()
		{
			UnityAction<DynamicAxieFigure> unityAction = this.onClick;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this);
		}

		// Token: 0x06006855 RID: 26709 RVA: 0x000D76BC File Offset: 0x000D58BC
		public void RenderAxie(string packedId, BigInteger _genes = default(BigInteger), AxieAccessory _accessory = null, Action<DynamicAxieFigure> callback = null, float scale = 2f)
		{
			DynamicAxieFigure.<>c__DisplayClass15_0 CS$<>8__locals1 = new DynamicAxieFigure.<>c__DisplayClass15_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.callback = callback;
			base.gameObject.SafeActive(true);
			this.fighterId = packedId;
			this.accessory = _accessory;
			this.genes = _genes;
			this.loadingCircle.SafeActive(true);
			this.destroyTick = 0;
			this.spine.SafeActive(false);
			float d = Mathf.Abs(scale) * 64f;
			Vector3 localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * d;
			this.spine.transform.localScale = localScale;
			Axie2dSpineGenerator instance = Locator<Axie2dSpineGenerator>.Instance;
			SkeletonGraphic graphic = this.spine;
			AxieAccessory axieAccessory = this.accessory;
			instance.RenderAxieAsync(graphic, packedId, _genes, (axieAccessory != null) ? axieAccessory.Meta : null, new Action<string, Axie2dBuilderResult>(CS$<>8__locals1.<RenderAxie>g__onRendered|0), false, "", false);
		}

		// Token: 0x06006856 RID: 26710 RVA: 0x000D7798 File Offset: 0x000D5998
		public void RenderChimera(string _fighterId, Action<DynamicAxieFigure> callback, float scale = 2f)
		{
			this.fighterId = _fighterId;
			this.loadingCircle.SafeActive(true);
			this.destroyTick = 0;
			this.spine.SafeActive(false);
			float d = Mathf.Abs(scale) * 64f;
			Vector3 localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * d;
			this.spine.transform.localScale = localScale;
			Chimera2dSpineFetcher.RenderAsync(this.spine, _fighterId, delegate(string id, SkeletonAsset asset)
			{
				base.<RenderChimera>g__onRendered|0();
			});
		}

		// Token: 0x06006857 RID: 26711 RVA: 0x000D7838 File Offset: 0x000D5A38
		public void RenderSummon(string _fighterId, string fighterCode, Action<DynamicAxieFigure> callback, float scale = 2f)
		{
			this.fighterId = _fighterId;
			this.loadingCircle.SafeActive(true);
			this.destroyTick = 0;
			this.spine.SafeActive(false);
			float d = Mathf.Abs(scale) * 64f;
			Vector3 localScale = new Vector3((float)((scale > 0f) ? -1 : 1), 1f, 1f) * d;
			this.spine.transform.localScale = localScale;
			Summoner2dFetcher.RenderAsync(this.spine, fighterCode, delegate(string id, SkeletonAsset asset)
			{
				base.<RenderSummon>g__onRendered|0();
			}, false);
		}

		// Token: 0x04002960 RID: 10592
		public RectTransform rectTransform;

		// Token: 0x04002961 RID: 10593
		public LoadingCircle loadingCircle;

		// Token: 0x04002962 RID: 10594
		public SkeletonGraphic spine;

		// Token: 0x04002963 RID: 10595
		public Button button;

		// Token: 0x04002964 RID: 10596
		public TooltipSource tooltipSource;

		// Token: 0x04002965 RID: 10597
		[NonSerialized]
		public BigInteger genes;

		// Token: 0x04002966 RID: 10598
		public AxieAccessory accessory;

		// Token: 0x04002967 RID: 10599
		[HideInInspector]
		public string fighterId;

		// Token: 0x04002968 RID: 10600
		[HideInInspector]
		public int destroyTick;

		// Token: 0x04002969 RID: 10601
		public UnityAction<DynamicAxieFigure> onClick;
	}
}
