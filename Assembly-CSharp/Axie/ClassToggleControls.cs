using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000C3E RID: 3134
	public class ClassToggleControls
	{
		// Token: 0x06006F85 RID: 28549 RVA: 0x000F0268 File Offset: 0x000EE468
		public ClassToggleControls(MonoBehaviourPool pool, Action<ClassToggleControl> action)
		{
			this._pool = pool;
			this._onAction = action;
			this.InitControls();
			this.SetActiveControl(-1, false);
		}

		// Token: 0x06006F86 RID: 28550 RVA: 0x000F0298 File Offset: 0x000EE498
		private void InitControls()
		{
			this._controls[-1] = new ClassToggleControl(this._pool.Get<ComponentLinker>(), -1, new Action<ClassToggleControl>(this.OnToggleChanged));
			this._controls[9] = new ClassToggleControl(this._pool.Get<ComponentLinker>(), 9, new Action<ClassToggleControl>(this.OnToggleChanged));
			for (int i = 0; i < 9; i++)
			{
				this._controls[i] = new ClassToggleControl(this._pool.Get<ComponentLinker>(), i, new Action<ClassToggleControl>(this.OnToggleChanged));
			}
		}

		// Token: 0x06006F87 RID: 28551 RVA: 0x000F0330 File Offset: 0x000EE530
		public void SetActiveControl(int id, bool notify)
		{
			ClassToggleControl control = this.GetControl(id);
			if (control == null)
			{
				return;
			}
			this.SetActiveControl(control, notify);
		}

		// Token: 0x06006F88 RID: 28552 RVA: 0x000F0351 File Offset: 0x000EE551
		public ClassToggleControl GetActiveControl()
		{
			return this._controls.Values.FirstOrDefault((ClassToggleControl control) => control.Toggle.isOn);
		}

		// Token: 0x06006F89 RID: 28553 RVA: 0x000F0384 File Offset: 0x000EE584
		public ClassToggleControl GetControl(int id)
		{
			ClassToggleControl result;
			this._controls.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x06006F8A RID: 28554 RVA: 0x000F03A1 File Offset: 0x000EE5A1
		private void OnToggleChanged(ClassToggleControl selectedControl)
		{
			this.SetActiveControl(selectedControl, true);
		}

		// Token: 0x06006F8B RID: 28555 RVA: 0x000F03AC File Offset: 0x000EE5AC
		private void SetActiveControl(ClassToggleControl selectedControl, bool notify)
		{
			this._controls.Values.ForEach(delegate(ClassToggleControl control)
			{
				bool flag = control == selectedControl;
				control.Toggle.SetIsOnWithoutNotify(flag);
				control.Toggle.interactable = !flag;
			});
			if (notify)
			{
				Action<ClassToggleControl> onAction = this._onAction;
				if (onAction == null)
				{
					return;
				}
				onAction(selectedControl);
			}
		}

		// Token: 0x04002E1C RID: 11804
		private MonoBehaviourPool _pool;

		// Token: 0x04002E1D RID: 11805
		private Dictionary<int, ClassToggleControl> _controls = new Dictionary<int, ClassToggleControl>();

		// Token: 0x04002E1E RID: 11806
		private Action<ClassToggleControl> _onAction;
	}
}
