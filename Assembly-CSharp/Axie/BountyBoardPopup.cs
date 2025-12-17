using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A5C RID: 2652
	public class BountyBoardPopup : BaseUIView
	{
		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x0600658A RID: 25994 RVA: 0x000CCB72 File Offset: 0x000CAD72
		public Button btnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x0600658B RID: 25995 RVA: 0x000CCB80 File Offset: 0x000CAD80
		public TextMeshProUGUI txtResetIn
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x0600658C RID: 25996 RVA: 0x000CCB8E File Offset: 0x000CAD8E
		public Button btnGoTo
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600658D RID: 25997 RVA: 0x000CCB9C File Offset: 0x000CAD9C
		public ComponentLinker prefabContent
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600658E RID: 25998 RVA: 0x000CCBAA File Offset: 0x000CADAA
		public RectTransform prefabArrow
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(4);
			}
		}

		// Token: 0x0600658F RID: 25999 RVA: 0x000CCBB8 File Offset: 0x000CADB8
		private void Awake()
		{
			BountyBoard bountyBoard = HttpConstants.Current.bountyBoard;
			this.btnClose.onClick.AddListener(new UnityAction(base.HideAndDestroy));
			this.btnGoTo.onClick.AddListener(new UnityAction(this.OnGoToClicked));
			this.prefabContent.gameObject.SetActive(false);
			this.prefabArrow.gameObject.SetActive(false);
			for (int i = 0; i < bountyBoard.contents.Count; i++)
			{
				ComponentLinker componentLinker = UnityEngine.Object.Instantiate<ComponentLinker>(this.prefabContent, this.prefabContent.transform.parent);
				componentLinker.gameObject.SetActive(true);
				this.InitContentUI(componentLinker, bountyBoard.contents[i]);
				if (i != bountyBoard.contents.Count - 1)
				{
					UnityEngine.Object.Instantiate<RectTransform>(this.prefabArrow, this.prefabArrow.transform.parent).gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x06006590 RID: 26000 RVA: 0x000CCCB4 File Offset: 0x000CAEB4
		private void InitContentUI(ComponentLinker linker, BountyBoard.Content data)
		{
			BountyBoardPopup.<InitContentUI>d__12 <InitContentUI>d__;
			<InitContentUI>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<InitContentUI>d__.linker = linker;
			<InitContentUI>d__.data = data;
			<InitContentUI>d__.<>1__state = -1;
			<InitContentUI>d__.<>t__builder.Start<BountyBoardPopup.<InitContentUI>d__12>(ref <InitContentUI>d__);
		}

		// Token: 0x06006591 RID: 26001 RVA: 0x000CCCF3 File Offset: 0x000CAEF3
		private void OnEnable()
		{
			base.StartCoroutine(this.UpdateTime());
		}

		// Token: 0x06006592 RID: 26002 RVA: 0x000CCD02 File Offset: 0x000CAF02
		private void OnGoToClicked()
		{
			Application.OpenURL(HttpConstants.Current.bountyBoard.url);
		}

		// Token: 0x06006593 RID: 26003 RVA: 0x000CCD18 File Offset: 0x000CAF18
		private IEnumerator UpdateTime()
		{
			BountyBoard bountyBoard = HttpConstants.Current.bountyBoard;
			DateTime resetTime = bountyBoard.baseTime;
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow > resetTime)
			{
				double totalSeconds = (utcNow - resetTime).TotalSeconds;
				resetTime = resetTime.AddSeconds((double)(Mathf.Ceil((float)totalSeconds / (float)bountyBoard.repeatTime) * (float)bountyBoard.repeatTime));
			}
			WaitForSeconds waitTime = new WaitForSeconds(1f);
			string textReset = I2L.SafeGet("Shop/mini_shop_package_info_resets_in", null, null);
			for (;;)
			{
				long num = (long)(resetTime - DateTime.UtcNow).TotalSeconds;
				this.txtResetIn.text = textReset.Replace("{time}", num.GetDayHourFormat(false));
				if (num <= 0L)
				{
					break;
				}
				yield return waitTime;
			}
			yield break;
		}

		// Token: 0x040026DF RID: 9951
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x02000A5D RID: 2653
		private class ContentUI
		{
			// Token: 0x06006595 RID: 26005 RVA: 0x000CCD27 File Offset: 0x000CAF27
			public ContentUI(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700118C RID: 4492
			// (get) Token: 0x06006596 RID: 26006 RVA: 0x000CCD36 File Offset: 0x000CAF36
			public Image img
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x1700118D RID: 4493
			// (get) Token: 0x06006597 RID: 26007 RVA: 0x000CCD44 File Offset: 0x000CAF44
			public TextMeshProUGUI text
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x040026E0 RID: 9952
			private ComponentLinker _linker;
		}
	}
}
