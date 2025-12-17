using System;
using System.Collections.Generic;
using Home.RoguelikePVE;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020011F3 RID: 4595
	public class Riddler : MonoBehaviour
	{
		// Token: 0x06008882 RID: 34946 RVA: 0x0013D8EE File Offset: 0x0013BAEE
		public static Riddler CreateInstnace(Transform parent)
		{
			return Resources.Load<GameObject>("Prefabs/Battle/Riddler").CreateInstance(parent, false).GetComponent<Riddler>();
		}

		// Token: 0x06008883 RID: 34947 RVA: 0x0013D906 File Offset: 0x0013BB06
		private void Awake()
		{
			this._message.SafeActive(false);
			this._showedIntro = this.MarkerData.skipRiddleIntro;
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x06008884 RID: 34948 RVA: 0x0013D925 File Offset: 0x0013BB25
		// (set) Token: 0x06008885 RID: 34949 RVA: 0x0013D92D File Offset: 0x0013BB2D
		public BattleState BattleState { get; set; }

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x06008886 RID: 34950 RVA: 0x0013D936 File Offset: 0x0013BB36
		// (set) Token: 0x06008887 RID: 34951 RVA: 0x0013D93E File Offset: 0x0013BB3E
		public RiddlerFighter RiddlerFighter { get; private set; }

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x06008888 RID: 34952 RVA: 0x0013D8B1 File Offset: 0x0013BAB1
		public UserFeatureMarkerData MarkerData
		{
			get
			{
				return Locators.DataSystem.Get<UserFeatureMarkerData>(null);
			}
		}

		// Token: 0x06008889 RID: 34953 RVA: 0x0013D947 File Offset: 0x0013BB47
		private void OnEnable()
		{
			this._showedIntro = this.MarkerData.skipRiddleIntro;
		}

		// Token: 0x0600888A RID: 34954 RVA: 0x0013D95A File Offset: 0x0013BB5A
		public void OnClick_Outside()
		{
			this._message.SafeActive(false);
		}

		// Token: 0x0600888B RID: 34955 RVA: 0x0013D968 File Offset: 0x0013BB68
		public void AddStatus(StatusState status)
		{
			this.RiddlerFighter.Add(status);
			if (!this._showedIntro)
			{
				this._showedIntro = true;
				RiddleIntro.ShowPopup();
			}
		}

		// Token: 0x0600888C RID: 34956 RVA: 0x0013D98A File Offset: 0x0013BB8A
		public void SetRiddlerFighter(RiddlerFighter riddlerFighter)
		{
			this.RiddlerFighter = riddlerFighter;
			this.RiddlerFighter.OnClicked.AddListener(new UnityAction<RiddlerFighterData>(this.ClickOnStatus));
		}

		// Token: 0x0600888D RID: 34957 RVA: 0x0013D9B0 File Offset: 0x0013BBB0
		private void ClickOnStatus(RiddlerFighterData data)
		{
			if (data.Index >= 0 && data.Index < this._pivots.Count)
			{
				this._message.transform.ToRectTransform().pivot = this._pivots[data.Index];
			}
			this._message.transform.position = data.Riddler.transform.position;
			this._message.Set(data.Title, data.Message, data.Icon);
			this._message.SetLock(data.IsLocked);
			this._message.SafeActive(true);
		}

		// Token: 0x0600888E RID: 34958 RVA: 0x0013DA59 File Offset: 0x0013BC59
		public void ShowMessage()
		{
			this._message.SafeActive(true);
		}

		// Token: 0x040040AB RID: 16555
		[SerializeField]
		private RiddlerMessage _message;

		// Token: 0x040040AC RID: 16556
		[SerializeField]
		private List<Vector2> _pivots;

		// Token: 0x040040AD RID: 16557
		private bool _showedIntro;
	}
}
