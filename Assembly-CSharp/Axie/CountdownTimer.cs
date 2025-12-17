using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000A77 RID: 2679
	public class CountdownTimer : MonoBehaviour
	{
		// Token: 0x0600661A RID: 26138 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Awake()
		{
		}

		// Token: 0x0600661B RID: 26139 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Start()
		{
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600661C RID: 26140 RVA: 0x000CE732 File Offset: 0x000CC932
		// (set) Token: 0x0600661D RID: 26141 RVA: 0x000CE73A File Offset: 0x000CC93A
		public UnityEvent<TimeSpan, string> ValueChangedEvent { get; private set; } = new UnityEvent<TimeSpan, string>();

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600661E RID: 26142 RVA: 0x000CE743 File Offset: 0x000CC943
		// (set) Token: 0x0600661F RID: 26143 RVA: 0x000CE74B File Offset: 0x000CC94B
		public UnityEvent LengthChangedEvent { get; private set; } = new UnityEvent();

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06006620 RID: 26144 RVA: 0x000CE754 File Offset: 0x000CC954
		// (set) Token: 0x06006621 RID: 26145 RVA: 0x000CE75C File Offset: 0x000CC95C
		public UnityEvent ExpiredEvent { get; private set; } = new UnityEvent();

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06006622 RID: 26146 RVA: 0x000CE765 File Offset: 0x000CC965
		// (set) Token: 0x06006623 RID: 26147 RVA: 0x000CE76D File Offset: 0x000CC96D
		public TimeSpan TimeSpan { get; protected set; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06006624 RID: 26148 RVA: 0x000CE776 File Offset: 0x000CC976
		// (set) Token: 0x06006625 RID: 26149 RVA: 0x000CE780 File Offset: 0x000CC980
		public DateTime DateTime
		{
			get
			{
				return this._dateTime;
			}
			set
			{
				this._dateTime = value;
				this._tick = this._refreshInterval * 2f;
				this.TimeSpan = this._dateTime - DateTime.UtcNow;
				if (this.TimeSpan.TotalSeconds > 0.0)
				{
					this._invokeCallbackCount = 1;
				}
				this.UpdateUI();
			}
		}

		// Token: 0x06006626 RID: 26150 RVA: 0x000CE7E2 File Offset: 0x000CC9E2
		private void Update()
		{
			this._tick += Time.unscaledDeltaTime;
			if (this._tick >= this._refreshInterval)
			{
				this._tick -= this._refreshInterval;
				this.UpdateUI();
			}
		}

		// Token: 0x06006627 RID: 26151 RVA: 0x000CE820 File Offset: 0x000CCA20
		protected void UpdateUI()
		{
			this.TimeSpan = this._dateTime - DateTime.UtcNow;
			string text = Utils.FormatTime(this.TimeSpan, this._numOfPart, false);
			if (this._oldTotalSecond != (int)this.TimeSpan.TotalSeconds)
			{
				this._oldTotalSecond = (int)this.TimeSpan.TotalSeconds;
				this.OnValueChanged(this.TimeSpan, text);
			}
			if (text.Length != this._oldLength)
			{
				this._oldLength = text.Length;
				this.OnLengthChanged();
			}
			if (this.TimeSpan.TotalSeconds < 0.0 && this._invokeCallbackCount > 0)
			{
				this._invokeCallbackCount--;
				this.ExpiredEvent.Invoke();
			}
		}

		// Token: 0x06006628 RID: 26152 RVA: 0x000CE8EA File Offset: 0x000CCAEA
		protected virtual void OnValueChanged(TimeSpan timeSpan, string text)
		{
			this.ValueChangedEvent.Invoke(timeSpan, text);
		}

		// Token: 0x06006629 RID: 26153 RVA: 0x000CE8F9 File Offset: 0x000CCAF9
		protected virtual void OnLengthChanged()
		{
			this.RebuildLayout_ForChildren((RectTransform)base.transform, null);
			this.LengthChangedEvent.Invoke();
		}

		// Token: 0x0400274D RID: 10061
		[Range(0.02f, 1f)]
		[SerializeField]
		private float _refreshInterval = 0.5f;

		// Token: 0x0400274E RID: 10062
		[SerializeField]
		private int _numOfPart = 2;

		// Token: 0x0400274F RID: 10063
		private DateTime _dateTime;

		// Token: 0x04002750 RID: 10064
		private float _tick;

		// Token: 0x04002751 RID: 10065
		private int _invokeCallbackCount = 1;

		// Token: 0x04002752 RID: 10066
		private int _oldLength;

		// Token: 0x04002753 RID: 10067
		private int _oldTotalSecond;
	}
}
