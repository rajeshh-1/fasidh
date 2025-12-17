using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Axie
{
	// Token: 0x020010E3 RID: 4323
	public class UserDBMonitor
	{
		// Token: 0x060083E9 RID: 33769 RVA: 0x0013096B File Offset: 0x0012EB6B
		[return: TupleElementNames(new string[]
		{
			"adds",
			"updates",
			"deletes",
			"old",
			"neww"
		})]
		public ValueTuple<Dictionary<Type, List<IUserData>>, Dictionary<Type, List<ValueTuple<IUserData, IUserData>>>, Dictionary<Type, List<IUserData>>> EndMonitor()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnChangeItems));
			return new ValueTuple<Dictionary<Type, List<IUserData>>, Dictionary<Type, List<ValueTuple<IUserData, IUserData>>>, Dictionary<Type, List<IUserData>>>(this.listAdd, this.listUpdate, this.listDelete);
		}

		// Token: 0x060083EA RID: 33770 RVA: 0x00130998 File Offset: 0x0012EB98
		public List<UserItem> EndMonitorUserItems()
		{
			ValueTuple<Dictionary<Type, List<IUserData>>, Dictionary<Type, List<ValueTuple<IUserData, IUserData>>>, Dictionary<Type, List<IUserData>>> valueTuple = this.EndMonitor();
			Dictionary<Type, List<IUserData>> item = valueTuple.Item1;
			Dictionary<Type, List<ValueTuple<IUserData, IUserData>>> item2 = valueTuple.Item2;
			List<UserItem> list = new List<UserItem>();
			Type typeFromHandle = typeof(UserItem);
			if (item.ContainsKey(typeFromHandle))
			{
				list.AddRange(item[typeFromHandle].Cast<UserItem>());
			}
			foreach (KeyValuePair<Type, List<ValueTuple<IUserData, IUserData>>> keyValuePair in item2)
			{
				if (keyValuePair.Key == typeFromHandle)
				{
					foreach (ValueTuple<IUserData, IUserData> valueTuple2 in keyValuePair.Value)
					{
						UserItem userItem = (UserItem)valueTuple2.Item1;
						UserItem userItem2 = (UserItem)valueTuple2.Item2;
						if (userItem2.quantity > userItem.quantity)
						{
							list.Add(new UserItem
							{
								itemID = userItem2.itemID,
								quantity = userItem2.quantity - userItem.quantity
							});
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060083EB RID: 33771 RVA: 0x00130AC8 File Offset: 0x0012ECC8
		public void StartMonitor()
		{
			this.listAdd = new Dictionary<Type, List<IUserData>>();
			this.listUpdate = new Dictionary<Type, List<ValueTuple<IUserData, IUserData>>>();
			this.listDelete = new Dictionary<Type, List<IUserData>>();
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnChangeItems));
		}

		// Token: 0x060083EC RID: 33772 RVA: 0x00130AFC File Offset: 0x0012ECFC
		private void OnChangeItems(UserItemsData oldData, UserItemsData newData)
		{
			ValueTuple<List<UserItem>, List<ValueTuple<UserItem, UserItem>>, List<UserItem>> valueTuple = UserDB.CompareList<UserItem>(oldData.Items, newData.Items);
			List<UserItem> item = valueTuple.Item1;
			List<ValueTuple<UserItem, UserItem>> item2 = valueTuple.Item2;
			List<UserItem> item3 = valueTuple.Item3;
			foreach (UserItem oldData2 in item)
			{
				this.AddToList(typeof(UserItem), this.listAdd, oldData2);
			}
			foreach (ValueTuple<UserItem, UserItem> valueTuple2 in item2)
			{
				UserItem item4 = valueTuple2.Item1;
				UserItem item5 = valueTuple2.Item2;
				this.AddToList(typeof(UserItem), this.listUpdate, item4, item5);
			}
			foreach (UserItem oldData3 in item3)
			{
				this.AddToList(typeof(UserItem), this.listDelete, oldData3);
			}
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x00130C30 File Offset: 0x0012EE30
		private void Monitor_OnChangeDataListItem(Type type, IUserData olddata, IUserData newdata)
		{
			if (olddata == null)
			{
				this.AddToList(type, this.listAdd, newdata);
				return;
			}
			if (newdata == null)
			{
				this.AddToList(type, this.listDelete, olddata);
				return;
			}
			this.AddToList(type, this.listUpdate, olddata, newdata);
		}

		// Token: 0x060083EE RID: 33774 RVA: 0x00130C30 File Offset: 0x0012EE30
		private void Monitor_OnChangeData(Type type, IUserData olddata, IUserData newdata)
		{
			if (olddata == null)
			{
				this.AddToList(type, this.listAdd, newdata);
				return;
			}
			if (newdata == null)
			{
				this.AddToList(type, this.listDelete, olddata);
				return;
			}
			this.AddToList(type, this.listUpdate, olddata, newdata);
		}

		// Token: 0x060083EF RID: 33775 RVA: 0x00130C65 File Offset: 0x0012EE65
		private void AddToList(Type type, IDictionary<Type, List<IUserData>> list, IUserData oldData)
		{
			if (list.ContainsKey(type))
			{
				list[type].Add(oldData);
				return;
			}
			list.Add(type, new List<IUserData>
			{
				oldData
			});
		}

		// Token: 0x060083F0 RID: 33776 RVA: 0x00130C91 File Offset: 0x0012EE91
		private void AddToList(Type type, IDictionary<Type, List<ValueTuple<IUserData, IUserData>>> list, IUserData oldData, IUserData newData)
		{
			if (list.ContainsKey(type))
			{
				list[type].Add(new ValueTuple<IUserData, IUserData>(oldData, newData));
				return;
			}
			list.Add(type, new List<ValueTuple<IUserData, IUserData>>
			{
				new ValueTuple<IUserData, IUserData>(oldData, newData)
			});
		}

		// Token: 0x04003DA3 RID: 15779
		private Dictionary<Type, List<IUserData>> listAdd;

		// Token: 0x04003DA4 RID: 15780
		private Dictionary<Type, List<IUserData>> listDelete;

		// Token: 0x04003DA5 RID: 15781
		[TupleElementNames(new string[]
		{
			"old",
			"neww"
		})]
		private Dictionary<Type, List<ValueTuple<IUserData, IUserData>>> listUpdate;
	}
}
