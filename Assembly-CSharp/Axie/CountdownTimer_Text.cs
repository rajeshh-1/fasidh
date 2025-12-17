using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A78 RID: 2680
	public class CountdownTimer_Text : CountdownTimer
	{
		// Token: 0x0600662B RID: 26155 RVA: 0x000CE965 File Offset: 0x000CCB65
		private void OnValidate()
		{
			if (this._showMode == CountdownTimer_Text.ShowMode.Compact)
			{
				this._txtTime.SafeActive(false);
				this._imgBackground.SafeActive(false);
				return;
			}
			this._txtTime.SafeActive(true);
			this._imgBackground.SafeActive(true);
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x0600662C RID: 26156 RVA: 0x000CE9A1 File Offset: 0x000CCBA1
		// (set) Token: 0x0600662D RID: 26157 RVA: 0x000CE9A9 File Offset: 0x000CCBA9
		public CountdownTimer_Text.ShowMode ContentShowMode
		{
			get
			{
				return this._showMode;
			}
			set
			{
				if (this._showMode != value)
				{
					this._showMode = value;
					base.UpdateUI();
				}
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (set) Token: 0x0600662E RID: 26158 RVA: 0x000CE9C1 File Offset: 0x000CCBC1
		public bool ShowBackground
		{
			set
			{
				this._imgBackground.SafeActive(value);
			}
		}

		// Token: 0x0600662F RID: 26159 RVA: 0x000CE9D0 File Offset: 0x000CCBD0
		protected override void OnValueChanged(TimeSpan timeSpan, string text)
		{
			base.OnValueChanged(timeSpan, text);
			string text2 = ColorUtility.ToHtmlStringRGB(this._highlightColor);
			text = string.Concat(new string[]
			{
				"<color=#",
				text2,
				">",
				text,
				"</color>"
			});
			if (this._showMode == CountdownTimer_Text.ShowMode.Full)
			{
				this._txtTime.SafeActive(true);
				if (this._localizedKey.IsOk())
				{
					string text3 = Locator<L10NSystem>.Instance.GetText(this._localizedKey, LanguageCode.none);
					if (text3.IsOk())
					{
						text = text3.Replace("{time}", text);
					}
				}
			}
			else if (this._showMode == CountdownTimer_Text.ShowMode.Compact)
			{
				this._txtTime.SafeActive(false);
			}
			else
			{
				this._txtTime.SafeActive(true);
			}
			this._timeIcon.SetHour(timeSpan.TotalHours);
			this._txtTime.text = text;
		}

		// Token: 0x04002758 RID: 10072
		[SerializeField]
		private Image _imgBackground;

		// Token: 0x04002759 RID: 10073
		[SerializeField]
		private TextMeshProUGUI _txtTime;

		// Token: 0x0400275A RID: 10074
		[SerializeField]
		private string _localizedKey;

		// Token: 0x0400275B RID: 10075
		[SerializeField]
		private CountdownTimer_Text.ShowMode _showMode;

		// Token: 0x0400275C RID: 10076
		[SerializeField]
		private TimeIcon _timeIcon;

		// Token: 0x0400275D RID: 10077
		[SerializeField]
		private Color _highlightColor = Color.white;

		// Token: 0x02000A79 RID: 2681
		public enum ShowMode
		{
			// Token: 0x0400275F RID: 10079
			Normal,
			// Token: 0x04002760 RID: 10080
			Compact,
			// Token: 0x04002761 RID: 10081
			Full
		}
	}
}
