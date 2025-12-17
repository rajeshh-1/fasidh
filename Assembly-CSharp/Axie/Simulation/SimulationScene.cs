using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using EasyButtons;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axie.Simulation
{
	// Token: 0x02001234 RID: 4660
	[RequireComponent(typeof(TestCaseRunner))]
	public class SimulationScene : MonoBehaviour
	{
		// Token: 0x06008A37 RID: 35383 RVA: 0x001441AC File Offset: 0x001423AC
		private void OnValidate()
		{
			if (this.runner == null)
			{
				this.runner = base.GetComponent<TestCaseRunner>();
			}
		}

		// Token: 0x06008A38 RID: 35384 RVA: 0x001441C8 File Offset: 0x001423C8
		[Button]
		public void RunAllCases()
		{
			this.testCases = SimulationScene.loadTestCases();
			this.testCases.Sort((TestCase x, TestCase y) => UnityEngine.Random.Range(-1, 2));
			Debug.Log("[sim] test_cases loaded");
			this.failedAbilities.Clear();
			this.startTime = Time.realtimeSinceStartup;
			int num = this.testCases.Count((TestCase x) => x.results.Count == this.step);
			Debug.Log(string.Format("[sim] start run cases: {0} cases", num));
			this.PickCaseAndRun();
		}

		// Token: 0x06008A39 RID: 35385 RVA: 0x00144260 File Offset: 0x00142460
		[Button]
		public void RunFailCases(int failCount)
		{
			this.testCases = SimulationScene.loadTestCases();
			this.testCases.RemoveAll(delegate(TestCase x)
			{
				if (!SimulationScene.stableParts.ContainsValue(x.abilityId))
				{
					return x.results.Count((int i) => i == 0) < failCount;
				}
				return false;
			});
			this.testCases.Sort((TestCase x, TestCase y) => UnityEngine.Random.Range(-1, 2));
			Debug.Log("[sim] test_cases loaded");
			this.failedAbilities.Clear();
			this.startTime = Time.realtimeSinceStartup;
			int num = this.testCases.Count((TestCase x) => x.results.Count == this.step);
			Debug.Log(string.Format("[sim] start run cases: {0} cases", num));
			this.PickCaseAndRun();
		}

		// Token: 0x06008A3A RID: 35386 RVA: 0x00144324 File Offset: 0x00142524
		private void PickCaseAndRun()
		{
			List<string> item;
			List<string> item2;
			List<string> item3;
			if (this.mode != RunMode.AllFastest)
			{
				ValueTuple<List<string>, List<string>, List<string>> valueTuple = this.PickCasesFail();
				item = valueTuple.Item1;
				item2 = valueTuple.Item2;
				item3 = valueTuple.Item3;
			}
			else
			{
				ValueTuple<List<string>, List<string>, List<string>> valueTuple = this.PickCases();
				item = valueTuple.Item1;
				item2 = valueTuple.Item2;
				item3 = valueTuple.Item3;
			}
			if (item == null)
			{
				this.<PickCaseAndRun>g__onComplete|11_0();
				return;
			}
			List<string> list = new List<string>();
			list.AddRange(item);
			list.AddRange(item2);
			list.AddRange(item3);
			if (list.Count((string x) => !SimulationScene.stableParts.ContainsValue(x)) > 0)
			{
				base.StartCoroutine(this.runner.RunCase(item, item2, item3, this.equipRune, this.equipCharm, new Action<HashSet<string>>(this.OnBattleError), new Action<bool, HashSet<string>>(this.OnBattleComplete)));
				return;
			}
			this.<PickCaseAndRun>g__onComplete|11_0();
		}

		// Token: 0x06008A3B RID: 35387 RVA: 0x00144400 File Offset: 0x00142600
		[return: TupleElementNames(new string[]
		{
			"list1",
			"list2",
			"list3"
		})]
		private ValueTuple<List<string>, List<string>, List<string>> PickCasesFail()
		{
			TestCase testCase = this.testCases.FirstOrDefault((TestCase x) => x.results.Count == this.step && !SimulationScene.stableParts.ContainsValue(x.abilityId));
			if (testCase == null)
			{
				return new ValueTuple<List<string>, List<string>, List<string>>(null, null, null);
			}
			List<KeyValuePair<PartType, string>> list = (from x in new Dictionary<PartType, string>(SimulationScene.stableParts)
			select x).ToList<KeyValuePair<PartType, string>>();
			list.RemoveAll((KeyValuePair<PartType, string> x) => x.Key == testCase.partType);
			List<string> list2 = (from x in list
			select x.Value).ToList<string>();
			list2.Add(testCase.abilityId);
			return new ValueTuple<List<string>, List<string>, List<string>>(list2, list2, list2);
		}

		// Token: 0x06008A3C RID: 35388 RVA: 0x001444D0 File Offset: 0x001426D0
		[return: TupleElementNames(new string[]
		{
			"list1",
			"list2",
			"list3"
		})]
		private ValueTuple<List<string>, List<string>, List<string>> PickCases()
		{
			SimulationScene.<>c__DisplayClass13_0 CS$<>8__locals1 = new SimulationScene.<>c__DisplayClass13_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.selectings = new List<string>();
			PartType[] source = (from PartType x in Enum.GetValues(typeof(PartType))
			where x != PartType.None
			select x).ToArray<PartType>();
			List<string> list = (from x in source.Select(new Func<PartType, TestCase>(CS$<>8__locals1.<PickCases>g__getCase|0))
			select x.abilityId).ToList<string>();
			CS$<>8__locals1.selectings.AddRange(list);
			List<string> list2 = (from x in source.Select(new Func<PartType, TestCase>(CS$<>8__locals1.<PickCases>g__getCase|0))
			select x.abilityId).ToList<string>();
			CS$<>8__locals1.selectings.AddRange(list2);
			List<string> list3 = (from x in source.Select(new Func<PartType, TestCase>(CS$<>8__locals1.<PickCases>g__getCase|0))
			select x.abilityId).ToList<string>();
			CS$<>8__locals1.selectings.AddRange(list3);
			return new ValueTuple<List<string>, List<string>, List<string>>(list, list2, list3);
		}

		// Token: 0x06008A3D RID: 35389 RVA: 0x00144611 File Offset: 0x00142811
		private void OnBattleError(HashSet<string> abilities)
		{
			this.OnBattleLog(false, abilities);
		}

		// Token: 0x06008A3E RID: 35390 RVA: 0x0014461B File Offset: 0x0014281B
		private void OnBattleComplete(bool success, HashSet<string> abilities)
		{
			this.OnBattleLog(success, abilities);
			base.SendMessage("PickCaseAndRun");
		}

		// Token: 0x06008A3F RID: 35391 RVA: 0x00144630 File Offset: 0x00142830
		private void OnBattleLog(bool success, HashSet<string> abilities)
		{
			using (HashSet<string>.Enumerator enumerator = abilities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string abilityId = enumerator.Current;
					TestCase testCase = this.testCases.FirstOrDefault((TestCase x) => x.abilityId == abilityId);
					if (testCase != null)
					{
						while (testCase.results.Count <= this.step)
						{
							testCase.results.Add(success ? 1 : 0);
						}
						testCase.results[this.step] = (success ? 1 : 0);
					}
					else
					{
						Debug.LogError("[sim] null testcase: " + abilityId);
					}
				}
			}
			if (!success)
			{
				foreach (string item in abilities)
				{
					this.failedAbilities.Add(item);
				}
			}
			SimulationScene.saveTestCases(this.testCases);
		}

		// Token: 0x06008A40 RID: 35392 RVA: 0x0014474C File Offset: 0x0014294C
		public void OnChangeEquipRuneCharm(bool isOn)
		{
			this.equipRune = isOn;
			this.equipCharm = isOn;
		}

		// Token: 0x06008A41 RID: 35393 RVA: 0x0014475C File Offset: 0x0014295C
		public static void OpenSimulationScreen()
		{
			SceneManager.LoadSceneAsync("Simulation", LoadSceneMode.Single).allowSceneActivation = true;
		}

		// Token: 0x06008A42 RID: 35394 RVA: 0x00144770 File Offset: 0x00142970
		[Button]
		public void RevertList()
		{
			if (!File.Exists(SimulationScene.filePath))
			{
				return;
			}
			List<TestCase> list = JsonConvert.DeserializeObject<List<TestCase>>(File.ReadAllText(SimulationScene.filePath));
			list.Reverse();
			File.WriteAllText(SimulationScene.filePath, JsonConvert.SerializeObject(list));
			Debug.Log("[sim] DONE");
		}

		// Token: 0x06008A43 RID: 35395 RVA: 0x001447BA File Offset: 0x001429BA
		private static void saveTestCases(List<TestCase> list)
		{
			File.WriteAllText(SimulationScene.filePath, JsonConvert.SerializeObject(list));
		}

		// Token: 0x06008A44 RID: 35396 RVA: 0x001447CC File Offset: 0x001429CC
		private static List<TestCase> loadTestCases()
		{
			if (!File.Exists(SimulationScene.filePath))
			{
				return new List<TestCase>();
			}
			return JsonConvert.DeserializeObject<List<TestCase>>(File.ReadAllText(SimulationScene.filePath));
		}

		// Token: 0x06008A45 RID: 35397 RVA: 0x001447F0 File Offset: 0x001429F0
		[Button]
		public static void ClearToStep(int step)
		{
			List<TestCase> list = SimulationScene.loadTestCases();
			foreach (TestCase testCase in list)
			{
				while (testCase.results.Count > step)
				{
					testCase.results.RemoveAt(testCase.results.Count - 1);
				}
			}
			File.WriteAllText(SimulationScene.filePath, JsonConvert.SerializeObject(list));
			Debug.Log("[sim] list cases fixed!");
		}

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x06008A46 RID: 35398 RVA: 0x00144880 File Offset: 0x00142A80
		public static string filePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "test_cases.json");
			}
		}

		// Token: 0x06008A4A RID: 35402 RVA: 0x00144924 File Offset: 0x00142B24
		[CompilerGenerated]
		private void <PickCaseAndRun>g__onComplete|11_0()
		{
			float num = Time.realtimeSinceStartup - this.startTime;
			Debug.Log(string.Format("[sim] Finish all cases: in {0}s, fail {1} cases", num, this.failedAbilities.Count));
			Debug.Log("[sim] ================================================");
		}

		// Token: 0x04004161 RID: 16737
		public TestCaseRunner runner;

		// Token: 0x04004162 RID: 16738
		public RunMode mode;

		// Token: 0x04004163 RID: 16739
		public bool equipRune;

		// Token: 0x04004164 RID: 16740
		public bool equipCharm;

		// Token: 0x04004165 RID: 16741
		[Tooltip("start at 0")]
		public int step;

		// Token: 0x04004166 RID: 16742
		private List<TestCase> testCases = new List<TestCase>();

		// Token: 0x04004167 RID: 16743
		private readonly HashSet<string> failedAbilities = new HashSet<string>();

		// Token: 0x04004168 RID: 16744
		private float startTime;

		// Token: 0x04004169 RID: 16745
		private static readonly Dictionary<PartType, string> stableParts = new Dictionary<PartType, string>
		{
			{
				PartType.Eyes,
				"beast-eyes-10"
			},
			{
				PartType.Ears,
				"bug-ears-12"
			},
			{
				PartType.Tail,
				"beast-tail-12"
			},
			{
				PartType.Back,
				"beast-back-12"
			},
			{
				PartType.Horn,
				"plant-horn-04"
			},
			{
				PartType.Mouth,
				"bug-mouth-10"
			}
		};
	}
}
