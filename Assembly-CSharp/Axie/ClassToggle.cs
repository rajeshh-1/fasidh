using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C3D RID: 3133
	public class ClassToggle : MonoBehaviour
	{
		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06006F7B RID: 28539 RVA: 0x000F004E File Offset: 0x000EE24E
		public AxieClass axieClass
		{
			get
			{
				return this.classType;
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06006F7C RID: 28540 RVA: 0x000F0056 File Offset: 0x000EE256
		// (set) Token: 0x06006F7D RID: 28541 RVA: 0x000F005E File Offset: 0x000EE25E
		public bool isAllClasses { get; private set; }

		// Token: 0x06006F7E RID: 28542 RVA: 0x000F0068 File Offset: 0x000EE268
		public void Setup(string className, int totalNoti)
		{
			this.className = className;
			this.isAllClasses = (className == "All");
			this.classType = this.GetAxieClass(className);
			this.UpdateNameText();
			this.notiGO.SafeActive(totalNoti > 0);
			this.notiTxt.SafeText(totalNoti.ToString());
			string address = this.isAllClasses ? "class/All.png" : ("class/" + className + ".png");
			this.classImg.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(address));
			this.isAllClasses = this.isAllClasses;
			this.toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChanged));
			this.toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChanged));
		}

		// Token: 0x06006F7F RID: 28543 RVA: 0x000F013B File Offset: 0x000EE33B
		public void SetupNoti(int totalNoti)
		{
			this.notiGO.SafeActive(base.gameObject.activeSelf && totalNoti > 0);
			this.notiTxt.SafeText(totalNoti.ToString());
		}

		// Token: 0x06006F80 RID: 28544 RVA: 0x000F016E File Offset: 0x000EE36E
		private void OnToggleChanged(bool value)
		{
			this.toggle.interactable = !this.toggle.isOn;
		}

		// Token: 0x06006F81 RID: 28545 RVA: 0x000F0189 File Offset: 0x000EE389
		public void UpdateNameText()
		{
			this.classTxt.SafeText(this.GetName());
		}

		// Token: 0x06006F82 RID: 28546 RVA: 0x000F019C File Offset: 0x000EE39C
		private string GetName()
		{
			if (this.className == "All")
			{
				return I2L.all;
			}
			if (this.className == AxieClass.None.ToString())
			{
				return I2L.neutral;
			}
			return I2L.SafeGet("class_" + this.className.ToLower(), null, null);
		}

		// Token: 0x06006F83 RID: 28547 RVA: 0x000F0200 File Offset: 0x000EE400
		private AxieClass GetAxieClass(string className)
		{
			foreach (AxieClass result in GameDefines.AxieClasses)
			{
				if (result.ToString() == className)
				{
					return result;
				}
			}
			return AxieClass.None;
		}

		// Token: 0x04002E13 RID: 11795
		public const string All = "All";

		// Token: 0x04002E14 RID: 11796
		[SerializeField]
		private TextMeshProUGUI classTxt;

		// Token: 0x04002E15 RID: 11797
		[SerializeField]
		private Image classImg;

		// Token: 0x04002E16 RID: 11798
		[SerializeField]
		private TextMeshProUGUI notiTxt;

		// Token: 0x04002E17 RID: 11799
		[SerializeField]
		public Toggle toggle;

		// Token: 0x04002E18 RID: 11800
		[SerializeField]
		public Transform notiGO;

		// Token: 0x04002E19 RID: 11801
		private string className;

		// Token: 0x04002E1A RID: 11802
		private AxieClass classType;
	}
}
