using System;
using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001184 RID: 4484
	public class MorphAuraDrawerRT : MonoBehaviour
	{
		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06008658 RID: 34392 RVA: 0x001374BE File Offset: 0x001356BE
		public RectTransform TfRoot
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(0);
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06008659 RID: 34393 RVA: 0x001374CC File Offset: 0x001356CC
		public Camera CameraAura
		{
			get
			{
				return this._linker.UnsafeGet<Camera>(1);
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x0600865A RID: 34394 RVA: 0x001374DA File Offset: 0x001356DA
		public Camera CameraStar
		{
			get
			{
				return this._linker.UnsafeGet<Camera>(2);
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x0600865B RID: 34395 RVA: 0x001374E8 File Offset: 0x001356E8
		public RectTransform TfMorphAura
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(3);
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x0600865C RID: 34396 RVA: 0x001374F6 File Offset: 0x001356F6
		public RectTransform TfMorphStar
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(4);
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x0600865D RID: 34397 RVA: 0x00137504 File Offset: 0x00135704
		public RawImage PrefabRawAura
		{
			get
			{
				return this._linker.UnsafeGet<RawImage>(5);
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x0600865E RID: 34398 RVA: 0x00137512 File Offset: 0x00135712
		public RawImage PrefabRawStar
		{
			get
			{
				return this._linker.UnsafeGet<RawImage>(6);
			}
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x0600865F RID: 34399 RVA: 0x00137520 File Offset: 0x00135720
		// (set) Token: 0x06008660 RID: 34400 RVA: 0x00137528 File Offset: 0x00135728
		public bool IsSupported { get; private set; }

		// Token: 0x06008661 RID: 34401 RVA: 0x00137531 File Offset: 0x00135731
		public void Setup()
		{
			this._linker = base.GetComponent<ComponentLinker>();
			this.IsSupported = SystemInfo.IsFormatSupported(this.CameraAura.targetTexture.graphicsFormat, FormatUsage.Render);
			this.SetEffectEnable(false);
		}

		// Token: 0x06008662 RID: 34402 RVA: 0x00137564 File Offset: 0x00135764
		public void Register(MorphAuraPresenter presenter)
		{
			this._presenters.Add(presenter);
			presenter.ImgStar.texture = this.CameraStar.targetTexture;
			presenter.ImgAura.texture = this.CameraAura.targetTexture;
			presenter.Show(this.IsSupported);
			this.SetEffectEnable(this._presenters.Count > 0);
		}

		// Token: 0x06008663 RID: 34403 RVA: 0x001375CC File Offset: 0x001357CC
		public void Deregister(MorphAuraPresenter presenter)
		{
			this._presenters.Remove(presenter);
			presenter.ImgStar.texture = null;
			presenter.ImgAura.texture = null;
			presenter.Show(false);
			this.SetEffectEnable(this._presenters.Count > 0);
		}

		// Token: 0x06008664 RID: 34404 RVA: 0x00137619 File Offset: 0x00135819
		private void LateUpdate()
		{
			if (!this.IsSupported || this._presenters.Count <= 0)
			{
				return;
			}
			this.CameraAura.Render();
			this.CameraStar.Render();
		}

		// Token: 0x06008665 RID: 34405 RVA: 0x00137650 File Offset: 0x00135850
		private void SetEffectEnable(bool value)
		{
			value &= this.IsSupported;
			if (this.TfMorphAura != null)
			{
				this.TfMorphAura.gameObject.SetActive(value);
			}
			if (this.TfMorphStar != null)
			{
				this.TfMorphStar.gameObject.SetActive(value);
			}
		}

		// Token: 0x04003F42 RID: 16194
		private ComponentLinker _linker;

		// Token: 0x04003F43 RID: 16195
		private HashSet<MorphAuraPresenter> _presenters = new HashSet<MorphAuraPresenter>();
	}
}
