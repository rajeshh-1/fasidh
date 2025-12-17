using System;
using Axie;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x02000180 RID: 384
	public class StatChangeItem : MonoBehaviour
	{
		// Token: 0x06000A10 RID: 2576 RVA: 0x0001C951 File Offset: 0x0001AB51
		public void SetValue(string itemId, int curValue, int newValue)
		{
			this.txtCurStat.SafeText(curValue);
			this.txtNewStat.SafeText(newValue);
			this.SetIcon(itemId);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0001C97C File Offset: 0x0001AB7C
		private void SetIcon(string itemId)
		{
			string path = "item/" + itemId.ToLower() + ".png";
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(path, delegate(string s, Sprite sprite)
			{
				this.imgIcon.SafeSprite(sprite);
				if (sprite == null)
				{
					Debug.LogWarning("Image is not found, path: " + path);
				}
			}, null);
		}

		// Token: 0x04000606 RID: 1542
		[SerializeField]
		private Image imgIcon;

		// Token: 0x04000607 RID: 1543
		[SerializeField]
		private TextMeshProUGUI txtCurStat;

		// Token: 0x04000608 RID: 1544
		[SerializeField]
		private TextMeshProUGUI txtNewStat;
	}
}
