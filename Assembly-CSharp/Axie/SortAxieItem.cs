using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B29 RID: 2857
	public class SortAxieItem : MonoBehaviour
	{
		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x060069FC RID: 27132 RVA: 0x000DC8A5 File Offset: 0x000DAAA5
		// (set) Token: 0x060069FD RID: 27133 RVA: 0x000DC8C6 File Offset: 0x000DAAC6
		public AxieSortMode sortMode
		{
			get
			{
				return (AxieSortMode)Enum.Parse(typeof(AxieSortMode), this.text.text);
			}
			set
			{
				this.text.text = (value.ToString() ?? "");
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x060069FE RID: 27134 RVA: 0x000DC8E9 File Offset: 0x000DAAE9
		// (set) Token: 0x060069FF RID: 27135 RVA: 0x000DC902 File Offset: 0x000DAB02
		public bool sortDown
		{
			get
			{
				return this.arrowDown.localScale.x > 0f;
			}
			set
			{
				this.arrowDown.localScale = new Vector3((float)(value ? 1 : -1), 1f, 1f);
			}
		}

		// Token: 0x06006A00 RID: 27136 RVA: 0x000DC926 File Offset: 0x000DAB26
		private void OnValidate()
		{
			this.button = base.GetComponent<Button>();
		}

		// Token: 0x06006A01 RID: 27137 RVA: 0x000DC934 File Offset: 0x000DAB34
		public void Setup(AxieSortMode mode, bool down, Sprite bgSprite)
		{
			this.sortMode = mode;
			this.sortDown = down;
			this.imgBackground.SafeSprite(bgSprite);
		}

		// Token: 0x04002A38 RID: 10808
		public Button button;

		// Token: 0x04002A39 RID: 10809
		public TextMeshProUGUI text;

		// Token: 0x04002A3A RID: 10810
		public Transform arrowDown;

		// Token: 0x04002A3B RID: 10811
		[SerializeField]
		private Image imgBackground;
	}
}
