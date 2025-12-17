using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C41 RID: 3137
	public class ClassToggleControl
	{
		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06006F91 RID: 28561 RVA: 0x000F044A File Offset: 0x000EE64A
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06006F92 RID: 28562 RVA: 0x000F044A File Offset: 0x000EE64A
		public AxieClass Class
		{
			get
			{
				return (AxieClass)this._id;
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06006F93 RID: 28563 RVA: 0x000F0452 File Offset: 0x000EE652
		public Transform TfRoot
		{
			get
			{
				return this._linker.transform;
			}
		}

		// Token: 0x06006F94 RID: 28564 RVA: 0x000F0460 File Offset: 0x000EE660
		public ClassToggleControl(ComponentLinker linker, int id, Action<ClassToggleControl> onChange)
		{
			ClassToggleControl <>4__this = this;
			this._linker = linker;
			this._id = id;
			this.UpdateIcon();
			this.UpdateName();
			this.SetNotiCount(0);
			this.Toggle.onValueChanged.RemoveAllListeners();
			this.Toggle.onValueChanged.AddListener(delegate(bool _)
			{
				onChange(<>4__this);
			});
		}

		// Token: 0x06006F95 RID: 28565 RVA: 0x000F04D4 File Offset: 0x000EE6D4
		private void UpdateIcon()
		{
			string address = (this._id == -1) ? "class/All" : string.Format("class/{0}", this.Class);
			this.ImgIcon.sprite = Locators.AssetDB.Get<Sprite>(address);
		}

		// Token: 0x06006F96 RID: 28566 RVA: 0x000F0520 File Offset: 0x000EE720
		private void UpdateName()
		{
			if (this._id == -1)
			{
				this.TxtName.SetKey("all");
				return;
			}
			if (this._id == 9)
			{
				this.TxtName.SetKey("neutral");
				return;
			}
			this.TxtName.SetKey("class_" + this.Class.ToString().ToLower());
		}

		// Token: 0x06006F97 RID: 28567 RVA: 0x000F0590 File Offset: 0x000EE790
		public void SetNotiCount(int count)
		{
			this.TfNoti.gameObject.SetActive(count > 0);
			this.TxtNoti.text = count.ToString();
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06006F98 RID: 28568 RVA: 0x000F05B8 File Offset: 0x000EE7B8
		public Image ImgIcon
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06006F99 RID: 28569 RVA: 0x000F05C6 File Offset: 0x000EE7C6
		public TMP_Localized TxtName
		{
			get
			{
				return this._linker.UnsafeGet<TMP_Localized>(1);
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x06006F9A RID: 28570 RVA: 0x000F05D4 File Offset: 0x000EE7D4
		public RectTransform TfNoti
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06006F9B RID: 28571 RVA: 0x000F05E2 File Offset: 0x000EE7E2
		public TextMeshProUGUI TxtNoti
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06006F9C RID: 28572 RVA: 0x000F05F0 File Offset: 0x000EE7F0
		public Toggle Toggle
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(4);
			}
		}

		// Token: 0x04002E22 RID: 11810
		public const int kAllId = -1;

		// Token: 0x04002E23 RID: 11811
		private ComponentLinker _linker;

		// Token: 0x04002E24 RID: 11812
		private int _id;
	}
}
