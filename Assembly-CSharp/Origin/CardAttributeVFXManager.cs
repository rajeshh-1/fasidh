using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Origin
{
	// Token: 0x0200020B RID: 523
	public class CardAttributeVFXManager : MonoBehaviour
	{
		// Token: 0x06000D85 RID: 3461 RVA: 0x000253A8 File Offset: 0x000235A8
		private void Awake()
		{
			CardAttributeVFXManager.Instance = this;
			this.isTextureFormatSupported = SystemInfo.IsFormatSupported(this.rtFormat, FormatUsage.Render);
			foreach (CardAttributeVFXSource cardAttributeVFXSource in this.sources)
			{
				cardAttributeVFXSource.GetComponent<RectTransform>();
				this.registers[cardAttributeVFXSource.id] = new CardAttributeVFXManager.VFXRegister
				{
					source = cardAttributeVFXSource
				};
				cardAttributeVFXSource.gameObject.SetActive(false);
				this.camera.gameObject.SetActive(false);
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00025450 File Offset: 0x00023650
		private void OnDestroy()
		{
			CardAttributeVFXManager.Instance = null;
			foreach (KeyValuePair<string, CardAttributeVFXManager.VFXRegister> keyValuePair in this.registers)
			{
				CardAttributeVFXManager.VFXRegister value = keyValuePair.Value;
				if (value.renderTexture != null)
				{
					RenderTexture.ReleaseTemporary(value.renderTexture);
				}
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000254C4 File Offset: 0x000236C4
		public void Register(CardAttributeVFXPresenter presenter, string vfxId)
		{
			if (presenter == null)
			{
				return;
			}
			this.Deregister(presenter);
			CardAttributeVFXManager.VFXRegister vfxregister;
			if (!this.registers.TryGetValue(vfxId, out vfxregister))
			{
				return;
			}
			vfxregister.presenters.Add(presenter);
			presenter.rt.sizeDelta = this.rtSize;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00025518 File Offset: 0x00023718
		public void Deregister(CardAttributeVFXPresenter presenter)
		{
			if (presenter == null)
			{
				return;
			}
			foreach (KeyValuePair<string, CardAttributeVFXManager.VFXRegister> keyValuePair in this.registers)
			{
				if (keyValuePair.Value.presenters.Remove(presenter))
				{
					presenter.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00025590 File Offset: 0x00023790
		private void LateUpdate()
		{
			if (!this.isTextureFormatSupported)
			{
				return;
			}
			foreach (KeyValuePair<string, CardAttributeVFXManager.VFXRegister> keyValuePair in this.registers)
			{
				CardAttributeVFXManager.VFXRegister value = keyValuePair.Value;
				this.SafeHandleRenderTexture(value);
				if (value.HasPresenter)
				{
					foreach (CardAttributeVFXPresenter cardAttributeVFXPresenter in value.presenters)
					{
						cardAttributeVFXPresenter.rawImage.texture = value.renderTexture;
						cardAttributeVFXPresenter.gameObject.SetActive(true);
					}
					this.ClearRT(value.renderTexture);
					value.source.rt.anchoredPosition = value.source.renderPos;
					this.camera.targetTexture = value.renderTexture;
					this.camera.Render();
					this.camera.targetTexture = null;
					value.source.rt.anchoredPosition = Vector2.one * 1000000f;
				}
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x000256CC File Offset: 0x000238CC
		private void SafeHandleRenderTexture(CardAttributeVFXManager.VFXRegister register)
		{
			if (register.HasPresenter && register.renderTexture == null)
			{
				register.renderTexture = RenderTexture.GetTemporary(this.rtSize.x, this.rtSize.y, this.rtDepth, this.rtFormat);
				register.source.gameObject.SetActive(true);
				return;
			}
			if (!register.HasPresenter && register.renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(register.renderTexture);
				register.renderTexture = null;
				register.source.gameObject.SetActive(false);
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00025767 File Offset: 0x00023967
		private void ClearRT(RenderTexture renderTexture)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = renderTexture;
			GL.Clear(true, true, Color.clear);
			RenderTexture.active = active;
		}

		// Token: 0x040007B9 RID: 1977
		public static CardAttributeVFXManager Instance;

		// Token: 0x040007BA RID: 1978
		[SerializeField]
		private Camera camera;

		// Token: 0x040007BB RID: 1979
		[SerializeField]
		private Vector2Int rtSize;

		// Token: 0x040007BC RID: 1980
		[SerializeField]
		private int rtDepth;

		// Token: 0x040007BD RID: 1981
		[SerializeField]
		private GraphicsFormat rtFormat;

		// Token: 0x040007BE RID: 1982
		[SerializeField]
		private List<CardAttributeVFXSource> sources;

		// Token: 0x040007BF RID: 1983
		private Dictionary<string, CardAttributeVFXManager.VFXRegister> registers = new Dictionary<string, CardAttributeVFXManager.VFXRegister>();

		// Token: 0x040007C0 RID: 1984
		private bool isTextureFormatSupported;

		// Token: 0x0200020C RID: 524
		private class VFXRegister
		{
			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x06000D8D RID: 3469 RVA: 0x00025798 File Offset: 0x00023998
			public bool HasPresenter
			{
				get
				{
					return this.presenters.Count > 0;
				}
			}

			// Token: 0x040007C1 RID: 1985
			public CardAttributeVFXSource source;

			// Token: 0x040007C2 RID: 1986
			public HashSet<CardAttributeVFXPresenter> presenters = new HashSet<CardAttributeVFXPresenter>();

			// Token: 0x040007C3 RID: 1987
			public RenderTexture renderTexture;
		}
	}
}
