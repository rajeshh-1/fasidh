using System;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D28 RID: 3368
	public class MorphClassView : MonoBehaviour
	{
		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x0600750E RID: 29966 RVA: 0x00103C0A File Offset: 0x00101E0A
		public Image ImgClass
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x0600750F RID: 29967 RVA: 0x00103C18 File Offset: 0x00101E18
		public Image ImgFrameBase
		{
			get
			{
				return this._linker.UnsafeGet<Image>(1);
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06007510 RID: 29968 RVA: 0x00103C26 File Offset: 0x00101E26
		public Image ImgFrameMorph
		{
			get
			{
				return this._linker.UnsafeGet<Image>(2);
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06007511 RID: 29969 RVA: 0x00103C34 File Offset: 0x00101E34
		public Image ImgFrameSelected
		{
			get
			{
				return this._linker.UnsafeGet<Image>(3);
			}
		}

		// Token: 0x06007512 RID: 29970 RVA: 0x00103C42 File Offset: 0x00101E42
		public MorphClassView SetClass(AxieClass @class)
		{
			this.ImgClass.sprite = @class.GetSprite();
			return this;
		}

		// Token: 0x06007513 RID: 29971 RVA: 0x00103C56 File Offset: 0x00101E56
		public MorphClassView ShowFrameBase(bool value)
		{
			this.ImgFrameBase.gameObject.SetActive(value);
			return this;
		}

		// Token: 0x06007514 RID: 29972 RVA: 0x00103C6A File Offset: 0x00101E6A
		public MorphClassView ShowFrameMorph(bool value)
		{
			this.ImgFrameMorph.gameObject.SetActive(value);
			return this;
		}

		// Token: 0x06007515 RID: 29973 RVA: 0x00103C7E File Offset: 0x00101E7E
		public MorphClassView ShowFrameSelected(bool value)
		{
			this.ImgFrameSelected.gameObject.SetActive(value);
			return this;
		}

		// Token: 0x06007516 RID: 29974 RVA: 0x00103C92 File Offset: 0x00101E92
		public MorphClassView HideAllFrames()
		{
			this.ShowFrameBase(false);
			this.ShowFrameMorph(false);
			this.ShowFrameSelected(false);
			return this;
		}

		// Token: 0x04003140 RID: 12608
		[SerializeField]
		private ComponentLinker _linker;
	}
}
