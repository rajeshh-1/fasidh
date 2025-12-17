using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Steit.Collections;
using Steit.State;

namespace Origin.State
{
	// Token: 0x0200028F RID: 655
	public class IAction
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x00042AA5 File Offset: 0x00040CA5
		// (set) Token: 0x06001C00 RID: 7168 RVA: 0x00042AAD File Offset: 0x00040CAD
		[JsonIgnore]
		public virtual IAction parent { get; set; }

		// Token: 0x06001C01 RID: 7169 RVA: 0x00042AB6 File Offset: 0x00040CB6
		public bool HasParentsOfType<T>() where T : IAction
		{
			return this.parent != null && (this.parent.GetType() == typeof(T) || this.parent.HasParentsOfType<T>());
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00042AEC File Offset: 0x00040CEC
		public Type FirstParentOfTypes(params Type[] types)
		{
			if (this.parent == null)
			{
				return null;
			}
			Type parentType = this.parent.GetType();
			if (types.Any((Type x) => x == parentType))
			{
				return parentType;
			}
			return this.parent.FirstParentOfTypes(types);
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00042B44 File Offset: 0x00040D44
		public T GetParentOfType<T>() where T : IAction
		{
			if (this.parent == null)
			{
				return default(T);
			}
			if (this.parent.GetType() == typeof(T))
			{
				return (T)((object)this.parent);
			}
			return this.parent.GetParentOfType<T>();
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00042B96 File Offset: 0x00040D96
		public IAction GetRootParent()
		{
			if (this.parent != null)
			{
				return this.parent.GetRootParent();
			}
			return this;
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00042BAD File Offset: 0x00040DAD
		[JsonIgnore]
		public bool isRoot
		{
			get
			{
				return this.parent == null;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x00042BB8 File Offset: 0x00040DB8
		[JsonIgnore]
		public int AncientCount
		{
			get
			{
				int num = 0;
				IAction action = this;
				while (action.parent != null)
				{
					num++;
					action = action.parent;
				}
				return num;
			}
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x00042BE0 File Offset: 0x00040DE0
		public ValueTuple<int, string> GetSourceFighterIndexs()
		{
			Action.SkillCast parentOfType = this.GetParentOfType<Action.SkillCast>();
			if (parentOfType != null && parentOfType.SkillCasterIndex.IsSome)
			{
				return new ValueTuple<int, string>((int)parentOfType.SkillCasterIndex.ValueOrDefault, parentOfType.cardUniqueId);
			}
			Action.Attack parentOfType2 = this.GetParentOfType<Action.Attack>();
			if (parentOfType2 != null)
			{
				return new ValueTuple<int, string>((int)parentOfType2.AttackerIndex, parentOfType2.cardUniqueId);
			}
			Action.PowerCast parentOfType3 = this.GetParentOfType<Action.PowerCast>();
			if (parentOfType3 != null && parentOfType3.PowerCasterIndex.IsSome)
			{
				return new ValueTuple<int, string>((int)parentOfType3.PowerCasterIndex.ValueOrDefault, parentOfType3.cardUniqueId);
			}
			return new ValueTuple<int, string>(-1, "");
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00042C70 File Offset: 0x00040E70
		public virtual List<IState> GetChildrenActions()
		{
			if (this.childrenActions != null)
			{
				return this.childrenActions;
			}
			List<IState> list = new List<IState>
			{
				this as IState
			};
			PropertyInfo[] properties = this.GetType().GetProperties();
			int i = 0;
			while (i < properties.Length)
			{
				PropertyInfo propertyInfo = properties[i];
				if (propertyInfo.PropertyType == typeof(Vector<Action>))
				{
					using (List<Action>.Enumerator enumerator = ((Vector<Action>)propertyInfo.GetValue(this)).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Action action = enumerator.Current;
							list.AddRange(action.GetChildrenActions());
						}
						goto IL_29E;
					}
					goto IL_9B;
				}
				goto IL_9B;
				IL_29E:
				i++;
				continue;
				IL_9B:
				if (propertyInfo.PropertyType == typeof(Vector<Vector<Action>>))
				{
					using (List<Vector<Action>>.Enumerator enumerator2 = ((Vector<Vector<Action>>)propertyInfo.GetValue(this)).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Vector<Action> vector = enumerator2.Current;
							foreach (Action action2 in vector)
							{
								list.AddRange(action2.GetChildrenActions());
							}
						}
						goto IL_29E;
					}
				}
				if (propertyInfo.PropertyType == typeof(Vector<Hit>))
				{
					using (List<Hit>.Enumerator enumerator3 = ((Vector<Hit>)propertyInfo.GetValue(this)).GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							Hit hit = enumerator3.Current;
							list.AddRange(IAction.GetChildrenActions(hit));
						}
						goto IL_29E;
					}
				}
				if (propertyInfo.PropertyType == typeof(Vector<SingleAttack>))
				{
					using (List<SingleAttack>.Enumerator enumerator4 = ((Vector<SingleAttack>)propertyInfo.GetValue(this)).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							SingleAttack singleAttack = enumerator4.Current;
							list.AddRange(IAction.GetChildrenActions(singleAttack));
						}
						goto IL_29E;
					}
				}
				if (propertyInfo.PropertyType == typeof(Vector<SinglePowerCast>))
				{
					using (List<SinglePowerCast>.Enumerator enumerator5 = ((Vector<SinglePowerCast>)propertyInfo.GetValue(this)).GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							SinglePowerCast singlePowerCast = enumerator5.Current;
							list.AddRange(IAction.GetChildrenActions(singlePowerCast));
						}
						goto IL_29E;
					}
				}
				if (propertyInfo.PropertyType == typeof(Vector<SingleSkillCast>))
				{
					foreach (SingleSkillCast singleSkillCast in ((Vector<SingleSkillCast>)propertyInfo.GetValue(this)))
					{
						list.AddRange(IAction.GetChildrenActions(singleSkillCast));
					}
					goto IL_29E;
				}
				goto IL_29E;
			}
			this.childrenActions = list;
			return this.childrenActions;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x00042F90 File Offset: 0x00041190
		public static List<IState> GetChildrenActions(Hit hit)
		{
			List<IState> list = new List<IState>
			{
				hit
			};
			foreach (Action action in hit.BeforeHit)
			{
				list.AddRange(action.GetChildrenActions());
			}
			foreach (Action action2 in hit.Damage)
			{
				list.AddRange(action2.GetChildrenActions());
			}
			foreach (Action action3 in hit.AfterHit)
			{
				list.AddRange(action3.GetChildrenActions());
			}
			return list;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00043088 File Offset: 0x00041288
		public static List<IState> GetChildrenActions(SingleAttack singleAttack)
		{
			List<IState> list = new List<IState>
			{
				singleAttack
			};
			foreach (Action action in singleAttack.BeforeAttack)
			{
				list.AddRange(action.GetChildrenActions());
			}
			foreach (Hit hit in singleAttack.Hits)
			{
				list.AddRange(IAction.GetChildrenActions(hit));
			}
			foreach (Action action2 in singleAttack.AfterAttack)
			{
				list.AddRange(action2.GetChildrenActions());
			}
			return list;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00043180 File Offset: 0x00041380
		public static List<IState> GetChildrenActions(SinglePowerCast singlePowerCast)
		{
			List<IState> list = new List<IState>
			{
				singlePowerCast
			};
			foreach (Action action in singlePowerCast.BeforePowerCast)
			{
				list.AddRange(action.GetChildrenActions());
			}
			foreach (Action action2 in singlePowerCast.PowerCast)
			{
				list.AddRange(action2.GetChildrenActions());
			}
			foreach (Action action3 in singlePowerCast.AfterPowerCast)
			{
				list.AddRange(action3.GetChildrenActions());
			}
			return list;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x00043278 File Offset: 0x00041478
		public static List<IState> GetChildrenActions(SingleSkillCast singleSkillCast)
		{
			List<IState> list = new List<IState>
			{
				singleSkillCast
			};
			foreach (Action action in singleSkillCast.BeforeSkillCast)
			{
				list.AddRange(action.GetChildrenActions());
			}
			foreach (Action action2 in singleSkillCast.SkillCast)
			{
				list.AddRange(action2.GetChildrenActions());
			}
			foreach (Action action3 in singleSkillCast.AfterSkillCast)
			{
				list.AddRange(action3.GetChildrenActions());
			}
			return list;
		}

		// Token: 0x04000C20 RID: 3104
		[JsonIgnore]
		public ActionMessage ActionMessage;

		// Token: 0x04000C21 RID: 3105
		[JsonIgnore]
		public uint MessageIndex;

		// Token: 0x04000C22 RID: 3106
		[JsonIgnore]
		public int ActionIndex;

		// Token: 0x04000C24 RID: 3108
		[JsonIgnore]
		protected List<IState> childrenActions;
	}
}
