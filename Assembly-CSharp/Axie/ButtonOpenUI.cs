using System;
using AxieCore.Singleton;
using EasyButtons;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011CC RID: 4556
	public class ButtonOpenUI : MonoBehaviour
	{
		// Token: 0x06008783 RID: 34691 RVA: 0x0013B544 File Offset: 0x00139744
		private void Awake()
		{
			this.OnValidate();
			this.button.onClick.AddListener(new UnityAction(this.Run));
		}

		// Token: 0x06008784 RID: 34692 RVA: 0x0013B568 File Offset: 0x00139768
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
		}

		// Token: 0x06008785 RID: 34693 RVA: 0x0013B584 File Offset: 0x00139784
		[Button]
		private void Run()
		{
			if (this.isPanel)
			{
				UnitySingleton<UIManager>.instance.Show(this.uiName, LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
				return;
			}
			UnitySingleton<UIManager>.instance.Show(this.uiName, LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0400401E RID: 16414
		public string uiName;

		// Token: 0x0400401F RID: 16415
		public Button button;

		// Token: 0x04004020 RID: 16416
		public bool isPanel;
	}
}
