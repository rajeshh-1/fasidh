using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011F9 RID: 4601
	public class RiddlerMessage : MonoBehaviour
	{
		// Token: 0x060088A5 RID: 34981 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x060088A6 RID: 34982 RVA: 0x0013DFF0 File Offset: 0x0013C1F0
		public void SetLock(bool isLocked)
		{
			this._imgLockedIcon.SafeActive(isLocked);
			this._rtLocked.SafeActive(isLocked);
		}

		// Token: 0x060088A7 RID: 34983 RVA: 0x0013E00A File Offset: 0x0013C20A
		public void Set(string title, string message, Sprite icon)
		{
			this._txtTitle.text = title;
			this._txtMessage.text = message;
			this._imgIcon.sprite = icon;
		}

		// Token: 0x040040C1 RID: 16577
		[SerializeField]
		private TMP_Text _txtTitle;

		// Token: 0x040040C2 RID: 16578
		[SerializeField]
		private TMP_Text _txtMessage;

		// Token: 0x040040C3 RID: 16579
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x040040C4 RID: 16580
		[SerializeField]
		private Image _imgLockedIcon;

		// Token: 0x040040C5 RID: 16581
		[SerializeField]
		private RectTransform _rtLocked;
	}
}
