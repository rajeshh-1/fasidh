using System;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;

// Token: 0x0200005B RID: 91
public class RoninSpiritView : MonoBehaviour
{
	// Token: 0x060001EF RID: 495 RVA: 0x000082AC File Offset: 0x000064AC
	public void SetData(int roninSprit, bool haveLocked)
	{
		base.gameObject.SafeActive(true);
		this.label.SafeText(roninSprit);
		this.iconLock.SafeActive(haveLocked);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x000082D8 File Offset: 0x000064D8
	public void OnClickRoninSpiritBuff()
	{
		UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Ronin_Spirit", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
	}

	// Token: 0x040000E3 RID: 227
	public TextMeshProUGUI label;

	// Token: 0x040000E4 RID: 228
	public GameObject iconLock;
}
