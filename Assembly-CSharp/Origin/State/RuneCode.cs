using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002A9 RID: 681
	public sealed class RuneCode : IEnumState, IState
	{
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x00046A9D File Offset: 0x00044C9D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x00046AA5 File Offset: 0x00044CA5
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x00046AAD File Offset: 0x00044CAD
		public uint Tag { get; set; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x00046AB6 File Offset: 0x00044CB6
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x00046ABE File Offset: 0x00044CBE
		public IState Variant { get; set; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x00046AC7 File Offset: 0x00044CC7
		[JsonIgnore]
		public RuneCode.HpBoost HpBoostVariant
		{
			get
			{
				return this.Variant as RuneCode.HpBoost;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00046AD4 File Offset: 0x00044CD4
		[JsonIgnore]
		public RuneCode.DamageBoost DamageBoostVariant
		{
			get
			{
				return this.Variant as RuneCode.DamageBoost;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x00046AE1 File Offset: 0x00044CE1
		[JsonIgnore]
		public RuneCode.NeutralOffensive1 NeutralOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralOffensive1;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x00046AEE File Offset: 0x00044CEE
		[JsonIgnore]
		public RuneCode.NeutralOffensive2 NeutralOffensive2Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralOffensive2;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x00046AFB File Offset: 0x00044CFB
		[JsonIgnore]
		public RuneCode.NeutralDefensive1 NeutralDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralDefensive1;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x00046B08 File Offset: 0x00044D08
		[JsonIgnore]
		public RuneCode.NeutralDefensive2 NeutralDefensive2Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralDefensive2;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x00046B15 File Offset: 0x00044D15
		[JsonIgnore]
		public RuneCode.NeutralHybrid1 NeutralHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralHybrid1;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x00046B22 File Offset: 0x00044D22
		[JsonIgnore]
		public RuneCode.NeutralHybrid2 NeutralHybrid2Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralHybrid2;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x00046B2F File Offset: 0x00044D2F
		[JsonIgnore]
		public RuneCode.NeutralUtility1 NeutralUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralUtility1;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00046B3C File Offset: 0x00044D3C
		[JsonIgnore]
		public RuneCode.NeutralUtility2 NeutralUtility2Variant
		{
			get
			{
				return this.Variant as RuneCode.NeutralUtility2;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00046B49 File Offset: 0x00044D49
		[JsonIgnore]
		public RuneCode.AquaticUtility1 AquaticUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.AquaticUtility1;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x00046B56 File Offset: 0x00044D56
		[JsonIgnore]
		public RuneCode.AquaticOffensive1 AquaticOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.AquaticOffensive1;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x00046B63 File Offset: 0x00044D63
		[JsonIgnore]
		public RuneCode.AquaticDefensive1 AquaticDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.AquaticDefensive1;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00046B70 File Offset: 0x00044D70
		[JsonIgnore]
		public RuneCode.AquaticHybrid1 AquaticHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.AquaticHybrid1;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x00046B7D File Offset: 0x00044D7D
		[JsonIgnore]
		public RuneCode.BeastOffensive1 BeastOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BeastOffensive1;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x00046B8A File Offset: 0x00044D8A
		[JsonIgnore]
		public RuneCode.BeastDefensive1 BeastDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BeastDefensive1;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x00046B97 File Offset: 0x00044D97
		[JsonIgnore]
		public RuneCode.BeastUtility1 BeastUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.BeastUtility1;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x00046BA4 File Offset: 0x00044DA4
		[JsonIgnore]
		public RuneCode.BeastHybrid1 BeastHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.BeastHybrid1;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x00046BB1 File Offset: 0x00044DB1
		[JsonIgnore]
		public RuneCode.PlantOffensive1 PlantOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.PlantOffensive1;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00046BBE File Offset: 0x00044DBE
		[JsonIgnore]
		public RuneCode.PlantDefensive1 PlantDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.PlantDefensive1;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x00046BCB File Offset: 0x00044DCB
		[JsonIgnore]
		public RuneCode.PlantHybrid1 PlantHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.PlantHybrid1;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x00046BD8 File Offset: 0x00044DD8
		[JsonIgnore]
		public RuneCode.PlantUtility1 PlantUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.PlantUtility1;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00046BE5 File Offset: 0x00044DE5
		[JsonIgnore]
		public RuneCode.BirdDefensive1 BirdDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BirdDefensive1;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x00046BF2 File Offset: 0x00044DF2
		[JsonIgnore]
		public RuneCode.BirdHybrid1 BirdHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.BirdHybrid1;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x00046BFF File Offset: 0x00044DFF
		[JsonIgnore]
		public RuneCode.BirdOffensive1 BirdOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BirdOffensive1;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x00046C0C File Offset: 0x00044E0C
		[JsonIgnore]
		public RuneCode.BirdUtility1 BirdUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.BirdUtility1;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x00046C19 File Offset: 0x00044E19
		[JsonIgnore]
		public RuneCode.BugOffensive1 BugOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BugOffensive1;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x00046C26 File Offset: 0x00044E26
		[JsonIgnore]
		public RuneCode.BugDefensive1 BugDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.BugDefensive1;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x00046C33 File Offset: 0x00044E33
		[JsonIgnore]
		public RuneCode.BugHybrid1 BugHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.BugHybrid1;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x00046C40 File Offset: 0x00044E40
		[JsonIgnore]
		public RuneCode.BugUtility1 BugUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.BugUtility1;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00046C4D File Offset: 0x00044E4D
		[JsonIgnore]
		public RuneCode.ReptileOffensive1 ReptileOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.ReptileOffensive1;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x00046C5A File Offset: 0x00044E5A
		[JsonIgnore]
		public RuneCode.ReptileDefensive1 ReptileDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.ReptileDefensive1;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00046C67 File Offset: 0x00044E67
		[JsonIgnore]
		public RuneCode.ReptileHybrid1 ReptileHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.ReptileHybrid1;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x00046C74 File Offset: 0x00044E74
		[JsonIgnore]
		public RuneCode.ReptileUtility1 ReptileUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.ReptileUtility1;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00046C81 File Offset: 0x00044E81
		[JsonIgnore]
		public RuneCode.MechOffensive1 MechOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.MechOffensive1;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x00046C8E File Offset: 0x00044E8E
		[JsonIgnore]
		public RuneCode.MechHybrid1 MechHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.MechHybrid1;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00046C9B File Offset: 0x00044E9B
		[JsonIgnore]
		public RuneCode.MechUtility1 MechUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.MechUtility1;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x00046CA8 File Offset: 0x00044EA8
		[JsonIgnore]
		public RuneCode.DawnOffensive1 DawnOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.DawnOffensive1;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00046CB5 File Offset: 0x00044EB5
		[JsonIgnore]
		public RuneCode.DawnDefensive1 DawnDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.DawnDefensive1;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x00046CC2 File Offset: 0x00044EC2
		[JsonIgnore]
		public RuneCode.DawnHybrid1 DawnHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.DawnHybrid1;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x00046CCF File Offset: 0x00044ECF
		[JsonIgnore]
		public RuneCode.DawnUtility1 DawnUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.DawnUtility1;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x00046CDC File Offset: 0x00044EDC
		[JsonIgnore]
		public RuneCode.DuskDefensive1 DuskDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.DuskDefensive1;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x00046CE9 File Offset: 0x00044EE9
		[JsonIgnore]
		public RuneCode.DuskHybrid1 DuskHybrid1Variant
		{
			get
			{
				return this.Variant as RuneCode.DuskHybrid1;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x00046CF6 File Offset: 0x00044EF6
		[JsonIgnore]
		public RuneCode.DuskOffensive1 DuskOffensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.DuskOffensive1;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x00046D03 File Offset: 0x00044F03
		[JsonIgnore]
		public RuneCode.DuskUtility1 DuskUtility1Variant
		{
			get
			{
				return this.Variant as RuneCode.DuskUtility1;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00046D10 File Offset: 0x00044F10
		[JsonIgnore]
		public RuneCode.MechDefensive1 MechDefensive1Variant
		{
			get
			{
				return this.Variant as RuneCode.MechDefensive1;
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00046D1D File Offset: 0x00044F1D
		public RuneCode(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x00046D28 File Offset: 0x00044F28
		public RuneCode(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new RuneCode.HpBoost(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new RuneCode.DamageBoost(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new RuneCode.NeutralOffensive1(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new RuneCode.NeutralOffensive2(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new RuneCode.NeutralDefensive1(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new RuneCode.NeutralDefensive2(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new RuneCode.NeutralHybrid1(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new RuneCode.NeutralHybrid2(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new RuneCode.NeutralUtility1(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new RuneCode.NeutralUtility2(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new RuneCode.AquaticUtility1(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new RuneCode.AquaticOffensive1(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new RuneCode.AquaticDefensive1(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new RuneCode.AquaticHybrid1(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new RuneCode.BeastOffensive1(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new RuneCode.BeastDefensive1(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new RuneCode.BeastUtility1(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new RuneCode.BeastHybrid1(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new RuneCode.PlantOffensive1(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new RuneCode.PlantDefensive1(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new RuneCode.PlantHybrid1(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new RuneCode.PlantUtility1(this.Path.GetNested(21U));
				return;
			case 22U:
				this.Variant = new RuneCode.BirdDefensive1(this.Path.GetNested(22U));
				return;
			case 23U:
				this.Variant = new RuneCode.BirdHybrid1(this.Path.GetNested(23U));
				return;
			case 24U:
				this.Variant = new RuneCode.BirdOffensive1(this.Path.GetNested(24U));
				return;
			case 25U:
				this.Variant = new RuneCode.BirdUtility1(this.Path.GetNested(25U));
				return;
			case 26U:
				this.Variant = new RuneCode.BugOffensive1(this.Path.GetNested(26U));
				return;
			case 27U:
				this.Variant = new RuneCode.BugDefensive1(this.Path.GetNested(27U));
				return;
			case 28U:
				this.Variant = new RuneCode.BugHybrid1(this.Path.GetNested(28U));
				return;
			case 29U:
				this.Variant = new RuneCode.BugUtility1(this.Path.GetNested(29U));
				return;
			case 30U:
				this.Variant = new RuneCode.ReptileOffensive1(this.Path.GetNested(30U));
				return;
			case 31U:
				this.Variant = new RuneCode.ReptileDefensive1(this.Path.GetNested(31U));
				return;
			case 32U:
				this.Variant = new RuneCode.ReptileHybrid1(this.Path.GetNested(32U));
				return;
			case 33U:
				this.Variant = new RuneCode.ReptileUtility1(this.Path.GetNested(33U));
				return;
			case 34U:
				this.Variant = new RuneCode.MechOffensive1(this.Path.GetNested(34U));
				return;
			case 35U:
				this.Variant = new RuneCode.MechHybrid1(this.Path.GetNested(35U));
				return;
			case 36U:
				this.Variant = new RuneCode.MechUtility1(this.Path.GetNested(36U));
				return;
			case 37U:
				this.Variant = new RuneCode.DawnOffensive1(this.Path.GetNested(37U));
				return;
			case 38U:
				this.Variant = new RuneCode.DawnDefensive1(this.Path.GetNested(38U));
				return;
			case 39U:
				this.Variant = new RuneCode.DawnHybrid1(this.Path.GetNested(39U));
				return;
			case 40U:
				this.Variant = new RuneCode.DawnUtility1(this.Path.GetNested(40U));
				return;
			case 41U:
				this.Variant = new RuneCode.DuskDefensive1(this.Path.GetNested(41U));
				return;
			case 42U:
				this.Variant = new RuneCode.DuskHybrid1(this.Path.GetNested(42U));
				return;
			case 43U:
				this.Variant = new RuneCode.DuskOffensive1(this.Path.GetNested(43U));
				return;
			case 44U:
				this.Variant = new RuneCode.DuskUtility1(this.Path.GetNested(44U));
				return;
			case 45U:
				this.Variant = new RuneCode.MechDefensive1(this.Path.GetNested(45U));
				return;
			default:
				this.Variant = new RuneCode.HpBoost(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000472A1 File Offset: 0x000454A1
		public static RuneCode NewHpBoost(Path path = null)
		{
			return new RuneCode(path, 0U);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000472AA File Offset: 0x000454AA
		public static RuneCode NewDamageBoost(Path path = null)
		{
			return new RuneCode(path, 1U);
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000472B3 File Offset: 0x000454B3
		public static RuneCode NewNeutralOffensive1(Path path = null)
		{
			return new RuneCode(path, 2U);
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000472BC File Offset: 0x000454BC
		public static RuneCode NewNeutralOffensive2(Path path = null)
		{
			return new RuneCode(path, 3U);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000472C5 File Offset: 0x000454C5
		public static RuneCode NewNeutralDefensive1(Path path = null)
		{
			return new RuneCode(path, 4U);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000472CE File Offset: 0x000454CE
		public static RuneCode NewNeutralDefensive2(Path path = null)
		{
			return new RuneCode(path, 5U);
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000472D7 File Offset: 0x000454D7
		public static RuneCode NewNeutralHybrid1(Path path = null)
		{
			return new RuneCode(path, 6U);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000472E0 File Offset: 0x000454E0
		public static RuneCode NewNeutralHybrid2(Path path = null)
		{
			return new RuneCode(path, 7U);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000472E9 File Offset: 0x000454E9
		public static RuneCode NewNeutralUtility1(Path path = null)
		{
			return new RuneCode(path, 8U);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000472F2 File Offset: 0x000454F2
		public static RuneCode NewNeutralUtility2(Path path = null)
		{
			return new RuneCode(path, 9U);
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000472FC File Offset: 0x000454FC
		public static RuneCode NewAquaticUtility1(Path path = null)
		{
			return new RuneCode(path, 10U);
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x00047306 File Offset: 0x00045506
		public static RuneCode NewAquaticOffensive1(Path path = null)
		{
			return new RuneCode(path, 11U);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x00047310 File Offset: 0x00045510
		public static RuneCode NewAquaticDefensive1(Path path = null)
		{
			return new RuneCode(path, 12U);
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0004731A File Offset: 0x0004551A
		public static RuneCode NewAquaticHybrid1(Path path = null)
		{
			return new RuneCode(path, 13U);
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x00047324 File Offset: 0x00045524
		public static RuneCode NewBeastOffensive1(Path path = null)
		{
			return new RuneCode(path, 14U);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0004732E File Offset: 0x0004552E
		public static RuneCode NewBeastDefensive1(Path path = null)
		{
			return new RuneCode(path, 15U);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x00047338 File Offset: 0x00045538
		public static RuneCode NewBeastUtility1(Path path = null)
		{
			return new RuneCode(path, 16U);
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00047342 File Offset: 0x00045542
		public static RuneCode NewBeastHybrid1(Path path = null)
		{
			return new RuneCode(path, 17U);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0004734C File Offset: 0x0004554C
		public static RuneCode NewPlantOffensive1(Path path = null)
		{
			return new RuneCode(path, 18U);
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x00047356 File Offset: 0x00045556
		public static RuneCode NewPlantDefensive1(Path path = null)
		{
			return new RuneCode(path, 19U);
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00047360 File Offset: 0x00045560
		public static RuneCode NewPlantHybrid1(Path path = null)
		{
			return new RuneCode(path, 20U);
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0004736A File Offset: 0x0004556A
		public static RuneCode NewPlantUtility1(Path path = null)
		{
			return new RuneCode(path, 21U);
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x00047374 File Offset: 0x00045574
		public static RuneCode NewBirdDefensive1(Path path = null)
		{
			return new RuneCode(path, 22U);
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0004737E File Offset: 0x0004557E
		public static RuneCode NewBirdHybrid1(Path path = null)
		{
			return new RuneCode(path, 23U);
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x00047388 File Offset: 0x00045588
		public static RuneCode NewBirdOffensive1(Path path = null)
		{
			return new RuneCode(path, 24U);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x00047392 File Offset: 0x00045592
		public static RuneCode NewBirdUtility1(Path path = null)
		{
			return new RuneCode(path, 25U);
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0004739C File Offset: 0x0004559C
		public static RuneCode NewBugOffensive1(Path path = null)
		{
			return new RuneCode(path, 26U);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000473A6 File Offset: 0x000455A6
		public static RuneCode NewBugDefensive1(Path path = null)
		{
			return new RuneCode(path, 27U);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000473B0 File Offset: 0x000455B0
		public static RuneCode NewBugHybrid1(Path path = null)
		{
			return new RuneCode(path, 28U);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x000473BA File Offset: 0x000455BA
		public static RuneCode NewBugUtility1(Path path = null)
		{
			return new RuneCode(path, 29U);
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000473C4 File Offset: 0x000455C4
		public static RuneCode NewReptileOffensive1(Path path = null)
		{
			return new RuneCode(path, 30U);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000473CE File Offset: 0x000455CE
		public static RuneCode NewReptileDefensive1(Path path = null)
		{
			return new RuneCode(path, 31U);
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000473D8 File Offset: 0x000455D8
		public static RuneCode NewReptileHybrid1(Path path = null)
		{
			return new RuneCode(path, 32U);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000473E2 File Offset: 0x000455E2
		public static RuneCode NewReptileUtility1(Path path = null)
		{
			return new RuneCode(path, 33U);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x000473EC File Offset: 0x000455EC
		public static RuneCode NewMechOffensive1(Path path = null)
		{
			return new RuneCode(path, 34U);
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x000473F6 File Offset: 0x000455F6
		public static RuneCode NewMechHybrid1(Path path = null)
		{
			return new RuneCode(path, 35U);
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00047400 File Offset: 0x00045600
		public static RuneCode NewMechUtility1(Path path = null)
		{
			return new RuneCode(path, 36U);
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0004740A File Offset: 0x0004560A
		public static RuneCode NewDawnOffensive1(Path path = null)
		{
			return new RuneCode(path, 37U);
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x00047414 File Offset: 0x00045614
		public static RuneCode NewDawnDefensive1(Path path = null)
		{
			return new RuneCode(path, 38U);
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x0004741E File Offset: 0x0004561E
		public static RuneCode NewDawnHybrid1(Path path = null)
		{
			return new RuneCode(path, 39U);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x00047428 File Offset: 0x00045628
		public static RuneCode NewDawnUtility1(Path path = null)
		{
			return new RuneCode(path, 40U);
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x00047432 File Offset: 0x00045632
		public static RuneCode NewDuskDefensive1(Path path = null)
		{
			return new RuneCode(path, 41U);
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0004743C File Offset: 0x0004563C
		public static RuneCode NewDuskHybrid1(Path path = null)
		{
			return new RuneCode(path, 42U);
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x00047446 File Offset: 0x00045646
		public static RuneCode NewDuskOffensive1(Path path = null)
		{
			return new RuneCode(path, 43U);
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x00047450 File Offset: 0x00045650
		public static RuneCode NewDuskUtility1(Path path = null)
		{
			return new RuneCode(path, 44U);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0004745A File Offset: 0x0004565A
		public static RuneCode NewMechDefensive1(Path path = null)
		{
			return new RuneCode(path, 45U);
		}

		// Token: 0x140001DD RID: 477
		// (add) Token: 0x06001E6F RID: 7791 RVA: 0x00047464 File Offset: 0x00045664
		// (remove) Token: 0x06001E70 RID: 7792 RVA: 0x00047498 File Offset: 0x00045698
		public static event EventHandler<VariantUpdateEventArgs<RuneCode>> OnUpdate;

		// Token: 0x06001E71 RID: 7793 RVA: 0x000474CB File Offset: 0x000456CB
		public static void ClearUpdateHandlers()
		{
			RuneCode.OnUpdate = null;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000474D3 File Offset: 0x000456D3
		public static RuneCode Deserialize(IReader reader, Path path = null)
		{
			RuneCode runeCode = new RuneCode(path);
			runeCode.Replace(reader, false);
			return runeCode;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000474E4 File Offset: 0x000456E4
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
				return new WireType?(WireType.Sized);
			case 15U:
				return new WireType?(WireType.Sized);
			case 16U:
				return new WireType?(WireType.Sized);
			case 17U:
				return new WireType?(WireType.Sized);
			case 18U:
				return new WireType?(WireType.Sized);
			case 19U:
				return new WireType?(WireType.Sized);
			case 20U:
				return new WireType?(WireType.Sized);
			case 21U:
				return new WireType?(WireType.Sized);
			case 22U:
				return new WireType?(WireType.Sized);
			case 23U:
				return new WireType?(WireType.Sized);
			case 24U:
				return new WireType?(WireType.Sized);
			case 25U:
				return new WireType?(WireType.Sized);
			case 26U:
				return new WireType?(WireType.Sized);
			case 27U:
				return new WireType?(WireType.Sized);
			case 28U:
				return new WireType?(WireType.Sized);
			case 29U:
				return new WireType?(WireType.Sized);
			case 30U:
				return new WireType?(WireType.Sized);
			case 31U:
				return new WireType?(WireType.Sized);
			case 32U:
				return new WireType?(WireType.Sized);
			case 33U:
				return new WireType?(WireType.Sized);
			case 34U:
				return new WireType?(WireType.Sized);
			case 35U:
				return new WireType?(WireType.Sized);
			case 36U:
				return new WireType?(WireType.Sized);
			case 37U:
				return new WireType?(WireType.Sized);
			case 38U:
				return new WireType?(WireType.Sized);
			case 39U:
				return new WireType?(WireType.Sized);
			case 40U:
				return new WireType?(WireType.Sized);
			case 41U:
				return new WireType?(WireType.Sized);
			case 42U:
				return new WireType?(WireType.Sized);
			case 43U:
				return new WireType?(WireType.Sized);
			case 44U:
				return new WireType?(WireType.Sized);
			case 45U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000476FF File Offset: 0x000458FF
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00047714 File Offset: 0x00045914
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, RuneCode.HpBoost.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, RuneCode.DamageBoost.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, RuneCode.NeutralOffensive1.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, RuneCode.NeutralOffensive2.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, RuneCode.NeutralDefensive1.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, RuneCode.NeutralDefensive2.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, RuneCode.NeutralHybrid1.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, RuneCode.NeutralHybrid2.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, RuneCode.NeutralUtility1.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, RuneCode.NeutralUtility2.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, RuneCode.AquaticUtility1.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, RuneCode.AquaticOffensive1.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, RuneCode.AquaticDefensive1.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, RuneCode.AquaticHybrid1.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, RuneCode.BeastOffensive1.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, RuneCode.BeastDefensive1.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, RuneCode.BeastUtility1.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, RuneCode.BeastHybrid1.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, RuneCode.PlantOffensive1.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, RuneCode.PlantDefensive1.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, RuneCode.PlantHybrid1.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, RuneCode.PlantUtility1.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			case 22U:
				this.UpdateAndNotify(22U, RuneCode.BirdDefensive1.Deserialize(reader, this.Path.GetNested(22U)), shouldNotify);
				return;
			case 23U:
				this.UpdateAndNotify(23U, RuneCode.BirdHybrid1.Deserialize(reader, this.Path.GetNested(23U)), shouldNotify);
				return;
			case 24U:
				this.UpdateAndNotify(24U, RuneCode.BirdOffensive1.Deserialize(reader, this.Path.GetNested(24U)), shouldNotify);
				return;
			case 25U:
				this.UpdateAndNotify(25U, RuneCode.BirdUtility1.Deserialize(reader, this.Path.GetNested(25U)), shouldNotify);
				return;
			case 26U:
				this.UpdateAndNotify(26U, RuneCode.BugOffensive1.Deserialize(reader, this.Path.GetNested(26U)), shouldNotify);
				return;
			case 27U:
				this.UpdateAndNotify(27U, RuneCode.BugDefensive1.Deserialize(reader, this.Path.GetNested(27U)), shouldNotify);
				return;
			case 28U:
				this.UpdateAndNotify(28U, RuneCode.BugHybrid1.Deserialize(reader, this.Path.GetNested(28U)), shouldNotify);
				return;
			case 29U:
				this.UpdateAndNotify(29U, RuneCode.BugUtility1.Deserialize(reader, this.Path.GetNested(29U)), shouldNotify);
				return;
			case 30U:
				this.UpdateAndNotify(30U, RuneCode.ReptileOffensive1.Deserialize(reader, this.Path.GetNested(30U)), shouldNotify);
				return;
			case 31U:
				this.UpdateAndNotify(31U, RuneCode.ReptileDefensive1.Deserialize(reader, this.Path.GetNested(31U)), shouldNotify);
				return;
			case 32U:
				this.UpdateAndNotify(32U, RuneCode.ReptileHybrid1.Deserialize(reader, this.Path.GetNested(32U)), shouldNotify);
				return;
			case 33U:
				this.UpdateAndNotify(33U, RuneCode.ReptileUtility1.Deserialize(reader, this.Path.GetNested(33U)), shouldNotify);
				return;
			case 34U:
				this.UpdateAndNotify(34U, RuneCode.MechOffensive1.Deserialize(reader, this.Path.GetNested(34U)), shouldNotify);
				return;
			case 35U:
				this.UpdateAndNotify(35U, RuneCode.MechHybrid1.Deserialize(reader, this.Path.GetNested(35U)), shouldNotify);
				return;
			case 36U:
				this.UpdateAndNotify(36U, RuneCode.MechUtility1.Deserialize(reader, this.Path.GetNested(36U)), shouldNotify);
				return;
			case 37U:
				this.UpdateAndNotify(37U, RuneCode.DawnOffensive1.Deserialize(reader, this.Path.GetNested(37U)), shouldNotify);
				return;
			case 38U:
				this.UpdateAndNotify(38U, RuneCode.DawnDefensive1.Deserialize(reader, this.Path.GetNested(38U)), shouldNotify);
				return;
			case 39U:
				this.UpdateAndNotify(39U, RuneCode.DawnHybrid1.Deserialize(reader, this.Path.GetNested(39U)), shouldNotify);
				return;
			case 40U:
				this.UpdateAndNotify(40U, RuneCode.DawnUtility1.Deserialize(reader, this.Path.GetNested(40U)), shouldNotify);
				return;
			case 41U:
				this.UpdateAndNotify(41U, RuneCode.DuskDefensive1.Deserialize(reader, this.Path.GetNested(41U)), shouldNotify);
				return;
			case 42U:
				this.UpdateAndNotify(42U, RuneCode.DuskHybrid1.Deserialize(reader, this.Path.GetNested(42U)), shouldNotify);
				return;
			case 43U:
				this.UpdateAndNotify(43U, RuneCode.DuskOffensive1.Deserialize(reader, this.Path.GetNested(43U)), shouldNotify);
				return;
			case 44U:
				this.UpdateAndNotify(44U, RuneCode.DuskUtility1.Deserialize(reader, this.Path.GetNested(44U)), shouldNotify);
				return;
			case 45U:
				this.UpdateAndNotify(45U, RuneCode.MechDefensive1.Deserialize(reader, this.Path.GetNested(45U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x00047D3C File Offset: 0x00045F3C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<RuneCode> e = new VariantUpdateEventArgs<RuneCode>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<RuneCode>> onUpdate = RuneCode.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000CAC RID: 3244
		public const string HpBoost_Str = "HpBoost";

		// Token: 0x04000CAD RID: 3245
		public const string DamageBoost_Str = "DamageBoost";

		// Token: 0x04000CAE RID: 3246
		public const string NeutralOffensive1_Str = "NeutralOffensive1";

		// Token: 0x04000CAF RID: 3247
		public const string NeutralOffensive2_Str = "NeutralOffensive2";

		// Token: 0x04000CB0 RID: 3248
		public const string NeutralDefensive1_Str = "NeutralDefensive1";

		// Token: 0x04000CB1 RID: 3249
		public const string NeutralDefensive2_Str = "NeutralDefensive2";

		// Token: 0x04000CB2 RID: 3250
		public const string NeutralHybrid1_Str = "NeutralHybrid1";

		// Token: 0x04000CB3 RID: 3251
		public const string NeutralHybrid2_Str = "NeutralHybrid2";

		// Token: 0x04000CB4 RID: 3252
		public const string NeutralUtility1_Str = "NeutralUtility1";

		// Token: 0x04000CB5 RID: 3253
		public const string NeutralUtility2_Str = "NeutralUtility2";

		// Token: 0x04000CB6 RID: 3254
		public const string AquaticUtility1_Str = "AquaticUtility1";

		// Token: 0x04000CB7 RID: 3255
		public const string AquaticOffensive1_Str = "AquaticOffensive1";

		// Token: 0x04000CB8 RID: 3256
		public const string AquaticDefensive1_Str = "AquaticDefensive1";

		// Token: 0x04000CB9 RID: 3257
		public const string AquaticHybrid1_Str = "AquaticHybrid1";

		// Token: 0x04000CBA RID: 3258
		public const string BeastOffensive1_Str = "BeastOffensive1";

		// Token: 0x04000CBB RID: 3259
		public const string BeastDefensive1_Str = "BeastDefensive1";

		// Token: 0x04000CBC RID: 3260
		public const string BeastUtility1_Str = "BeastUtility1";

		// Token: 0x04000CBD RID: 3261
		public const string BeastHybrid1_Str = "BeastHybrid1";

		// Token: 0x04000CBE RID: 3262
		public const string PlantOffensive1_Str = "PlantOffensive1";

		// Token: 0x04000CBF RID: 3263
		public const string PlantDefensive1_Str = "PlantDefensive1";

		// Token: 0x04000CC0 RID: 3264
		public const string PlantHybrid1_Str = "PlantHybrid1";

		// Token: 0x04000CC1 RID: 3265
		public const string PlantUtility1_Str = "PlantUtility1";

		// Token: 0x04000CC2 RID: 3266
		public const string BirdDefensive1_Str = "BirdDefensive1";

		// Token: 0x04000CC3 RID: 3267
		public const string BirdHybrid1_Str = "BirdHybrid1";

		// Token: 0x04000CC4 RID: 3268
		public const string BirdOffensive1_Str = "BirdOffensive1";

		// Token: 0x04000CC5 RID: 3269
		public const string BirdUtility1_Str = "BirdUtility1";

		// Token: 0x04000CC6 RID: 3270
		public const string BugOffensive1_Str = "BugOffensive1";

		// Token: 0x04000CC7 RID: 3271
		public const string BugDefensive1_Str = "BugDefensive1";

		// Token: 0x04000CC8 RID: 3272
		public const string BugHybrid1_Str = "BugHybrid1";

		// Token: 0x04000CC9 RID: 3273
		public const string BugUtility1_Str = "BugUtility1";

		// Token: 0x04000CCA RID: 3274
		public const string ReptileOffensive1_Str = "ReptileOffensive1";

		// Token: 0x04000CCB RID: 3275
		public const string ReptileDefensive1_Str = "ReptileDefensive1";

		// Token: 0x04000CCC RID: 3276
		public const string ReptileHybrid1_Str = "ReptileHybrid1";

		// Token: 0x04000CCD RID: 3277
		public const string ReptileUtility1_Str = "ReptileUtility1";

		// Token: 0x04000CCE RID: 3278
		public const string MechOffensive1_Str = "MechOffensive1";

		// Token: 0x04000CCF RID: 3279
		public const string MechHybrid1_Str = "MechHybrid1";

		// Token: 0x04000CD0 RID: 3280
		public const string MechUtility1_Str = "MechUtility1";

		// Token: 0x04000CD1 RID: 3281
		public const string DawnOffensive1_Str = "DawnOffensive1";

		// Token: 0x04000CD2 RID: 3282
		public const string DawnDefensive1_Str = "DawnDefensive1";

		// Token: 0x04000CD3 RID: 3283
		public const string DawnHybrid1_Str = "DawnHybrid1";

		// Token: 0x04000CD4 RID: 3284
		public const string DawnUtility1_Str = "DawnUtility1";

		// Token: 0x04000CD5 RID: 3285
		public const string DuskDefensive1_Str = "DuskDefensive1";

		// Token: 0x04000CD6 RID: 3286
		public const string DuskHybrid1_Str = "DuskHybrid1";

		// Token: 0x04000CD7 RID: 3287
		public const string DuskOffensive1_Str = "DuskOffensive1";

		// Token: 0x04000CD8 RID: 3288
		public const string DuskUtility1_Str = "DuskUtility1";

		// Token: 0x04000CD9 RID: 3289
		public const string MechDefensive1_Str = "MechDefensive1";

		// Token: 0x04000CDA RID: 3290
		public const uint HpBoostTag = 0U;

		// Token: 0x04000CDB RID: 3291
		public const uint DamageBoostTag = 1U;

		// Token: 0x04000CDC RID: 3292
		public const uint NeutralOffensive1Tag = 2U;

		// Token: 0x04000CDD RID: 3293
		public const uint NeutralOffensive2Tag = 3U;

		// Token: 0x04000CDE RID: 3294
		public const uint NeutralDefensive1Tag = 4U;

		// Token: 0x04000CDF RID: 3295
		public const uint NeutralDefensive2Tag = 5U;

		// Token: 0x04000CE0 RID: 3296
		public const uint NeutralHybrid1Tag = 6U;

		// Token: 0x04000CE1 RID: 3297
		public const uint NeutralHybrid2Tag = 7U;

		// Token: 0x04000CE2 RID: 3298
		public const uint NeutralUtility1Tag = 8U;

		// Token: 0x04000CE3 RID: 3299
		public const uint NeutralUtility2Tag = 9U;

		// Token: 0x04000CE4 RID: 3300
		public const uint AquaticUtility1Tag = 10U;

		// Token: 0x04000CE5 RID: 3301
		public const uint AquaticOffensive1Tag = 11U;

		// Token: 0x04000CE6 RID: 3302
		public const uint AquaticDefensive1Tag = 12U;

		// Token: 0x04000CE7 RID: 3303
		public const uint AquaticHybrid1Tag = 13U;

		// Token: 0x04000CE8 RID: 3304
		public const uint BeastOffensive1Tag = 14U;

		// Token: 0x04000CE9 RID: 3305
		public const uint BeastDefensive1Tag = 15U;

		// Token: 0x04000CEA RID: 3306
		public const uint BeastUtility1Tag = 16U;

		// Token: 0x04000CEB RID: 3307
		public const uint BeastHybrid1Tag = 17U;

		// Token: 0x04000CEC RID: 3308
		public const uint PlantOffensive1Tag = 18U;

		// Token: 0x04000CED RID: 3309
		public const uint PlantDefensive1Tag = 19U;

		// Token: 0x04000CEE RID: 3310
		public const uint PlantHybrid1Tag = 20U;

		// Token: 0x04000CEF RID: 3311
		public const uint PlantUtility1Tag = 21U;

		// Token: 0x04000CF0 RID: 3312
		public const uint BirdDefensive1Tag = 22U;

		// Token: 0x04000CF1 RID: 3313
		public const uint BirdHybrid1Tag = 23U;

		// Token: 0x04000CF2 RID: 3314
		public const uint BirdOffensive1Tag = 24U;

		// Token: 0x04000CF3 RID: 3315
		public const uint BirdUtility1Tag = 25U;

		// Token: 0x04000CF4 RID: 3316
		public const uint BugOffensive1Tag = 26U;

		// Token: 0x04000CF5 RID: 3317
		public const uint BugDefensive1Tag = 27U;

		// Token: 0x04000CF6 RID: 3318
		public const uint BugHybrid1Tag = 28U;

		// Token: 0x04000CF7 RID: 3319
		public const uint BugUtility1Tag = 29U;

		// Token: 0x04000CF8 RID: 3320
		public const uint ReptileOffensive1Tag = 30U;

		// Token: 0x04000CF9 RID: 3321
		public const uint ReptileDefensive1Tag = 31U;

		// Token: 0x04000CFA RID: 3322
		public const uint ReptileHybrid1Tag = 32U;

		// Token: 0x04000CFB RID: 3323
		public const uint ReptileUtility1Tag = 33U;

		// Token: 0x04000CFC RID: 3324
		public const uint MechOffensive1Tag = 34U;

		// Token: 0x04000CFD RID: 3325
		public const uint MechHybrid1Tag = 35U;

		// Token: 0x04000CFE RID: 3326
		public const uint MechUtility1Tag = 36U;

		// Token: 0x04000CFF RID: 3327
		public const uint DawnOffensive1Tag = 37U;

		// Token: 0x04000D00 RID: 3328
		public const uint DawnDefensive1Tag = 38U;

		// Token: 0x04000D01 RID: 3329
		public const uint DawnHybrid1Tag = 39U;

		// Token: 0x04000D02 RID: 3330
		public const uint DawnUtility1Tag = 40U;

		// Token: 0x04000D03 RID: 3331
		public const uint DuskDefensive1Tag = 41U;

		// Token: 0x04000D04 RID: 3332
		public const uint DuskHybrid1Tag = 42U;

		// Token: 0x04000D05 RID: 3333
		public const uint DuskOffensive1Tag = 43U;

		// Token: 0x04000D06 RID: 3334
		public const uint DuskUtility1Tag = 44U;

		// Token: 0x04000D07 RID: 3335
		public const uint MechDefensive1Tag = 45U;

		// Token: 0x020002AA RID: 682
		public sealed class HpBoost : IState
		{
			// Token: 0x170007C0 RID: 1984
			// (get) Token: 0x06001E7A RID: 7802 RVA: 0x00047D81 File Offset: 0x00045F81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001E7B RID: 7803 RVA: 0x00047D89 File Offset: 0x00045F89
			internal HpBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001E7C RID: 7804 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001E7D RID: 7805 RVA: 0x00047DA1 File Offset: 0x00045FA1
			internal static RuneCode.HpBoost Deserialize(IReader reader, Path path = null)
			{
				RuneCode.HpBoost hpBoost = new RuneCode.HpBoost(path);
				hpBoost.Replace(reader, false);
				return hpBoost;
			}

			// Token: 0x06001E7E RID: 7806 RVA: 0x00047DB4 File Offset: 0x00045FB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001E7F RID: 7807 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001E80 RID: 7808 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001E81 RID: 7809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E82 RID: 7810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E83 RID: 7811 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E84 RID: 7812 RVA: 0x00047DCC File Offset: 0x00045FCC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.HpBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.HpBoost> e = new FieldUpdateEventArgs<TValue, RuneCode.HpBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002AB RID: 683
		public sealed class DamageBoost : IState
		{
			// Token: 0x170007C1 RID: 1985
			// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00047DF5 File Offset: 0x00045FF5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001E86 RID: 7814 RVA: 0x00047DFD File Offset: 0x00045FFD
			internal DamageBoost(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001E87 RID: 7815 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001E88 RID: 7816 RVA: 0x00047E15 File Offset: 0x00046015
			internal static RuneCode.DamageBoost Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DamageBoost damageBoost = new RuneCode.DamageBoost(path);
				damageBoost.Replace(reader, false);
				return damageBoost;
			}

			// Token: 0x06001E89 RID: 7817 RVA: 0x00047E28 File Offset: 0x00046028
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001E8A RID: 7818 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001E8B RID: 7819 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001E8C RID: 7820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E8D RID: 7821 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E8E RID: 7822 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E8F RID: 7823 RVA: 0x00047E40 File Offset: 0x00046040
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DamageBoost>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DamageBoost> e = new FieldUpdateEventArgs<TValue, RuneCode.DamageBoost>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002AC RID: 684
		public sealed class NeutralOffensive1 : IState
		{
			// Token: 0x170007C2 RID: 1986
			// (get) Token: 0x06001E90 RID: 7824 RVA: 0x00047E69 File Offset: 0x00046069
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001E91 RID: 7825 RVA: 0x00047E71 File Offset: 0x00046071
			internal NeutralOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001E92 RID: 7826 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001E93 RID: 7827 RVA: 0x00047E89 File Offset: 0x00046089
			internal static RuneCode.NeutralOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralOffensive1 neutralOffensive = new RuneCode.NeutralOffensive1(path);
				neutralOffensive.Replace(reader, false);
				return neutralOffensive;
			}

			// Token: 0x06001E94 RID: 7828 RVA: 0x00047E9C File Offset: 0x0004609C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001E95 RID: 7829 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001E96 RID: 7830 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001E97 RID: 7831 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E98 RID: 7832 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E99 RID: 7833 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001E9A RID: 7834 RVA: 0x00047EB4 File Offset: 0x000460B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002AD RID: 685
		public sealed class NeutralOffensive2 : IState
		{
			// Token: 0x170007C3 RID: 1987
			// (get) Token: 0x06001E9B RID: 7835 RVA: 0x00047EDD File Offset: 0x000460DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001E9C RID: 7836 RVA: 0x00047EE5 File Offset: 0x000460E5
			internal NeutralOffensive2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001E9D RID: 7837 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001E9E RID: 7838 RVA: 0x00047EFD File Offset: 0x000460FD
			internal static RuneCode.NeutralOffensive2 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralOffensive2 neutralOffensive = new RuneCode.NeutralOffensive2(path);
				neutralOffensive.Replace(reader, false);
				return neutralOffensive;
			}

			// Token: 0x06001E9F RID: 7839 RVA: 0x00047F10 File Offset: 0x00046110
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EA0 RID: 7840 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EA1 RID: 7841 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EA2 RID: 7842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EA3 RID: 7843 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EA4 RID: 7844 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EA5 RID: 7845 RVA: 0x00047F28 File Offset: 0x00046128
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive2> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralOffensive2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002AE RID: 686
		public sealed class NeutralDefensive1 : IState
		{
			// Token: 0x170007C4 RID: 1988
			// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x00047F51 File Offset: 0x00046151
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EA7 RID: 7847 RVA: 0x00047F59 File Offset: 0x00046159
			internal NeutralDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EA8 RID: 7848 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EA9 RID: 7849 RVA: 0x00047F71 File Offset: 0x00046171
			internal static RuneCode.NeutralDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralDefensive1 neutralDefensive = new RuneCode.NeutralDefensive1(path);
				neutralDefensive.Replace(reader, false);
				return neutralDefensive;
			}

			// Token: 0x06001EAA RID: 7850 RVA: 0x00047F84 File Offset: 0x00046184
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EAB RID: 7851 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EAC RID: 7852 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EAD RID: 7853 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EAE RID: 7854 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EAF RID: 7855 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EB0 RID: 7856 RVA: 0x00047F9C File Offset: 0x0004619C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002AF RID: 687
		public sealed class NeutralDefensive2 : IState
		{
			// Token: 0x170007C5 RID: 1989
			// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x00047FC5 File Offset: 0x000461C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EB2 RID: 7858 RVA: 0x00047FCD File Offset: 0x000461CD
			internal NeutralDefensive2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EB3 RID: 7859 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EB4 RID: 7860 RVA: 0x00047FE5 File Offset: 0x000461E5
			internal static RuneCode.NeutralDefensive2 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralDefensive2 neutralDefensive = new RuneCode.NeutralDefensive2(path);
				neutralDefensive.Replace(reader, false);
				return neutralDefensive;
			}

			// Token: 0x06001EB5 RID: 7861 RVA: 0x00047FF8 File Offset: 0x000461F8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EB6 RID: 7862 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EB7 RID: 7863 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EB8 RID: 7864 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EB9 RID: 7865 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EBA RID: 7866 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EBB RID: 7867 RVA: 0x00048010 File Offset: 0x00046210
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive2> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralDefensive2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B0 RID: 688
		public sealed class NeutralHybrid1 : IState
		{
			// Token: 0x170007C6 RID: 1990
			// (get) Token: 0x06001EBC RID: 7868 RVA: 0x00048039 File Offset: 0x00046239
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EBD RID: 7869 RVA: 0x00048041 File Offset: 0x00046241
			internal NeutralHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EBE RID: 7870 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EBF RID: 7871 RVA: 0x00048059 File Offset: 0x00046259
			internal static RuneCode.NeutralHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralHybrid1 neutralHybrid = new RuneCode.NeutralHybrid1(path);
				neutralHybrid.Replace(reader, false);
				return neutralHybrid;
			}

			// Token: 0x06001EC0 RID: 7872 RVA: 0x0004806C File Offset: 0x0004626C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EC1 RID: 7873 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EC2 RID: 7874 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EC3 RID: 7875 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EC4 RID: 7876 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EC5 RID: 7877 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EC6 RID: 7878 RVA: 0x00048084 File Offset: 0x00046284
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B1 RID: 689
		public sealed class NeutralHybrid2 : IState
		{
			// Token: 0x170007C7 RID: 1991
			// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x000480AD File Offset: 0x000462AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EC8 RID: 7880 RVA: 0x000480B5 File Offset: 0x000462B5
			internal NeutralHybrid2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EC9 RID: 7881 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001ECA RID: 7882 RVA: 0x000480CD File Offset: 0x000462CD
			internal static RuneCode.NeutralHybrid2 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralHybrid2 neutralHybrid = new RuneCode.NeutralHybrid2(path);
				neutralHybrid.Replace(reader, false);
				return neutralHybrid;
			}

			// Token: 0x06001ECB RID: 7883 RVA: 0x000480E0 File Offset: 0x000462E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001ECC RID: 7884 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001ECD RID: 7885 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001ECE RID: 7886 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ECF RID: 7887 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ED0 RID: 7888 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ED1 RID: 7889 RVA: 0x000480F8 File Offset: 0x000462F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid2> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralHybrid2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B2 RID: 690
		public sealed class NeutralUtility1 : IState
		{
			// Token: 0x170007C8 RID: 1992
			// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x00048121 File Offset: 0x00046321
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001ED3 RID: 7891 RVA: 0x00048129 File Offset: 0x00046329
			internal NeutralUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001ED4 RID: 7892 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001ED5 RID: 7893 RVA: 0x00048141 File Offset: 0x00046341
			internal static RuneCode.NeutralUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralUtility1 neutralUtility = new RuneCode.NeutralUtility1(path);
				neutralUtility.Replace(reader, false);
				return neutralUtility;
			}

			// Token: 0x06001ED6 RID: 7894 RVA: 0x00048154 File Offset: 0x00046354
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001ED7 RID: 7895 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001ED8 RID: 7896 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001ED9 RID: 7897 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EDA RID: 7898 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EDB RID: 7899 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EDC RID: 7900 RVA: 0x0004816C File Offset: 0x0004636C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B3 RID: 691
		public sealed class NeutralUtility2 : IState
		{
			// Token: 0x170007C9 RID: 1993
			// (get) Token: 0x06001EDD RID: 7901 RVA: 0x00048195 File Offset: 0x00046395
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EDE RID: 7902 RVA: 0x0004819D File Offset: 0x0004639D
			internal NeutralUtility2(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EDF RID: 7903 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EE0 RID: 7904 RVA: 0x000481B5 File Offset: 0x000463B5
			internal static RuneCode.NeutralUtility2 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.NeutralUtility2 neutralUtility = new RuneCode.NeutralUtility2(path);
				neutralUtility.Replace(reader, false);
				return neutralUtility;
			}

			// Token: 0x06001EE1 RID: 7905 RVA: 0x000481C8 File Offset: 0x000463C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EE2 RID: 7906 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EE3 RID: 7907 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EE4 RID: 7908 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE5 RID: 7909 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE6 RID: 7910 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EE7 RID: 7911 RVA: 0x000481E0 File Offset: 0x000463E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility2>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility2> e = new FieldUpdateEventArgs<TValue, RuneCode.NeutralUtility2>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B4 RID: 692
		public sealed class AquaticUtility1 : IState
		{
			// Token: 0x170007CA RID: 1994
			// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x00048209 File Offset: 0x00046409
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EE9 RID: 7913 RVA: 0x00048211 File Offset: 0x00046411
			internal AquaticUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EEA RID: 7914 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EEB RID: 7915 RVA: 0x00048229 File Offset: 0x00046429
			internal static RuneCode.AquaticUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.AquaticUtility1 aquaticUtility = new RuneCode.AquaticUtility1(path);
				aquaticUtility.Replace(reader, false);
				return aquaticUtility;
			}

			// Token: 0x06001EEC RID: 7916 RVA: 0x0004823C File Offset: 0x0004643C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EED RID: 7917 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EEE RID: 7918 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EEF RID: 7919 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EF0 RID: 7920 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EF1 RID: 7921 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EF2 RID: 7922 RVA: 0x00048254 File Offset: 0x00046454
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.AquaticUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.AquaticUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.AquaticUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B5 RID: 693
		public sealed class AquaticOffensive1 : IState
		{
			// Token: 0x170007CB RID: 1995
			// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x0004827D File Offset: 0x0004647D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EF4 RID: 7924 RVA: 0x00048285 File Offset: 0x00046485
			internal AquaticOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001EF5 RID: 7925 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001EF6 RID: 7926 RVA: 0x0004829D File Offset: 0x0004649D
			internal static RuneCode.AquaticOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.AquaticOffensive1 aquaticOffensive = new RuneCode.AquaticOffensive1(path);
				aquaticOffensive.Replace(reader, false);
				return aquaticOffensive;
			}

			// Token: 0x06001EF7 RID: 7927 RVA: 0x000482B0 File Offset: 0x000464B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001EF8 RID: 7928 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001EF9 RID: 7929 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001EFA RID: 7930 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EFB RID: 7931 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EFC RID: 7932 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001EFD RID: 7933 RVA: 0x000482C8 File Offset: 0x000464C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.AquaticOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.AquaticOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.AquaticOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B6 RID: 694
		public sealed class AquaticDefensive1 : IState
		{
			// Token: 0x170007CC RID: 1996
			// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000482F1 File Offset: 0x000464F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001EFF RID: 7935 RVA: 0x000482F9 File Offset: 0x000464F9
			internal AquaticDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F00 RID: 7936 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F01 RID: 7937 RVA: 0x00048311 File Offset: 0x00046511
			internal static RuneCode.AquaticDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.AquaticDefensive1 aquaticDefensive = new RuneCode.AquaticDefensive1(path);
				aquaticDefensive.Replace(reader, false);
				return aquaticDefensive;
			}

			// Token: 0x06001F02 RID: 7938 RVA: 0x00048324 File Offset: 0x00046524
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F03 RID: 7939 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F04 RID: 7940 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F05 RID: 7941 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F06 RID: 7942 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F07 RID: 7943 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F08 RID: 7944 RVA: 0x0004833C File Offset: 0x0004653C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.AquaticDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.AquaticDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.AquaticDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B7 RID: 695
		public sealed class AquaticHybrid1 : IState
		{
			// Token: 0x170007CD RID: 1997
			// (get) Token: 0x06001F09 RID: 7945 RVA: 0x00048365 File Offset: 0x00046565
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F0A RID: 7946 RVA: 0x0004836D File Offset: 0x0004656D
			internal AquaticHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F0B RID: 7947 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F0C RID: 7948 RVA: 0x00048385 File Offset: 0x00046585
			internal static RuneCode.AquaticHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.AquaticHybrid1 aquaticHybrid = new RuneCode.AquaticHybrid1(path);
				aquaticHybrid.Replace(reader, false);
				return aquaticHybrid;
			}

			// Token: 0x06001F0D RID: 7949 RVA: 0x00048398 File Offset: 0x00046598
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F0E RID: 7950 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F0F RID: 7951 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F10 RID: 7952 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F11 RID: 7953 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F12 RID: 7954 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F13 RID: 7955 RVA: 0x000483B0 File Offset: 0x000465B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.AquaticHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.AquaticHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.AquaticHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B8 RID: 696
		public sealed class BeastOffensive1 : IState
		{
			// Token: 0x170007CE RID: 1998
			// (get) Token: 0x06001F14 RID: 7956 RVA: 0x000483D9 File Offset: 0x000465D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F15 RID: 7957 RVA: 0x000483E1 File Offset: 0x000465E1
			internal BeastOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F16 RID: 7958 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F17 RID: 7959 RVA: 0x000483F9 File Offset: 0x000465F9
			internal static RuneCode.BeastOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BeastOffensive1 beastOffensive = new RuneCode.BeastOffensive1(path);
				beastOffensive.Replace(reader, false);
				return beastOffensive;
			}

			// Token: 0x06001F18 RID: 7960 RVA: 0x0004840C File Offset: 0x0004660C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F19 RID: 7961 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F1A RID: 7962 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F1B RID: 7963 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F1C RID: 7964 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F1D RID: 7965 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F1E RID: 7966 RVA: 0x00048424 File Offset: 0x00046624
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BeastOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BeastOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BeastOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002B9 RID: 697
		public sealed class BeastDefensive1 : IState
		{
			// Token: 0x170007CF RID: 1999
			// (get) Token: 0x06001F1F RID: 7967 RVA: 0x0004844D File Offset: 0x0004664D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F20 RID: 7968 RVA: 0x00048455 File Offset: 0x00046655
			internal BeastDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F21 RID: 7969 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F22 RID: 7970 RVA: 0x0004846D File Offset: 0x0004666D
			internal static RuneCode.BeastDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BeastDefensive1 beastDefensive = new RuneCode.BeastDefensive1(path);
				beastDefensive.Replace(reader, false);
				return beastDefensive;
			}

			// Token: 0x06001F23 RID: 7971 RVA: 0x00048480 File Offset: 0x00046680
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F24 RID: 7972 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F25 RID: 7973 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F26 RID: 7974 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F27 RID: 7975 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F28 RID: 7976 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F29 RID: 7977 RVA: 0x00048498 File Offset: 0x00046698
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BeastDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BeastDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BeastDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BA RID: 698
		public sealed class BeastUtility1 : IState
		{
			// Token: 0x170007D0 RID: 2000
			// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000484C1 File Offset: 0x000466C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F2B RID: 7979 RVA: 0x000484C9 File Offset: 0x000466C9
			internal BeastUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F2C RID: 7980 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F2D RID: 7981 RVA: 0x000484E1 File Offset: 0x000466E1
			internal static RuneCode.BeastUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BeastUtility1 beastUtility = new RuneCode.BeastUtility1(path);
				beastUtility.Replace(reader, false);
				return beastUtility;
			}

			// Token: 0x06001F2E RID: 7982 RVA: 0x000484F4 File Offset: 0x000466F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F2F RID: 7983 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F30 RID: 7984 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F31 RID: 7985 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F32 RID: 7986 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F33 RID: 7987 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F34 RID: 7988 RVA: 0x0004850C File Offset: 0x0004670C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BeastUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BeastUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.BeastUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BB RID: 699
		public sealed class BeastHybrid1 : IState
		{
			// Token: 0x170007D1 RID: 2001
			// (get) Token: 0x06001F35 RID: 7989 RVA: 0x00048535 File Offset: 0x00046735
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F36 RID: 7990 RVA: 0x0004853D File Offset: 0x0004673D
			internal BeastHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F37 RID: 7991 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F38 RID: 7992 RVA: 0x00048555 File Offset: 0x00046755
			internal static RuneCode.BeastHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BeastHybrid1 beastHybrid = new RuneCode.BeastHybrid1(path);
				beastHybrid.Replace(reader, false);
				return beastHybrid;
			}

			// Token: 0x06001F39 RID: 7993 RVA: 0x00048568 File Offset: 0x00046768
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F3A RID: 7994 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F3B RID: 7995 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F3C RID: 7996 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F3D RID: 7997 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F3E RID: 7998 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F3F RID: 7999 RVA: 0x00048580 File Offset: 0x00046780
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BeastHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BeastHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.BeastHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BC RID: 700
		public sealed class PlantOffensive1 : IState
		{
			// Token: 0x170007D2 RID: 2002
			// (get) Token: 0x06001F40 RID: 8000 RVA: 0x000485A9 File Offset: 0x000467A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F41 RID: 8001 RVA: 0x000485B1 File Offset: 0x000467B1
			internal PlantOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F42 RID: 8002 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F43 RID: 8003 RVA: 0x000485C9 File Offset: 0x000467C9
			internal static RuneCode.PlantOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.PlantOffensive1 plantOffensive = new RuneCode.PlantOffensive1(path);
				plantOffensive.Replace(reader, false);
				return plantOffensive;
			}

			// Token: 0x06001F44 RID: 8004 RVA: 0x000485DC File Offset: 0x000467DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F45 RID: 8005 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F46 RID: 8006 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F47 RID: 8007 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F48 RID: 8008 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F49 RID: 8009 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F4A RID: 8010 RVA: 0x000485F4 File Offset: 0x000467F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.PlantOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.PlantOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.PlantOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BD RID: 701
		public sealed class PlantDefensive1 : IState
		{
			// Token: 0x170007D3 RID: 2003
			// (get) Token: 0x06001F4B RID: 8011 RVA: 0x0004861D File Offset: 0x0004681D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F4C RID: 8012 RVA: 0x00048625 File Offset: 0x00046825
			internal PlantDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F4D RID: 8013 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F4E RID: 8014 RVA: 0x0004863D File Offset: 0x0004683D
			internal static RuneCode.PlantDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.PlantDefensive1 plantDefensive = new RuneCode.PlantDefensive1(path);
				plantDefensive.Replace(reader, false);
				return plantDefensive;
			}

			// Token: 0x06001F4F RID: 8015 RVA: 0x00048650 File Offset: 0x00046850
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F50 RID: 8016 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F51 RID: 8017 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F52 RID: 8018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F53 RID: 8019 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F54 RID: 8020 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F55 RID: 8021 RVA: 0x00048668 File Offset: 0x00046868
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.PlantDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.PlantDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.PlantDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BE RID: 702
		public sealed class PlantHybrid1 : IState
		{
			// Token: 0x170007D4 RID: 2004
			// (get) Token: 0x06001F56 RID: 8022 RVA: 0x00048691 File Offset: 0x00046891
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F57 RID: 8023 RVA: 0x00048699 File Offset: 0x00046899
			internal PlantHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F58 RID: 8024 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F59 RID: 8025 RVA: 0x000486B1 File Offset: 0x000468B1
			internal static RuneCode.PlantHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.PlantHybrid1 plantHybrid = new RuneCode.PlantHybrid1(path);
				plantHybrid.Replace(reader, false);
				return plantHybrid;
			}

			// Token: 0x06001F5A RID: 8026 RVA: 0x000486C4 File Offset: 0x000468C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F5B RID: 8027 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F5C RID: 8028 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F5D RID: 8029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F5E RID: 8030 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F5F RID: 8031 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F60 RID: 8032 RVA: 0x000486DC File Offset: 0x000468DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.PlantHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.PlantHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.PlantHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002BF RID: 703
		public sealed class PlantUtility1 : IState
		{
			// Token: 0x170007D5 RID: 2005
			// (get) Token: 0x06001F61 RID: 8033 RVA: 0x00048705 File Offset: 0x00046905
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F62 RID: 8034 RVA: 0x0004870D File Offset: 0x0004690D
			internal PlantUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F63 RID: 8035 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F64 RID: 8036 RVA: 0x00048725 File Offset: 0x00046925
			internal static RuneCode.PlantUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.PlantUtility1 plantUtility = new RuneCode.PlantUtility1(path);
				plantUtility.Replace(reader, false);
				return plantUtility;
			}

			// Token: 0x06001F65 RID: 8037 RVA: 0x00048738 File Offset: 0x00046938
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F66 RID: 8038 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F67 RID: 8039 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F68 RID: 8040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F69 RID: 8041 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F6A RID: 8042 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F6B RID: 8043 RVA: 0x00048750 File Offset: 0x00046950
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.PlantUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.PlantUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.PlantUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C0 RID: 704
		public sealed class BirdDefensive1 : IState
		{
			// Token: 0x170007D6 RID: 2006
			// (get) Token: 0x06001F6C RID: 8044 RVA: 0x00048779 File Offset: 0x00046979
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F6D RID: 8045 RVA: 0x00048781 File Offset: 0x00046981
			internal BirdDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F6E RID: 8046 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F6F RID: 8047 RVA: 0x00048799 File Offset: 0x00046999
			internal static RuneCode.BirdDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BirdDefensive1 birdDefensive = new RuneCode.BirdDefensive1(path);
				birdDefensive.Replace(reader, false);
				return birdDefensive;
			}

			// Token: 0x06001F70 RID: 8048 RVA: 0x000487AC File Offset: 0x000469AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F71 RID: 8049 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F72 RID: 8050 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F73 RID: 8051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F74 RID: 8052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F75 RID: 8053 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F76 RID: 8054 RVA: 0x000487C4 File Offset: 0x000469C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BirdDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BirdDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BirdDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C1 RID: 705
		public sealed class BirdHybrid1 : IState
		{
			// Token: 0x170007D7 RID: 2007
			// (get) Token: 0x06001F77 RID: 8055 RVA: 0x000487ED File Offset: 0x000469ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F78 RID: 8056 RVA: 0x000487F5 File Offset: 0x000469F5
			internal BirdHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F79 RID: 8057 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F7A RID: 8058 RVA: 0x0004880D File Offset: 0x00046A0D
			internal static RuneCode.BirdHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BirdHybrid1 birdHybrid = new RuneCode.BirdHybrid1(path);
				birdHybrid.Replace(reader, false);
				return birdHybrid;
			}

			// Token: 0x06001F7B RID: 8059 RVA: 0x00048820 File Offset: 0x00046A20
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F7C RID: 8060 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F7D RID: 8061 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F7E RID: 8062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F7F RID: 8063 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F80 RID: 8064 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F81 RID: 8065 RVA: 0x00048838 File Offset: 0x00046A38
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BirdHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BirdHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.BirdHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C2 RID: 706
		public sealed class BirdOffensive1 : IState
		{
			// Token: 0x170007D8 RID: 2008
			// (get) Token: 0x06001F82 RID: 8066 RVA: 0x00048861 File Offset: 0x00046A61
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F83 RID: 8067 RVA: 0x00048869 File Offset: 0x00046A69
			internal BirdOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F84 RID: 8068 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F85 RID: 8069 RVA: 0x00048881 File Offset: 0x00046A81
			internal static RuneCode.BirdOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BirdOffensive1 birdOffensive = new RuneCode.BirdOffensive1(path);
				birdOffensive.Replace(reader, false);
				return birdOffensive;
			}

			// Token: 0x06001F86 RID: 8070 RVA: 0x00048894 File Offset: 0x00046A94
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F87 RID: 8071 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F88 RID: 8072 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F89 RID: 8073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F8A RID: 8074 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F8B RID: 8075 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F8C RID: 8076 RVA: 0x000488AC File Offset: 0x00046AAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BirdOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BirdOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BirdOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C3 RID: 707
		public sealed class BirdUtility1 : IState
		{
			// Token: 0x170007D9 RID: 2009
			// (get) Token: 0x06001F8D RID: 8077 RVA: 0x000488D5 File Offset: 0x00046AD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F8E RID: 8078 RVA: 0x000488DD File Offset: 0x00046ADD
			internal BirdUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F8F RID: 8079 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F90 RID: 8080 RVA: 0x000488F5 File Offset: 0x00046AF5
			internal static RuneCode.BirdUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BirdUtility1 birdUtility = new RuneCode.BirdUtility1(path);
				birdUtility.Replace(reader, false);
				return birdUtility;
			}

			// Token: 0x06001F91 RID: 8081 RVA: 0x00048908 File Offset: 0x00046B08
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F92 RID: 8082 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F93 RID: 8083 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F94 RID: 8084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F95 RID: 8085 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F96 RID: 8086 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001F97 RID: 8087 RVA: 0x00048920 File Offset: 0x00046B20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BirdUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BirdUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.BirdUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C4 RID: 708
		public sealed class BugOffensive1 : IState
		{
			// Token: 0x170007DA RID: 2010
			// (get) Token: 0x06001F98 RID: 8088 RVA: 0x00048949 File Offset: 0x00046B49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001F99 RID: 8089 RVA: 0x00048951 File Offset: 0x00046B51
			internal BugOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001F9A RID: 8090 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001F9B RID: 8091 RVA: 0x00048969 File Offset: 0x00046B69
			internal static RuneCode.BugOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BugOffensive1 bugOffensive = new RuneCode.BugOffensive1(path);
				bugOffensive.Replace(reader, false);
				return bugOffensive;
			}

			// Token: 0x06001F9C RID: 8092 RVA: 0x0004897C File Offset: 0x00046B7C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001F9D RID: 8093 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001F9E RID: 8094 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001F9F RID: 8095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FA0 RID: 8096 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FA1 RID: 8097 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FA2 RID: 8098 RVA: 0x00048994 File Offset: 0x00046B94
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BugOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BugOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BugOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C5 RID: 709
		public sealed class BugDefensive1 : IState
		{
			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x06001FA3 RID: 8099 RVA: 0x000489BD File Offset: 0x00046BBD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FA4 RID: 8100 RVA: 0x000489C5 File Offset: 0x00046BC5
			internal BugDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FA5 RID: 8101 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FA6 RID: 8102 RVA: 0x000489DD File Offset: 0x00046BDD
			internal static RuneCode.BugDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BugDefensive1 bugDefensive = new RuneCode.BugDefensive1(path);
				bugDefensive.Replace(reader, false);
				return bugDefensive;
			}

			// Token: 0x06001FA7 RID: 8103 RVA: 0x000489F0 File Offset: 0x00046BF0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FA8 RID: 8104 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FA9 RID: 8105 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FAA RID: 8106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FAB RID: 8107 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FAC RID: 8108 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FAD RID: 8109 RVA: 0x00048A08 File Offset: 0x00046C08
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BugDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BugDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.BugDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C6 RID: 710
		public sealed class BugHybrid1 : IState
		{
			// Token: 0x170007DC RID: 2012
			// (get) Token: 0x06001FAE RID: 8110 RVA: 0x00048A31 File Offset: 0x00046C31
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FAF RID: 8111 RVA: 0x00048A39 File Offset: 0x00046C39
			internal BugHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FB0 RID: 8112 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FB1 RID: 8113 RVA: 0x00048A51 File Offset: 0x00046C51
			internal static RuneCode.BugHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BugHybrid1 bugHybrid = new RuneCode.BugHybrid1(path);
				bugHybrid.Replace(reader, false);
				return bugHybrid;
			}

			// Token: 0x06001FB2 RID: 8114 RVA: 0x00048A64 File Offset: 0x00046C64
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FB3 RID: 8115 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FB4 RID: 8116 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FB5 RID: 8117 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FB6 RID: 8118 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FB7 RID: 8119 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FB8 RID: 8120 RVA: 0x00048A7C File Offset: 0x00046C7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BugHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BugHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.BugHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C7 RID: 711
		public sealed class BugUtility1 : IState
		{
			// Token: 0x170007DD RID: 2013
			// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x00048AA5 File Offset: 0x00046CA5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FBA RID: 8122 RVA: 0x00048AAD File Offset: 0x00046CAD
			internal BugUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FBB RID: 8123 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FBC RID: 8124 RVA: 0x00048AC5 File Offset: 0x00046CC5
			internal static RuneCode.BugUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.BugUtility1 bugUtility = new RuneCode.BugUtility1(path);
				bugUtility.Replace(reader, false);
				return bugUtility;
			}

			// Token: 0x06001FBD RID: 8125 RVA: 0x00048AD8 File Offset: 0x00046CD8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FBE RID: 8126 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FBF RID: 8127 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FC0 RID: 8128 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FC1 RID: 8129 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FC2 RID: 8130 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FC3 RID: 8131 RVA: 0x00048AF0 File Offset: 0x00046CF0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.BugUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.BugUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.BugUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C8 RID: 712
		public sealed class ReptileOffensive1 : IState
		{
			// Token: 0x170007DE RID: 2014
			// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x00048B19 File Offset: 0x00046D19
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FC5 RID: 8133 RVA: 0x00048B21 File Offset: 0x00046D21
			internal ReptileOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FC6 RID: 8134 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FC7 RID: 8135 RVA: 0x00048B39 File Offset: 0x00046D39
			internal static RuneCode.ReptileOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.ReptileOffensive1 reptileOffensive = new RuneCode.ReptileOffensive1(path);
				reptileOffensive.Replace(reader, false);
				return reptileOffensive;
			}

			// Token: 0x06001FC8 RID: 8136 RVA: 0x00048B4C File Offset: 0x00046D4C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FC9 RID: 8137 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FCA RID: 8138 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FCB RID: 8139 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FCC RID: 8140 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FCD RID: 8141 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FCE RID: 8142 RVA: 0x00048B64 File Offset: 0x00046D64
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.ReptileOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.ReptileOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.ReptileOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002C9 RID: 713
		public sealed class ReptileDefensive1 : IState
		{
			// Token: 0x170007DF RID: 2015
			// (get) Token: 0x06001FCF RID: 8143 RVA: 0x00048B8D File Offset: 0x00046D8D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FD0 RID: 8144 RVA: 0x00048B95 File Offset: 0x00046D95
			internal ReptileDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FD1 RID: 8145 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FD2 RID: 8146 RVA: 0x00048BAD File Offset: 0x00046DAD
			internal static RuneCode.ReptileDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.ReptileDefensive1 reptileDefensive = new RuneCode.ReptileDefensive1(path);
				reptileDefensive.Replace(reader, false);
				return reptileDefensive;
			}

			// Token: 0x06001FD3 RID: 8147 RVA: 0x00048BC0 File Offset: 0x00046DC0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FD4 RID: 8148 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FD5 RID: 8149 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FD6 RID: 8150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FD7 RID: 8151 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FD8 RID: 8152 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FD9 RID: 8153 RVA: 0x00048BD8 File Offset: 0x00046DD8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.ReptileDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.ReptileDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.ReptileDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CA RID: 714
		public sealed class ReptileHybrid1 : IState
		{
			// Token: 0x170007E0 RID: 2016
			// (get) Token: 0x06001FDA RID: 8154 RVA: 0x00048C01 File Offset: 0x00046E01
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FDB RID: 8155 RVA: 0x00048C09 File Offset: 0x00046E09
			internal ReptileHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FDC RID: 8156 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FDD RID: 8157 RVA: 0x00048C21 File Offset: 0x00046E21
			internal static RuneCode.ReptileHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.ReptileHybrid1 reptileHybrid = new RuneCode.ReptileHybrid1(path);
				reptileHybrid.Replace(reader, false);
				return reptileHybrid;
			}

			// Token: 0x06001FDE RID: 8158 RVA: 0x00048C34 File Offset: 0x00046E34
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FDF RID: 8159 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FE0 RID: 8160 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FE1 RID: 8161 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FE2 RID: 8162 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FE3 RID: 8163 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FE4 RID: 8164 RVA: 0x00048C4C File Offset: 0x00046E4C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.ReptileHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.ReptileHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.ReptileHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CB RID: 715
		public sealed class ReptileUtility1 : IState
		{
			// Token: 0x170007E1 RID: 2017
			// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x00048C75 File Offset: 0x00046E75
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FE6 RID: 8166 RVA: 0x00048C7D File Offset: 0x00046E7D
			internal ReptileUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FE7 RID: 8167 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FE8 RID: 8168 RVA: 0x00048C95 File Offset: 0x00046E95
			internal static RuneCode.ReptileUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.ReptileUtility1 reptileUtility = new RuneCode.ReptileUtility1(path);
				reptileUtility.Replace(reader, false);
				return reptileUtility;
			}

			// Token: 0x06001FE9 RID: 8169 RVA: 0x00048CA8 File Offset: 0x00046EA8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FEA RID: 8170 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FEB RID: 8171 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FEC RID: 8172 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FED RID: 8173 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FEE RID: 8174 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FEF RID: 8175 RVA: 0x00048CC0 File Offset: 0x00046EC0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.ReptileUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.ReptileUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.ReptileUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CC RID: 716
		public sealed class MechOffensive1 : IState
		{
			// Token: 0x170007E2 RID: 2018
			// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x00048CE9 File Offset: 0x00046EE9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FF1 RID: 8177 RVA: 0x00048CF1 File Offset: 0x00046EF1
			internal MechOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FF2 RID: 8178 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FF3 RID: 8179 RVA: 0x00048D09 File Offset: 0x00046F09
			internal static RuneCode.MechOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.MechOffensive1 mechOffensive = new RuneCode.MechOffensive1(path);
				mechOffensive.Replace(reader, false);
				return mechOffensive;
			}

			// Token: 0x06001FF4 RID: 8180 RVA: 0x00048D1C File Offset: 0x00046F1C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001FF5 RID: 8181 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001FF6 RID: 8182 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001FF7 RID: 8183 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FF8 RID: 8184 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FF9 RID: 8185 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001FFA RID: 8186 RVA: 0x00048D34 File Offset: 0x00046F34
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.MechOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.MechOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.MechOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CD RID: 717
		public sealed class MechHybrid1 : IState
		{
			// Token: 0x170007E3 RID: 2019
			// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00048D5D File Offset: 0x00046F5D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001FFC RID: 8188 RVA: 0x00048D65 File Offset: 0x00046F65
			internal MechHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001FFD RID: 8189 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001FFE RID: 8190 RVA: 0x00048D7D File Offset: 0x00046F7D
			internal static RuneCode.MechHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.MechHybrid1 mechHybrid = new RuneCode.MechHybrid1(path);
				mechHybrid.Replace(reader, false);
				return mechHybrid;
			}

			// Token: 0x06001FFF RID: 8191 RVA: 0x00048D90 File Offset: 0x00046F90
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002000 RID: 8192 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002001 RID: 8193 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002002 RID: 8194 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002003 RID: 8195 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002004 RID: 8196 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002005 RID: 8197 RVA: 0x00048DA8 File Offset: 0x00046FA8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.MechHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.MechHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.MechHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CE RID: 718
		public sealed class MechUtility1 : IState
		{
			// Token: 0x170007E4 RID: 2020
			// (get) Token: 0x06002006 RID: 8198 RVA: 0x00048DD1 File Offset: 0x00046FD1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002007 RID: 8199 RVA: 0x00048DD9 File Offset: 0x00046FD9
			internal MechUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002008 RID: 8200 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002009 RID: 8201 RVA: 0x00048DF1 File Offset: 0x00046FF1
			internal static RuneCode.MechUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.MechUtility1 mechUtility = new RuneCode.MechUtility1(path);
				mechUtility.Replace(reader, false);
				return mechUtility;
			}

			// Token: 0x0600200A RID: 8202 RVA: 0x00048E04 File Offset: 0x00047004
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600200B RID: 8203 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600200C RID: 8204 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600200D RID: 8205 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600200E RID: 8206 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600200F RID: 8207 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002010 RID: 8208 RVA: 0x00048E1C File Offset: 0x0004701C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.MechUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.MechUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.MechUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002CF RID: 719
		public sealed class DawnOffensive1 : IState
		{
			// Token: 0x170007E5 RID: 2021
			// (get) Token: 0x06002011 RID: 8209 RVA: 0x00048E45 File Offset: 0x00047045
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002012 RID: 8210 RVA: 0x00048E4D File Offset: 0x0004704D
			internal DawnOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002013 RID: 8211 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002014 RID: 8212 RVA: 0x00048E65 File Offset: 0x00047065
			internal static RuneCode.DawnOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DawnOffensive1 dawnOffensive = new RuneCode.DawnOffensive1(path);
				dawnOffensive.Replace(reader, false);
				return dawnOffensive;
			}

			// Token: 0x06002015 RID: 8213 RVA: 0x00048E78 File Offset: 0x00047078
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002016 RID: 8214 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002017 RID: 8215 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002018 RID: 8216 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002019 RID: 8217 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600201A RID: 8218 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600201B RID: 8219 RVA: 0x00048E90 File Offset: 0x00047090
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DawnOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DawnOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.DawnOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D0 RID: 720
		public sealed class DawnDefensive1 : IState
		{
			// Token: 0x170007E6 RID: 2022
			// (get) Token: 0x0600201C RID: 8220 RVA: 0x00048EB9 File Offset: 0x000470B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600201D RID: 8221 RVA: 0x00048EC1 File Offset: 0x000470C1
			internal DawnDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600201E RID: 8222 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600201F RID: 8223 RVA: 0x00048ED9 File Offset: 0x000470D9
			internal static RuneCode.DawnDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DawnDefensive1 dawnDefensive = new RuneCode.DawnDefensive1(path);
				dawnDefensive.Replace(reader, false);
				return dawnDefensive;
			}

			// Token: 0x06002020 RID: 8224 RVA: 0x00048EEC File Offset: 0x000470EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002021 RID: 8225 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002022 RID: 8226 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002023 RID: 8227 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002024 RID: 8228 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002025 RID: 8229 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002026 RID: 8230 RVA: 0x00048F04 File Offset: 0x00047104
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DawnDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DawnDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.DawnDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D1 RID: 721
		public sealed class DawnHybrid1 : IState
		{
			// Token: 0x170007E7 RID: 2023
			// (get) Token: 0x06002027 RID: 8231 RVA: 0x00048F2D File Offset: 0x0004712D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002028 RID: 8232 RVA: 0x00048F35 File Offset: 0x00047135
			internal DawnHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002029 RID: 8233 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600202A RID: 8234 RVA: 0x00048F4D File Offset: 0x0004714D
			internal static RuneCode.DawnHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DawnHybrid1 dawnHybrid = new RuneCode.DawnHybrid1(path);
				dawnHybrid.Replace(reader, false);
				return dawnHybrid;
			}

			// Token: 0x0600202B RID: 8235 RVA: 0x00048F60 File Offset: 0x00047160
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600202C RID: 8236 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600202D RID: 8237 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600202E RID: 8238 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600202F RID: 8239 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002030 RID: 8240 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002031 RID: 8241 RVA: 0x00048F78 File Offset: 0x00047178
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DawnHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DawnHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.DawnHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D2 RID: 722
		public sealed class DawnUtility1 : IState
		{
			// Token: 0x170007E8 RID: 2024
			// (get) Token: 0x06002032 RID: 8242 RVA: 0x00048FA1 File Offset: 0x000471A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002033 RID: 8243 RVA: 0x00048FA9 File Offset: 0x000471A9
			internal DawnUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002034 RID: 8244 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002035 RID: 8245 RVA: 0x00048FC1 File Offset: 0x000471C1
			internal static RuneCode.DawnUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DawnUtility1 dawnUtility = new RuneCode.DawnUtility1(path);
				dawnUtility.Replace(reader, false);
				return dawnUtility;
			}

			// Token: 0x06002036 RID: 8246 RVA: 0x00048FD4 File Offset: 0x000471D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002037 RID: 8247 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002038 RID: 8248 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002039 RID: 8249 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600203A RID: 8250 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600203B RID: 8251 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600203C RID: 8252 RVA: 0x00048FEC File Offset: 0x000471EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DawnUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DawnUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.DawnUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D3 RID: 723
		public sealed class DuskDefensive1 : IState
		{
			// Token: 0x170007E9 RID: 2025
			// (get) Token: 0x0600203D RID: 8253 RVA: 0x00049015 File Offset: 0x00047215
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600203E RID: 8254 RVA: 0x0004901D File Offset: 0x0004721D
			internal DuskDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600203F RID: 8255 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002040 RID: 8256 RVA: 0x00049035 File Offset: 0x00047235
			internal static RuneCode.DuskDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DuskDefensive1 duskDefensive = new RuneCode.DuskDefensive1(path);
				duskDefensive.Replace(reader, false);
				return duskDefensive;
			}

			// Token: 0x06002041 RID: 8257 RVA: 0x00049048 File Offset: 0x00047248
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002042 RID: 8258 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002043 RID: 8259 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002044 RID: 8260 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002045 RID: 8261 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002046 RID: 8262 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002047 RID: 8263 RVA: 0x00049060 File Offset: 0x00047260
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DuskDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DuskDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.DuskDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D4 RID: 724
		public sealed class DuskHybrid1 : IState
		{
			// Token: 0x170007EA RID: 2026
			// (get) Token: 0x06002048 RID: 8264 RVA: 0x00049089 File Offset: 0x00047289
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002049 RID: 8265 RVA: 0x00049091 File Offset: 0x00047291
			internal DuskHybrid1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600204A RID: 8266 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600204B RID: 8267 RVA: 0x000490A9 File Offset: 0x000472A9
			internal static RuneCode.DuskHybrid1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DuskHybrid1 duskHybrid = new RuneCode.DuskHybrid1(path);
				duskHybrid.Replace(reader, false);
				return duskHybrid;
			}

			// Token: 0x0600204C RID: 8268 RVA: 0x000490BC File Offset: 0x000472BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600204D RID: 8269 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600204E RID: 8270 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600204F RID: 8271 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002050 RID: 8272 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002051 RID: 8273 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002052 RID: 8274 RVA: 0x000490D4 File Offset: 0x000472D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DuskHybrid1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DuskHybrid1> e = new FieldUpdateEventArgs<TValue, RuneCode.DuskHybrid1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D5 RID: 725
		public sealed class DuskOffensive1 : IState
		{
			// Token: 0x170007EB RID: 2027
			// (get) Token: 0x06002053 RID: 8275 RVA: 0x000490FD File Offset: 0x000472FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002054 RID: 8276 RVA: 0x00049105 File Offset: 0x00047305
			internal DuskOffensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002055 RID: 8277 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002056 RID: 8278 RVA: 0x0004911D File Offset: 0x0004731D
			internal static RuneCode.DuskOffensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DuskOffensive1 duskOffensive = new RuneCode.DuskOffensive1(path);
				duskOffensive.Replace(reader, false);
				return duskOffensive;
			}

			// Token: 0x06002057 RID: 8279 RVA: 0x00049130 File Offset: 0x00047330
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002058 RID: 8280 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002059 RID: 8281 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600205A RID: 8282 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600205B RID: 8283 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600205C RID: 8284 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600205D RID: 8285 RVA: 0x00049148 File Offset: 0x00047348
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DuskOffensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DuskOffensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.DuskOffensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D6 RID: 726
		public sealed class DuskUtility1 : IState
		{
			// Token: 0x170007EC RID: 2028
			// (get) Token: 0x0600205E RID: 8286 RVA: 0x00049171 File Offset: 0x00047371
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600205F RID: 8287 RVA: 0x00049179 File Offset: 0x00047379
			internal DuskUtility1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002060 RID: 8288 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002061 RID: 8289 RVA: 0x00049191 File Offset: 0x00047391
			internal static RuneCode.DuskUtility1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.DuskUtility1 duskUtility = new RuneCode.DuskUtility1(path);
				duskUtility.Replace(reader, false);
				return duskUtility;
			}

			// Token: 0x06002062 RID: 8290 RVA: 0x000491A4 File Offset: 0x000473A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002063 RID: 8291 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002064 RID: 8292 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002065 RID: 8293 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002066 RID: 8294 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002067 RID: 8295 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002068 RID: 8296 RVA: 0x000491BC File Offset: 0x000473BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.DuskUtility1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.DuskUtility1> e = new FieldUpdateEventArgs<TValue, RuneCode.DuskUtility1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020002D7 RID: 727
		public sealed class MechDefensive1 : IState
		{
			// Token: 0x170007ED RID: 2029
			// (get) Token: 0x06002069 RID: 8297 RVA: 0x000491E5 File Offset: 0x000473E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600206A RID: 8298 RVA: 0x000491ED File Offset: 0x000473ED
			internal MechDefensive1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600206B RID: 8299 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600206C RID: 8300 RVA: 0x00049205 File Offset: 0x00047405
			internal static RuneCode.MechDefensive1 Deserialize(IReader reader, Path path = null)
			{
				RuneCode.MechDefensive1 mechDefensive = new RuneCode.MechDefensive1(path);
				mechDefensive.Replace(reader, false);
				return mechDefensive;
			}

			// Token: 0x0600206D RID: 8301 RVA: 0x00049218 File Offset: 0x00047418
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600206E RID: 8302 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600206F RID: 8303 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002070 RID: 8304 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002071 RID: 8305 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002072 RID: 8306 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002073 RID: 8307 RVA: 0x00049230 File Offset: 0x00047430
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, RuneCode.MechDefensive1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, RuneCode.MechDefensive1> e = new FieldUpdateEventArgs<TValue, RuneCode.MechDefensive1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
