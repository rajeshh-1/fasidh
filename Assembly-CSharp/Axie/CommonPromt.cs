using System;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008BA RID: 2234
	public class CommonPromt : BaseUIView
	{
		// Token: 0x06005FAB RID: 24491 RVA: 0x000B8330 File Offset: 0x000B6530
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as CommonPromt.ViewData);
			if (this.viewData == null)
			{
				this.OnCancel();
				return;
			}
			this.tmpTitle.SafeText(this.viewData.title);
			this.inputField.text = this.viewData.defaultValue;
			this.inputField.characterLimit = this.viewData.maxLength.GetValueOrDefault();
			TextMeshProUGUI component = this.inputField.placeholder.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.SafeText(this.viewData.placeHolder);
			}
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x000B83CC File Offset: 0x000B65CC
		protected override void OnShown()
		{
			Selectable component = this.inputField.GetComponent<Selectable>();
			if (component != null)
			{
				component.OnSelect(new PointerEventData(EventSystem.current));
			}
			EventSystem.current.SetSelectedGameObject(this.inputField.gameObject, new BaseEventData(EventSystem.current));
		}

		// Token: 0x06005FAD RID: 24493 RVA: 0x000B8420 File Offset: 0x000B6620
		public void OnOK()
		{
			if (!this.IsInputOk())
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_input, true, null, true);
				return;
			}
			Action<string> onOk = this.viewData.onOk;
			if (onOk != null)
			{
				onOk(this.inputField.text);
			}
			this.Hide();
		}

		// Token: 0x06005FAE RID: 24494 RVA: 0x000B8478 File Offset: 0x000B6678
		private bool IsInputOk()
		{
			int length = this.inputField.text.Trim().Length;
			if (this.viewData.minLength != null)
			{
				int num = length;
				int? num2 = this.viewData.minLength;
				if (num < num2.GetValueOrDefault() & num2 != null)
				{
					return false;
				}
			}
			if (this.viewData.maxLength != null)
			{
				int num3 = length;
				int? num2 = this.viewData.maxLength;
				if (num3 > num2.GetValueOrDefault() & num2 != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005FAF RID: 24495 RVA: 0x000B8504 File Offset: 0x000B6704
		public void OnCancel()
		{
			Action onCancel = this.viewData.onCancel;
			if (onCancel != null)
			{
				onCancel();
			}
			this.Hide();
		}

		// Token: 0x040020A7 RID: 8359
		public TextMeshProUGUI tmpTitle;

		// Token: 0x040020A8 RID: 8360
		public TMP_InputField inputField;

		// Token: 0x040020A9 RID: 8361
		private CommonPromt.ViewData viewData;

		// Token: 0x020008BB RID: 2235
		public class ViewData
		{
			// Token: 0x040020AA RID: 8362
			public string defaultValue = string.Empty;

			// Token: 0x040020AB RID: 8363
			public Action onCancel;

			// Token: 0x040020AC RID: 8364
			public Action<string> onOk;

			// Token: 0x040020AD RID: 8365
			public string placeHolder = "";

			// Token: 0x040020AE RID: 8366
			public string title;

			// Token: 0x040020AF RID: 8367
			public int? minLength;

			// Token: 0x040020B0 RID: 8368
			public int? maxLength;
		}
	}
}
