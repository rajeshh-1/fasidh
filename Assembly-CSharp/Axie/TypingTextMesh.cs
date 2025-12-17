using System;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001208 RID: 4616
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TypingTextMesh : MonoBehaviour
	{
		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600893E RID: 35134 RVA: 0x00140673 File Offset: 0x0013E873
		public bool isTyping
		{
			get
			{
				return this.currentLenght < this.fullLenght;
			}
		}

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x0600893F RID: 35135 RVA: 0x00140683 File Offset: 0x0013E883
		// (set) Token: 0x06008940 RID: 35136 RVA: 0x0014068B File Offset: 0x0013E88B
		public string text
		{
			get
			{
				return this.fullText;
			}
			set
			{
				this.SetText(value);
			}
		}

		// Token: 0x06008941 RID: 35137 RVA: 0x00140694 File Offset: 0x0013E894
		private void Awake()
		{
			if (this.tmp == null)
			{
				this.tmp = base.GetComponent<TextMeshProUGUI>();
			}
		}

		// Token: 0x06008942 RID: 35138 RVA: 0x001406B0 File Offset: 0x0013E8B0
		private void Update()
		{
			if (this.currentLenght >= this.fullLenght)
			{
				return;
			}
			if (Time.realtimeSinceStartup - this.localTime > this.interval)
			{
				this.localTime = Time.realtimeSinceStartup;
				this.NextChar();
			}
		}

		// Token: 0x06008943 RID: 35139 RVA: 0x00140694 File Offset: 0x0013E894
		private void OnValidate()
		{
			if (this.tmp == null)
			{
				this.tmp = base.GetComponent<TextMeshProUGUI>();
			}
		}

		// Token: 0x06008944 RID: 35140 RVA: 0x001406E6 File Offset: 0x0013E8E6
		[Button]
		public void CompleteText()
		{
			this.tmp.text = this.fullText;
			this.currentLenght = this.fullLenght;
		}

		// Token: 0x06008945 RID: 35141 RVA: 0x00140708 File Offset: 0x0013E908
		[Button]
		public void SetText(string t)
		{
			if (string.IsNullOrEmpty(t))
			{
				this.fullText = "";
				this.CompleteText();
				return;
			}
			this.fullText = t;
			this.fullLenght = this.fullText.Length;
			this.currentLenght = 0;
			this.NextChar();
			if (this.completeAtStart)
			{
				this.CompleteText();
			}
		}

		// Token: 0x06008946 RID: 35142 RVA: 0x00140762 File Offset: 0x0013E962
		private void NextChar()
		{
			if (this.currentLenght >= this.fullLenght)
			{
				return;
			}
			this.currentLenght++;
			this.tmp.text = this.fullText.Substring(0, this.currentLenght);
		}

		// Token: 0x04004115 RID: 16661
		public float interval = 0.02f;

		// Token: 0x04004116 RID: 16662
		public TextMeshProUGUI tmp;

		// Token: 0x04004117 RID: 16663
		public bool completeAtStart;

		// Token: 0x04004118 RID: 16664
		private int currentLenght;

		// Token: 0x04004119 RID: 16665
		private int fullLenght;

		// Token: 0x0400411A RID: 16666
		private string fullText;

		// Token: 0x0400411B RID: 16667
		private float localTime;
	}
}
