using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011F2 RID: 4594
	public class RiddleIntro : BaseUIView
	{
		// Token: 0x0600887B RID: 34939 RVA: 0x0013D851 File Offset: 0x0013BA51
		private void Awake()
		{
			this._btnInfo.SetClickListener(new UnityAction(this.OnClick_Info));
			this._btnContinue.SetClickListener(new UnityAction(this.OnClick_Continue));
		}

		// Token: 0x0600887C RID: 34940 RVA: 0x0013D884 File Offset: 0x0013BA84
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Battle/RiddleIntro", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x0600887D RID: 34941 RVA: 0x0013D8B1 File Offset: 0x0013BAB1
		public UserFeatureMarkerData MarkerData
		{
			get
			{
				return Locators.DataSystem.Get<UserFeatureMarkerData>(null);
			}
		}

		// Token: 0x0600887E RID: 34942 RVA: 0x0013D8BE File Offset: 0x0013BABE
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			this.MarkerData.skipRiddleIntro = this._tglDontShow.isOn;
			this.MarkerData.MarkDirty();
		}

		// Token: 0x0600887F RID: 34943 RVA: 0x0013D8E7 File Offset: 0x0013BAE7
		private void OnClick_Info()
		{
			RiddleInfo.ShowPopup();
		}

		// Token: 0x06008880 RID: 34944 RVA: 0x000107B1 File Offset: 0x0000E9B1
		private void OnClick_Continue()
		{
			this.Hide();
		}

		// Token: 0x040040A8 RID: 16552
		[SerializeField]
		private Button _btnInfo;

		// Token: 0x040040A9 RID: 16553
		[SerializeField]
		private Toggle _tglDontShow;

		// Token: 0x040040AA RID: 16554
		[SerializeField]
		private Button _btnContinue;
	}
}
