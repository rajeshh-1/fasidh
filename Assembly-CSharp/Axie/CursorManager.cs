using System;
using System.Collections.Generic;
using System.Linq;
using EasyButtons;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axie
{
	// Token: 0x0200115D RID: 4445
	public class CursorManager : MonoBehaviour
	{
		// Token: 0x060085D1 RID: 34257 RVA: 0x00135950 File Offset: 0x00133B50
		private void Awake()
		{
			if (CursorManager.instance != null && CursorManager.instance != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			CursorManager.instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.SetCursor(this.defaultCursor);
			this.RegisterCardBattleListener(CardBattleEventID.CursorChange, new Action<object>(this.OnCursorChange));
			this.RegisterHomeListener(HomeEventID.CursorChange, new Action<object>(this.OnCursorChange));
			SceneManager.sceneLoaded += this.SceneManager_sceneLoaded;
		}

		// Token: 0x060085D2 RID: 34258 RVA: 0x001359DC File Offset: 0x00133BDC
		private void Update()
		{
			if (Input.GetMouseButton(0))
			{
				if (!this.mouseIsDown)
				{
					this.mouseIsDown = true;
					this.SetCursor(this.currentCursor);
					return;
				}
			}
			else if (this.mouseIsDown)
			{
				this.mouseIsDown = false;
				this.SetCursor(this.currentCursor);
			}
		}

		// Token: 0x060085D3 RID: 34259 RVA: 0x00135A28 File Offset: 0x00133C28
		private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			this.RemoveCardBattleListener(CardBattleEventID.CursorChange, new Action<object>(this.OnCursorChange));
			this.RemoveHomeListener(HomeEventID.CursorChange, new Action<object>(this.OnCursorChange));
			this.RegisterCardBattleListener(CardBattleEventID.CursorChange, new Action<object>(this.OnCursorChange));
			this.RegisterHomeListener(HomeEventID.CursorChange, new Action<object>(this.OnCursorChange));
		}

		// Token: 0x060085D4 RID: 34260 RVA: 0x00135A85 File Offset: 0x00133C85
		private void OnCursorChange(object para)
		{
			if (para == null)
			{
				this.ResetCursor();
				return;
			}
			this.SetCursor((CursorType)para);
		}

		// Token: 0x060085D5 RID: 34261 RVA: 0x00135AA0 File Offset: 0x00133CA0
		[Button]
		public void SetCursor(CursorType type)
		{
			this.currentCursor = type;
			string theName = this.currentCursor.ToString();
			if (this.mouseIsDown)
			{
				theName += "_down";
			}
			CursorInfo cursorInfo = this.cursors.FirstOrDefault((CursorInfo x) => x.texture.name == theName);
			if (cursorInfo == null && this.cursors.Count > 0)
			{
				cursorInfo = this.cursors[0];
			}
			if (cursorInfo != null)
			{
				Vector2 b = this.mouseIsDown ? this.deltaHotspot : Vector2.zero;
				Cursor.SetCursor(cursorInfo.texture, cursorInfo.hotspot + b, cursorInfo.mode);
			}
		}

		// Token: 0x060085D6 RID: 34262 RVA: 0x00135B5B File Offset: 0x00133D5B
		[Button]
		public void ResetCursor()
		{
			this.SetCursor(this.defaultCursor);
		}

		// Token: 0x04003EF9 RID: 16121
		public static CursorManager instance;

		// Token: 0x04003EFA RID: 16122
		public List<CursorInfo> cursors;

		// Token: 0x04003EFB RID: 16123
		public CursorType defaultCursor;

		// Token: 0x04003EFC RID: 16124
		public Vector2 deltaHotspot = new Vector2(2f, 2f);

		// Token: 0x04003EFD RID: 16125
		private CursorType currentCursor;

		// Token: 0x04003EFE RID: 16126
		private bool mouseIsDown;
	}
}
