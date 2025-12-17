using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008D3 RID: 2259
	public class ResourceWarningPopup : BaseUIView
	{
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x0600602E RID: 24622 RVA: 0x000B9FC3 File Offset: 0x000B81C3
		private UnityEvent HidedEvent { get; } = new UnityEvent();

		// Token: 0x0600602F RID: 24623 RVA: 0x000B9FCB File Offset: 0x000B81CB
		private void Awake()
		{
			this._btnAction.SafeActive(false);
			this._btnConfirm.SafeActive(false);
			this._lineText.SafeActive(false);
			this._itemViews.SafeActive(false);
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06006031 RID: 24625 RVA: 0x000B9FFD File Offset: 0x000B81FD
		// (set) Token: 0x06006032 RID: 24626 RVA: 0x000BA005 File Offset: 0x000B8205
		public string ReturnCode { get; protected set; } = "";

		// Token: 0x06006033 RID: 24627 RVA: 0x000BA00E File Offset: 0x000B820E
		protected override void OnHided()
		{
			base.OnHided();
			this.HidedEvent.Invoke();
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x000BA021 File Offset: 0x000B8221
		public static ResourceWarningPopup.Builder CreateBuilder()
		{
			return new ResourceWarningPopup.Builder();
		}

		// Token: 0x04002119 RID: 8473
		[SerializeField]
		private Image _imgTitleBG;

		// Token: 0x0400211A RID: 8474
		[SerializeField]
		private TMP_Text _txtTitle;

		// Token: 0x0400211B RID: 8475
		[SerializeField]
		private ButtonText _btnAction;

		// Token: 0x0400211C RID: 8476
		[SerializeField]
		private ButtonText _btnConfirm;

		// Token: 0x0400211D RID: 8477
		[SerializeField]
		private ButtonText _btnClose;

		// Token: 0x0400211E RID: 8478
		[SerializeField]
		private TMP_Text _lineText;

		// Token: 0x0400211F RID: 8479
		[SerializeField]
		private StockItemViews _itemViews;

		// Token: 0x04002120 RID: 8480
		[SerializeField]
		private Sprite _sprTitleError;

		// Token: 0x04002121 RID: 8481
		[SerializeField]
		private Sprite _sprTitleWarning;

		// Token: 0x04002122 RID: 8482
		[SerializeField]
		private Sprite _sprTitleInfo;

		// Token: 0x04002123 RID: 8483
		private List<ButtonText> _listButtons = new List<ButtonText>();

		// Token: 0x04002124 RID: 8484
		private List<StockItemViews> _listItemViews = new List<StockItemViews>();

		// Token: 0x04002125 RID: 8485
		private List<TMP_Text> _listTexts = new List<TMP_Text>();

		// Token: 0x020008D4 RID: 2260
		public class Builder
		{
			// Token: 0x170010FB RID: 4347
			// (get) Token: 0x06006036 RID: 24630 RVA: 0x000BA067 File Offset: 0x000B8267
			// (set) Token: 0x06006037 RID: 24631 RVA: 0x000BA06F File Offset: 0x000B826F
			public int TitleBG { get; protected set; }

			// Token: 0x170010FC RID: 4348
			// (get) Token: 0x06006038 RID: 24632 RVA: 0x000BA078 File Offset: 0x000B8278
			// (set) Token: 0x06006039 RID: 24633 RVA: 0x000BA080 File Offset: 0x000B8280
			public string Title { get; protected set; }

			// Token: 0x170010FD RID: 4349
			// (get) Token: 0x0600603A RID: 24634 RVA: 0x000BA089 File Offset: 0x000B8289
			[TupleElementNames(new string[]
			{
				"Type",
				"Data"
			})]
			public List<ValueTuple<int, object>> Lines { [return: TupleElementNames(new string[]
			{
				"Type",
				"Data"
			})] get; } = new List<ValueTuple<int, object>>();

			// Token: 0x170010FE RID: 4350
			// (get) Token: 0x0600603B RID: 24635 RVA: 0x000BA091 File Offset: 0x000B8291
			[TupleElementNames(new string[]
			{
				"Type",
				"Text",
				"Code",
				"Callback",
				"AutoHide"
			})]
			public List<ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool>> Buttons { [return: TupleElementNames(new string[]
			{
				"Type",
				"Text",
				"Code",
				"Callback",
				"AutoHide"
			})] get; } = new List<ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool>>();

			// Token: 0x170010FF RID: 4351
			// (get) Token: 0x0600603C RID: 24636 RVA: 0x000BA099 File Offset: 0x000B8299
			// (set) Token: 0x0600603D RID: 24637 RVA: 0x000BA0A1 File Offset: 0x000B82A1
			public UnityAction<ResourceWarningPopup> CloseCallback { get; protected set; }

			// Token: 0x17001100 RID: 4352
			// (get) Token: 0x0600603E RID: 24638 RVA: 0x000BA0AA File Offset: 0x000B82AA
			// (set) Token: 0x0600603F RID: 24639 RVA: 0x000BA0B2 File Offset: 0x000B82B2
			protected bool VisibleClose { get; set; } = true;

			// Token: 0x06006040 RID: 24640 RVA: 0x000BA0BB File Offset: 0x000B82BB
			public ResourceWarningPopup.Builder SetTitleBackground(int titleBG)
			{
				this.TitleBG = titleBG;
				return this;
			}

			// Token: 0x06006041 RID: 24641 RVA: 0x000BA0C5 File Offset: 0x000B82C5
			public ResourceWarningPopup.Builder SetTitle(string title)
			{
				this.Title = title;
				return this;
			}

			// Token: 0x06006042 RID: 24642 RVA: 0x000BA0CF File Offset: 0x000B82CF
			public ResourceWarningPopup.Builder AddContent(string text)
			{
				this.Lines.Add(new ValueTuple<int, object>(this.CONTENT_TYPE_TEXT, text));
				return this;
			}

			// Token: 0x06006043 RID: 24643 RVA: 0x000BA0E9 File Offset: 0x000B82E9
			public ResourceWarningPopup.Builder AddContent(List<StockItem> items)
			{
				this.Lines.Add(new ValueTuple<int, object>(this.CONTENT_TYPE_ITEMS, items));
				return this;
			}

			// Token: 0x06006044 RID: 24644 RVA: 0x000BA103 File Offset: 0x000B8303
			public ResourceWarningPopup.Builder AddButtonAction(string buttonText, string returnCode = "", UnityAction<ResourceWarningPopup> buttonAction = null, bool autoHide = true)
			{
				this.Buttons.Add(new ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool>(this.BUTTON_TYPE_ACTION, buttonText, returnCode, buttonAction, autoHide));
				return this;
			}

			// Token: 0x06006045 RID: 24645 RVA: 0x000BA121 File Offset: 0x000B8321
			public ResourceWarningPopup.Builder AddButtonConfirm(string buttonText, string returnCode = "", UnityAction<ResourceWarningPopup> buttonAction = null, bool autoHide = true)
			{
				this.Buttons.Add(new ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool>(this.BUTTON_TYPE_CONFIRM, buttonText, returnCode, buttonAction, autoHide));
				return this;
			}

			// Token: 0x06006046 RID: 24646 RVA: 0x000BA13F File Offset: 0x000B833F
			public ResourceWarningPopup.Builder SetCloseCallback(UnityAction<ResourceWarningPopup> buttonAction)
			{
				this.CloseCallback = buttonAction;
				return this;
			}

			// Token: 0x06006047 RID: 24647 RVA: 0x000BA149 File Offset: 0x000B8349
			public ResourceWarningPopup.Builder SetButtonCloseVisible(bool isVisible)
			{
				this.VisibleClose = isVisible;
				return this;
			}

			// Token: 0x06006048 RID: 24648 RVA: 0x000BA154 File Offset: 0x000B8354
			public Task<string> ShowAsync()
			{
				ResourceWarningPopup.Builder.<ShowAsync>d__37 <ShowAsync>d__;
				<ShowAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
				<ShowAsync>d__.<>4__this = this;
				<ShowAsync>d__.<>1__state = -1;
				<ShowAsync>d__.<>t__builder.Start<ResourceWarningPopup.Builder.<ShowAsync>d__37>(ref <ShowAsync>d__);
				return <ShowAsync>d__.<>t__builder.Task;
			}

			// Token: 0x06006049 RID: 24649 RVA: 0x000BA197 File Offset: 0x000B8397
			public void Show()
			{
				this.ShowPopup(null);
			}

			// Token: 0x0600604A RID: 24650 RVA: 0x000BA1A0 File Offset: 0x000B83A0
			private void ShowPopup(Action<ResourceWarningPopup> hideCallback = null)
			{
				UnitySingleton<UIManager>.instance.Show("ResourceWarningPopup", LayerType.Sytem, ViewTransitionType.Active, delegate(BaseUIView view)
				{
					ResourceWarningPopup popup = (ResourceWarningPopup)view;
					popup._listButtons.DestroyChildren(delegate(ButtonText e)
					{
						UnityEngine.Object.Destroy(e.gameObject);
					});
					popup._listButtons.Clear();
					popup._listItemViews.DestroyChildren(delegate(StockItemViews e)
					{
						UnityEngine.Object.Destroy(e.gameObject);
					});
					popup._listItemViews.Clear();
					popup._listTexts.DestroyChildren(delegate(TMP_Text e)
					{
						UnityEngine.Object.Destroy(e.gameObject);
					});
					popup._listTexts.Clear();
					popup._txtTitle.SafeText(this.Title);
					popup._btnClose.SafeActive(this.VisibleClose);
					popup._btnClose.SetClickListener(delegate
					{
						popup.Hide();
					});
					popup.HidedEvent.RemoveAllListeners();
					popup.HidedEvent.AddListener(delegate
					{
						Action<ResourceWarningPopup> hideCallback2 = hideCallback;
						if (hideCallback2 != null)
						{
							hideCallback2(popup);
						}
						UnityAction<ResourceWarningPopup> closeCallback = this.CloseCallback;
						if (closeCallback == null)
						{
							return;
						}
						closeCallback(popup);
					});
					if (this.TitleBG == 2)
					{
						popup._imgTitleBG.sprite = popup._sprTitleError;
					}
					else if (this.TitleBG == 1)
					{
						popup._imgTitleBG.sprite = popup._sprTitleWarning;
					}
					else
					{
						popup._imgTitleBG.sprite = popup._sprTitleInfo;
					}
					foreach (ValueTuple<int, object> valueTuple in this.Lines)
					{
						if (valueTuple.Item1 == this.CONTENT_TYPE_TEXT)
						{
							TMP_Text tmp_Text = UnityEngine.Object.Instantiate<TMP_Text>(popup._lineText, popup._lineText.transform.parent, false);
							tmp_Text.SafeText((string)valueTuple.Item2);
							tmp_Text.SafeActive(true);
							popup._listTexts.Add(tmp_Text);
						}
						else if (valueTuple.Item1 == this.CONTENT_TYPE_ITEMS)
						{
							StockItemViews stockItemViews = UnityEngine.Object.Instantiate<StockItemViews>(popup._itemViews, popup._itemViews.transform.parent, false);
							stockItemViews.SetItems((List<StockItem>)valueTuple.Item2);
							stockItemViews.SafeActive(true);
							popup._listItemViews.Add(stockItemViews);
						}
					}
					using (List<ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool>>.Enumerator enumerator2 = this.Buttons.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ValueTuple<int, string, string, UnityAction<ResourceWarningPopup>, bool> tuple = enumerator2.Current;
							ButtonText buttonText = null;
							if (tuple.Item1 == this.BUTTON_TYPE_ACTION)
							{
								buttonText = UnityEngine.Object.Instantiate<ButtonText>(popup._btnAction, popup._btnAction.transform.parent, false);
							}
							else if (tuple.Item1 == this.BUTTON_TYPE_CONFIRM)
							{
								buttonText = UnityEngine.Object.Instantiate<ButtonText>(popup._btnConfirm, popup._btnAction.transform.parent, false);
							}
							if (buttonText != null)
							{
								buttonText.SafeActive(true);
								buttonText.SetText(tuple.Item2);
								buttonText.SetClickListener(delegate
								{
									popup.ReturnCode = tuple.Item3;
									UnityAction<ResourceWarningPopup> item = tuple.Item4;
									if (item != null)
									{
										item(popup);
									}
									if (tuple.Item5)
									{
										popup.Hide();
									}
								});
								popup._listButtons.Add(buttonText);
							}
						}
					}
					popup.RebuildLayout_ForChildren(popup.transform.ToRectTransform(), null);
				}, null, LayerQueueType.Normal, "", 0.8f, false, null);
			}

			// Token: 0x04002128 RID: 8488
			public int CONTENT_TYPE_TEXT;

			// Token: 0x04002129 RID: 8489
			public int CONTENT_TYPE_ITEMS = 1;

			// Token: 0x0400212A RID: 8490
			public int BUTTON_TYPE_ACTION = 10;

			// Token: 0x0400212B RID: 8491
			public int BUTTON_TYPE_CONFIRM = 11;

			// Token: 0x0400212C RID: 8492
			public const int TITLE_BG_INFO = 0;

			// Token: 0x0400212D RID: 8493
			public const int TITLE_BG_WARNING = 1;

			// Token: 0x0400212E RID: 8494
			public const int TITLE_BG_ERROR = 2;
		}
	}
}
