using System;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011C8 RID: 4552
	public class AddressableImage : Image
	{
		// Token: 0x06008773 RID: 34675 RVA: 0x0013B2D2 File Offset: 0x001394D2
		protected override void Awake()
		{
			base.Awake();
			if (this._loadOnAwake)
			{
				this.LoadSprite();
			}
		}

		// Token: 0x06008774 RID: 34676 RVA: 0x0013B2E8 File Offset: 0x001394E8
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this._loadOnEnable)
			{
				this.LoadSprite();
			}
		}

		// Token: 0x06008775 RID: 34677 RVA: 0x0013B300 File Offset: 0x00139500
		private void LoadSprite()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._address))
			{
				base.enabled = false;
				return;
			}
			AssetDB assetDB = Locators.AssetDB;
			if (assetDB == null)
			{
				return;
			}
			Sprite sprite = assetDB.Get<Sprite>(this._address);
			base.sprite = sprite;
			base.enabled = (base.sprite != null);
		}

		// Token: 0x04004017 RID: 16407
		[SerializeField]
		private string _address;

		// Token: 0x04004018 RID: 16408
		[SerializeField]
		private bool _loadOnAwake = true;

		// Token: 0x04004019 RID: 16409
		[SerializeField]
		private bool _loadOnEnable;
	}
}
