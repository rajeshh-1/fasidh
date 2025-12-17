using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x02001097 RID: 4247
	public class SpineRenderer : UIBehaviour
	{
		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06008293 RID: 33427 RVA: 0x0012AF8E File Offset: 0x0012918E
		public RectTransform TfRoot
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06008294 RID: 33428 RVA: 0x0012AF9C File Offset: 0x0012919C
		public SkeletonGraphic Spine
		{
			get
			{
				return this._linker.UnsafeGet<SkeletonGraphic>(1);
			}
		}

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x06008295 RID: 33429 RVA: 0x0012AFAA File Offset: 0x001291AA
		public RectTransform TfLoading
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06008296 RID: 33430 RVA: 0x0012AFB8 File Offset: 0x001291B8
		public RectTransform BelowGraphic
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(3);
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06008297 RID: 33431 RVA: 0x0012AFC6 File Offset: 0x001291C6
		public RectTransform AboveGraphic
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(4);
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06008298 RID: 33432 RVA: 0x0012AFD4 File Offset: 0x001291D4
		public object Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06008299 RID: 33433 RVA: 0x0012AFDC File Offset: 0x001291DC
		public Dictionary<string, object> Extras
		{
			get
			{
				return this._extras;
			}
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x0600829A RID: 33434 RVA: 0x0012AFE4 File Offset: 0x001291E4
		// (set) Token: 0x0600829B RID: 33435 RVA: 0x0012AFEC File Offset: 0x001291EC
		public bool FaceRight
		{
			get
			{
				return this._flipX;
			}
			set
			{
				this._flipX = value;
				this.UpdateScale();
			}
		}

		// Token: 0x0600829C RID: 33436 RVA: 0x0012AFFC File Offset: 0x001291FC
		public void RenderAsync(object data)
		{
			SpineRenderer.<RenderAsync>d__22 <RenderAsync>d__;
			<RenderAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RenderAsync>d__.<>4__this = this;
			<RenderAsync>d__.data = data;
			<RenderAsync>d__.<>1__state = -1;
			<RenderAsync>d__.<>t__builder.Start<SpineRenderer.<RenderAsync>d__22>(ref <RenderAsync>d__);
		}

		// Token: 0x0600829D RID: 33437 RVA: 0x0012B03B File Offset: 0x0012923B
		protected override void OnDestroy()
		{
			base.OnDestroy();
			Locator<SpineRenderSystem>.Instance.Cleanup(this);
		}

		// Token: 0x0600829E RID: 33438 RVA: 0x0012B050 File Offset: 0x00129250
		private void Update()
		{
			if (!this.TfLoading.gameObject.activeSelf)
			{
				return;
			}
			Vector3 eulerAngles = this.TfLoading.eulerAngles;
			eulerAngles.z += -180f * Time.deltaTime;
			this.TfLoading.eulerAngles = eulerAngles;
		}

		// Token: 0x0600829F RID: 33439 RVA: 0x0012B09E File Offset: 0x0012929E
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			this.UpdateScale();
		}

		// Token: 0x060082A0 RID: 33440 RVA: 0x0012B0AC File Offset: 0x001292AC
		private void UpdateScale()
		{
			SpineRendererConfig spineRenderer = HttpConstants.Current.spineRenderer;
			RectTransform rectTransform = (RectTransform)base.transform;
			Vector2 vector = Vector2.one;
			AxieData axieData = this._data as AxieData;
			if (axieData != null)
			{
				if (axieData.axieType.IsStarter())
				{
					vector = rectTransform.rect.size / spineRenderer.baseStarterAxieSize;
				}
				else
				{
					vector = rectTransform.rect.size / spineRenderer.baseRoninAxieSize;
				}
			}
			else if (this._data is ChimeraInfo)
			{
				vector = rectTransform.rect.size / spineRenderer.baseChimeraSize;
			}
			float d = Mathf.Max(vector.x, vector.y);
			this.Spine.transform.localScale = (this._flipX ? new Vector2(-1f, 1f) : new Vector2(1f, 1f));
			this.TfRoot.localScale = Vector3.one * d;
		}

		// Token: 0x060082A1 RID: 33441 RVA: 0x0012B1BC File Offset: 0x001293BC
		public T GetExtra<T>(string key) where T : class
		{
			object obj;
			this._extras.TryGetValue(key, out obj);
			return obj as T;
		}

		// Token: 0x04003BF3 RID: 15347
		private const float kLoadingRotateSpeed = -180f;

		// Token: 0x04003BF4 RID: 15348
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003BF5 RID: 15349
		[SerializeField]
		private bool _flipX;

		// Token: 0x04003BF6 RID: 15350
		private object _data;

		// Token: 0x04003BF7 RID: 15351
		private Dictionary<string, object> _extras = new Dictionary<string, object>();
	}
}
