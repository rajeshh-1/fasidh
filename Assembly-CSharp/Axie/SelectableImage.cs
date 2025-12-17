using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A38 RID: 2616
	public class SelectableImage : MonoBehaviour
	{
		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x060064A8 RID: 25768 RVA: 0x000CA8E2 File Offset: 0x000C8AE2
		// (set) Token: 0x060064A9 RID: 25769 RVA: 0x000CA8EA File Offset: 0x000C8AEA
		public Sprite sprite { get; set; }

		// Token: 0x060064AA RID: 25770 RVA: 0x000CA8F4 File Offset: 0x000C8AF4
		public void Setup(string address)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string s, Sprite sprite1)
			{
				this.sprite = sprite1;
				this.image.SafeSprite(sprite1);
			}, null);
			this.selectedGOs.ForEach(delegate(GameObject go)
			{
				go.SafeActive(false);
			});
		}

		// Token: 0x060064AB RID: 25771 RVA: 0x000CA943 File Offset: 0x000C8B43
		public void OnClick()
		{
			Action<SelectableImage> action = this.onSelect;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x060064AC RID: 25772 RVA: 0x000CA958 File Offset: 0x000C8B58
		public void SetSelected(bool isOn)
		{
			this.selectedGOs.ForEach(delegate(GameObject go)
			{
				go.SafeActive(isOn);
			});
		}

		// Token: 0x04002677 RID: 9847
		public Image image;

		// Token: 0x04002678 RID: 9848
		public List<GameObject> selectedGOs;

		// Token: 0x0400267A RID: 9850
		public object data;

		// Token: 0x0400267B RID: 9851
		public Action<SelectableImage> onSelect;
	}
}
