using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Home.RoguelikePVE;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020011F4 RID: 4596
	public class RiddlerFighter : MonoBehaviour
	{
		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x06008890 RID: 34960 RVA: 0x0013DA67 File Offset: 0x0013BC67
		// (set) Token: 0x06008891 RID: 34961 RVA: 0x0013DA6F File Offset: 0x0013BC6F
		public BattleState BattleState { get; set; }

		// Token: 0x06008892 RID: 34962 RVA: 0x0013DA78 File Offset: 0x0013BC78
		public static RiddlerFighter CreateInstance(Transform parent)
		{
			return Resources.Load<GameObject>("Prefabs/Battle/RiddlerFighter").CreateInstance(parent, false).GetComponent<RiddlerFighter>();
		}

		// Token: 0x06008893 RID: 34963 RVA: 0x0013DA90 File Offset: 0x0013BC90
		private void Awake()
		{
			this._waitingCodes.Add(RoguelikeConfig.RiddleStatusCode_1);
			this._waitingCodes.Add(RoguelikeConfig.RiddleStatusCode_2);
			this._list.AddRange(RoguelikeConfig.Datas);
			for (int i = 0; i < this._list.Count; i++)
			{
				RiddlerFighterData data = this._list[i];
				this._dict[data.code] = data;
				data.Riddler = this._statuses[i];
				data.Icon = this._riddleIcons[i];
				data.Title = I2L.SafeGet(data.i2l_title_key, null, null);
				data.Message = I2L.SafeGet(data.i2l_message_key, null, null);
				data.Riddler.SetLock(true);
				data.Riddler.View.button.SetClickListener(delegate
				{
					this.OnClicked.Invoke(data);
				});
			}
		}

		// Token: 0x06008894 RID: 34964 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x06008895 RID: 34965 RVA: 0x0013DBC3 File Offset: 0x0013BDC3
		// (set) Token: 0x06008896 RID: 34966 RVA: 0x0013DBCB File Offset: 0x0013BDCB
		public UnityEvent<RiddlerFighterData> OnClicked { get; private set; } = new UnityEvent<RiddlerFighterData>();

		// Token: 0x06008897 RID: 34967 RVA: 0x0013DBD4 File Offset: 0x0013BDD4
		public void Add(StatusState status)
		{
			string codeString = status.Info.CodeString;
			if (this._waitingCodes.Contains(codeString) && status.Counter == 0U)
			{
				if (status.AffectedCardIds.Count > 0)
				{
					uint id = status.AffectedCardIds[0];
					CardState card = this.BattleState.GetCard(id);
					BattleCardInfo battleCardInfo;
					if (UnitySingleton<BattleCardDictionary>.instance.TryFind(card.uniqueId.ToString(), out battleCardInfo))
					{
						CardInfo master = battleCardInfo.master;
						AbilityType abilityType = master.abilityType;
						AxieClass partClass = master.partClass;
						string message = this.GetMessage(abilityType, partClass);
						RiddlerFighterData data;
						if (this._dict.TryGetValue(codeString, out data))
						{
							RiddlerFighter.ClassData classData = this._classesData.Find((RiddlerFighter.ClassData e) => e.cls == partClass);
							if (classData != null)
							{
								data.Riddler.SetClass(classData.background);
							}
							string address = "card-tag/" + abilityType.ToString() + ".png";
							UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(address, delegate(string _, Sprite sprite)
							{
								data.Riddler.SetAbility(sprite);
							}, null);
							data.Message = data.Message.Replace("{desc}", message);
						}
						this.AddShowingCode(codeString);
					}
				}
				this._waitingCodes.Remove(codeString);
			}
			if (this._dict.ContainsKey(codeString) && status.Counter > 0U)
			{
				this.RemoveShowingCode(codeString);
				this.CheckToShowFinalCode();
			}
		}

		// Token: 0x06008898 RID: 34968 RVA: 0x0013DD70 File Offset: 0x0013BF70
		private void CheckToShowFinalCode()
		{
			if (this._showingCodes.Count == 0)
			{
				string finlaCode = RoguelikeConfig.RiddleStatusCode_Final;
				RiddlerFighterData riddlerFighterData;
				if (this._dict.TryGetValue(finlaCode, out riddlerFighterData))
				{
					riddlerFighterData.Message = I2L.SafeGet(riddlerFighterData.i2l_message_key, null, null);
				}
				this.AddShowingCode(finlaCode);
				Runner.RunAfterSeconds(0.5f, delegate
				{
					foreach (RiddlerFighterData riddlerFighterData2 in this._list)
					{
						if (riddlerFighterData2.code != finlaCode)
						{
							riddlerFighterData2.Riddler.SafeActive(false);
						}
					}
				}, null);
			}
		}

		// Token: 0x06008899 RID: 34969 RVA: 0x0013DDF0 File Offset: 0x0013BFF0
		private void AddShowingCode(string code)
		{
			this._showingCodes.Add(code);
			RiddlerFighterData riddlerFighterData;
			if (this._dict.TryGetValue(code, out riddlerFighterData))
			{
				riddlerFighterData.value = 1;
				riddlerFighterData.Riddler.SetLock(false);
			}
		}

		// Token: 0x0600889A RID: 34970 RVA: 0x0013DE2C File Offset: 0x0013C02C
		private void RemoveShowingCode(string key)
		{
			this._showingCodes.Remove(key);
			RiddlerFighterData riddlerFighterData;
			if (this._dict.TryGetValue(key, out riddlerFighterData))
			{
				riddlerFighterData.value = 2;
				riddlerFighterData.Riddler.SetCompleted(true);
			}
		}

		// Token: 0x0600889B RID: 34971 RVA: 0x0013DE6C File Offset: 0x0013C06C
		private string GetMessage(AbilityType abilityType, AxieClass partClass)
		{
			string text;
			switch (abilityType)
			{
			case AbilityType.AttackMelee:
				text = "attack";
				break;
			case AbilityType.AttackRanged:
				text = "attack";
				break;
			case AbilityType.Skill:
				text = "skill";
				break;
			case AbilityType.Secret:
				text = "secret";
				break;
			default:
				text = abilityType.ToString().ToLower();
				break;
			}
			string str = text;
			string str2 = partClass.ToString().ToLower();
			string text2 = "Status/status.desc.pve_riddle_card_" + str + "_" + str2;
			string text3 = I2L.SafeGet(text2, null, null);
			if (!text3.IsOk())
			{
				return text2;
			}
			return text3;
		}

		// Token: 0x040040B0 RID: 16560
		[SerializeField]
		private List<RiddlerFighter.ClassData> _classesData;

		// Token: 0x040040B1 RID: 16561
		[SerializeField]
		private List<RiddlerStatus> _statuses;

		// Token: 0x040040B2 RID: 16562
		[SerializeField]
		private List<Sprite> _riddleIcons;

		// Token: 0x040040B3 RID: 16563
		private List<string> _waitingCodes = new List<string>();

		// Token: 0x040040B4 RID: 16564
		private List<string> _showingCodes = new List<string>();

		// Token: 0x040040B5 RID: 16565
		private List<RiddlerFighterData> _list = new List<RiddlerFighterData>();

		// Token: 0x040040B6 RID: 16566
		private Dictionary<string, RiddlerFighterData> _dict = new Dictionary<string, RiddlerFighterData>();

		// Token: 0x020011F5 RID: 4597
		[Serializable]
		public class ClassData
		{
			// Token: 0x040040B9 RID: 16569
			public AxieClass cls;

			// Token: 0x040040BA RID: 16570
			public Sprite background;
		}
	}
}
