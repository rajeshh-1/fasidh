using System;
using TMPro;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class ShowHidePassword : MonoBehaviour
{
	// Token: 0x060001F2 RID: 498 RVA: 0x00008305 File Offset: 0x00006505
	public void OnToggleChanged(bool isShow)
	{
		this.inputPassword.inputType = (isShow ? TMP_InputField.InputType.Standard : TMP_InputField.InputType.Password);
		this.inputPassword.ForceLabelUpdate();
	}

	// Token: 0x040000E5 RID: 229
	public TMP_InputField inputPassword;
}
