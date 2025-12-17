using System;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008E3 RID: 2275
	public class WarningPopup : BaseUIView
	{
		// Token: 0x06006076 RID: 24694 RVA: 0x000BAD38 File Offset: 0x000B8F38
		public static WarningPopup.ConfirmBuilder CreateConfirm()
		{
			return new WarningPopup.ConfirmBuilder();
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x000BAD3F File Offset: 0x000B8F3F
		public static WarningPopup.ActionsBuilder CreateActions()
		{
			return new WarningPopup.ActionsBuilder();
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x000BAD48 File Offset: 0x000B8F48
		public static void ShowConfirm(string message, string title = "", string buttonTextOk = "", string buttonTextCancel = "", Action<bool> callback = null, bool showButtonClose = true, bool showButtonCancel = true)
		{
			UnitySingleton<UIManager>.instance.Show("WarningPopup", LayerType.Sytem, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				string text = title.IsOk() ? title : I2L.confirm;
				string text2 = buttonTextOk.IsOk() ? buttonTextOk : I2L.ok;
				string text3 = buttonTextCancel.IsOk() ? buttonTextCancel : I2L.cancel;
				WarningPopup popup = (WarningPopup)view;
				popup._txtTitle.SafeText(text);
				popup._txtContent.SafeText(message);
				popup._btnOk.SetText(text2);
				popup._btnCancel.SetText(text3);
				popup._btnClose.SafeActive(showButtonClose);
				popup._btnCancel.SafeActive(showButtonCancel);
				popup._actionOkCancel.SafeActive(true);
				popup._actionButtons.SafeActive(false);
				popup.RebuildLayout();
				popup._btnOk.SetClickListener(delegate
				{
					popup.Hide();
					Action<bool> callback2 = callback;
					if (callback2 == null)
					{
						return;
					}
					callback2(true);
				});
				popup._btnCancel.SetClickListener(delegate
				{
					popup.Hide();
					Action<bool> callback2 = callback;
					if (callback2 == null)
					{
						return;
					}
					callback2(false);
				});
				popup._btnClose.SetClickListener(delegate
				{
					popup.Hide();
					Action<bool> callback2 = callback;
					if (callback2 == null)
					{
						return;
					}
					callback2(false);
				});
			}, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x000BADBC File Offset: 0x000B8FBC
		public static void ShowActions(string message, string title, string buttonTextAction1, string buttonTextAction2, string buttonTextAction3, Action callback1, Action callback2, Action callback3, Action callbackClose = null, bool showButtonClose = true)
		{
			UnitySingleton<UIManager>.instance.Show("WarningPopup", LayerType.Sytem, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				string text = title.IsOk() ? title : I2L.warning;
				WarningPopup popup = (WarningPopup)view;
				popup._txtTitle.SafeText(text);
				popup._txtContent.SafeText(message);
				popup._btnClose.SafeActive(showButtonClose);
				popup._actionOkCancel.SafeActive(false);
				popup._actionButtons.SafeActive(true);
				popup._btnAction1.SafeActive(false);
				popup._btnAction2.SafeActive(false);
				popup._btnAction3.SafeActive(false);
				if (buttonTextAction1 != null)
				{
					popup._btnAction1.SetText(buttonTextAction1);
					popup._btnAction1.SafeActive(true);
					popup._btnAction1.SetClickListener(delegate
					{
						popup.Hide();
						Action callback4 = callback1;
						if (callback4 == null)
						{
							return;
						}
						callback4();
					});
				}
				if (buttonTextAction2 != null)
				{
					popup._btnAction2.SetText(buttonTextAction2);
					popup._btnAction2.SafeActive(true);
					popup._btnAction2.SetClickListener(delegate
					{
						popup.Hide();
						Action callback4 = callback2;
						if (callback4 == null)
						{
							return;
						}
						callback4();
					});
				}
				if (buttonTextAction3 != null)
				{
					popup._btnAction3.SetText(buttonTextAction3);
					popup._btnAction3.SafeActive(true);
					popup._btnAction3.SetClickListener(delegate
					{
						popup.Hide();
						Action callback4 = callback3;
						if (callback4 == null)
						{
							return;
						}
						callback4();
					});
				}
				if (showButtonClose)
				{
					popup._btnClose.SetClickListener(delegate
					{
						popup.Hide();
						Action callbackClose2 = callbackClose;
						if (callbackClose2 == null)
						{
							return;
						}
						callbackClose2();
					});
				}
				popup.RebuildLayout();
			}, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x000BAE46 File Offset: 0x000B9046
		public void RebuildLayout()
		{
			this.RebuildLayout_ForChildren((RectTransform)base.transform, null);
		}

		// Token: 0x04002163 RID: 8547
		[SerializeField]
		private TMP_Text _txtTitle;

		// Token: 0x04002164 RID: 8548
		[SerializeField]
		private TMP_Text _txtContent;

		// Token: 0x04002165 RID: 8549
		[SerializeField]
		private RectTransform _actionControl;

		// Token: 0x04002166 RID: 8550
		[SerializeField]
		private RectTransform _actionOkCancel;

		// Token: 0x04002167 RID: 8551
		[SerializeField]
		private RectTransform _actionButtons;

		// Token: 0x04002168 RID: 8552
		[SerializeField]
		private ButtonText _btnClose;

		// Token: 0x04002169 RID: 8553
		[SerializeField]
		private ButtonText _btnOk;

		// Token: 0x0400216A RID: 8554
		[SerializeField]
		private ButtonText _btnCancel;

		// Token: 0x0400216B RID: 8555
		[SerializeField]
		private ButtonText _btnAction1;

		// Token: 0x0400216C RID: 8556
		[SerializeField]
		private ButtonText _btnAction2;

		// Token: 0x0400216D RID: 8557
		[SerializeField]
		private ButtonText _btnAction3;

		// Token: 0x020008E4 RID: 2276
		public class Builder<T> where T : WarningPopup.Builder<T>
		{
			// Token: 0x0600607C RID: 24700 RVA: 0x000BAE5A File Offset: 0x000B905A
			public T SetTitle(string title)
			{
				this._title = title;
				return (T)((object)this);
			}

			// Token: 0x0600607D RID: 24701 RVA: 0x000BAE69 File Offset: 0x000B9069
			public T SetMessage(string message)
			{
				this._message = message;
				return (T)((object)this);
			}

			// Token: 0x0600607E RID: 24702 RVA: 0x000BAE78 File Offset: 0x000B9078
			public T SetCallback_ButtonClose(Action callback)
			{
				this._callbackClose = callback;
				return (T)((object)this);
			}

			// Token: 0x0600607F RID: 24703 RVA: 0x000BAE87 File Offset: 0x000B9087
			public T SetVisible_ButtonClose(bool isVisible)
			{
				this._visibleClose = isVisible;
				return (T)((object)this);
			}

			// Token: 0x0400216E RID: 8558
			protected string _title;

			// Token: 0x0400216F RID: 8559
			protected string _message = "";

			// Token: 0x04002170 RID: 8560
			protected Action _callbackClose;

			// Token: 0x04002171 RID: 8561
			protected bool _visibleClose = true;
		}

		// Token: 0x020008E5 RID: 2277
		public class ConfirmBuilder : WarningPopup.Builder<WarningPopup.ConfirmBuilder>
		{
			// Token: 0x06006081 RID: 24705 RVA: 0x000BAEB0 File Offset: 0x000B90B0
			public WarningPopup.ConfirmBuilder SetButtonOkText(string text)
			{
				this._okText = text;
				return this;
			}

			// Token: 0x06006082 RID: 24706 RVA: 0x000BAEBA File Offset: 0x000B90BA
			public WarningPopup.ConfirmBuilder SetButtonCancelText(string text)
			{
				this._cancelText = text;
				return this;
			}

			// Token: 0x06006083 RID: 24707 RVA: 0x000BAEC4 File Offset: 0x000B90C4
			public WarningPopup.ConfirmBuilder SetCallback(Action<bool> callback)
			{
				this._callback = callback;
				return this;
			}

			// Token: 0x06006084 RID: 24708 RVA: 0x000BAECE File Offset: 0x000B90CE
			public WarningPopup.ConfirmBuilder SetVisible_ButtonCancel(bool isVisible)
			{
				this._visibleCancel = isVisible;
				return this;
			}

			// Token: 0x06006085 RID: 24709 RVA: 0x000BAED8 File Offset: 0x000B90D8
			public void Show()
			{
				WarningPopup.ShowConfirm(this._message, this._title, this._okText, this._cancelText, this._callback, this._visibleClose, this._visibleCancel);
			}

			// Token: 0x04002172 RID: 8562
			private string _okText;

			// Token: 0x04002173 RID: 8563
			private string _cancelText;

			// Token: 0x04002174 RID: 8564
			private Action<bool> _callback;

			// Token: 0x04002175 RID: 8565
			private bool _visibleCancel = true;
		}

		// Token: 0x020008E6 RID: 2278
		public class ActionsBuilder : WarningPopup.Builder<WarningPopup.ActionsBuilder>
		{
			// Token: 0x06006087 RID: 24711 RVA: 0x000BAF18 File Offset: 0x000B9118
			public WarningPopup.ActionsBuilder SetAction1(string buttonActionText, Action callback)
			{
				this._action1 = buttonActionText;
				this._callback1 = callback;
				return this;
			}

			// Token: 0x06006088 RID: 24712 RVA: 0x000BAF29 File Offset: 0x000B9129
			public WarningPopup.ActionsBuilder SetAction2(string buttonActionText, Action callback)
			{
				this._action2 = buttonActionText;
				this._callback2 = callback;
				return this;
			}

			// Token: 0x06006089 RID: 24713 RVA: 0x000BAF3A File Offset: 0x000B913A
			public WarningPopup.ActionsBuilder SetAction3(string buttonActionText, Action callback)
			{
				this._action3 = buttonActionText;
				this._callback3 = callback;
				return this;
			}

			// Token: 0x0600608A RID: 24714 RVA: 0x000BAF4C File Offset: 0x000B914C
			public void Show()
			{
				WarningPopup.ShowActions(this._message, this._title, this._action1, this._action2, this._action3, this._callback1, this._callback2, this._callback3, this._callbackClose, this._visibleClose);
			}

			// Token: 0x04002176 RID: 8566
			private string _action1;

			// Token: 0x04002177 RID: 8567
			private string _action2;

			// Token: 0x04002178 RID: 8568
			private string _action3;

			// Token: 0x04002179 RID: 8569
			private Action _callback1;

			// Token: 0x0400217A RID: 8570
			private Action _callback2;

			// Token: 0x0400217B RID: 8571
			private Action _callback3;
		}
	}
}
