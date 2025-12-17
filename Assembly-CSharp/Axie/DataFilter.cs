using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Axie
{
	// Token: 0x02000B6C RID: 2924
	public class DataFilter<T>
	{
		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06006B92 RID: 27538 RVA: 0x000E23B7 File Offset: 0x000E05B7
		public ReadOnlyCollection<T> BasedItems
		{
			get
			{
				return this._baseItems;
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06006B93 RID: 27539 RVA: 0x000E23BF File Offset: 0x000E05BF
		public ReadOnlyCollection<T> FilteredItems
		{
			get
			{
				return this._filteredItems.AsReadOnly();
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06006B94 RID: 27540 RVA: 0x000E23CC File Offset: 0x000E05CC
		public int Count
		{
			get
			{
				return this._filteredItems.Count;
			}
		}

		// Token: 0x06006B95 RID: 27541 RVA: 0x000E23D9 File Offset: 0x000E05D9
		public void SetItems(ReadOnlyCollection<T> baseItems, bool apply = true)
		{
			this._baseItems = baseItems;
			this.MarkAllModified();
			if (apply)
			{
				this.Apply();
			}
		}

		// Token: 0x06006B96 RID: 27542 RVA: 0x000E23F4 File Offset: 0x000E05F4
		public void EnableAllRules(bool value)
		{
			this._rules.Values.ForEach(delegate(DataFilterRule<T> rule)
			{
				rule.Enable = value;
			});
		}

		// Token: 0x06006B97 RID: 27543 RVA: 0x000E242C File Offset: 0x000E062C
		public R EnsureRule<R>() where R : DataFilterRule<T>, new()
		{
			Type typeFromHandle = typeof(R);
			DataFilterRule<T> dataFilterRule;
			if (!this._rules.TryGetValue(typeFromHandle, out dataFilterRule))
			{
				dataFilterRule = (this._rules[typeFromHandle] = Activator.CreateInstance<R>());
				dataFilterRule.Enable = true;
				dataFilterRule.IsModified = true;
			}
			return (R)((object)dataFilterRule);
		}

		// Token: 0x06006B98 RID: 27544 RVA: 0x000E2480 File Offset: 0x000E0680
		public IEnumerable<DataFilterRule<T>> GetRules()
		{
			return this._rules.Values;
		}

		// Token: 0x06006B99 RID: 27545 RVA: 0x000E248D File Offset: 0x000E068D
		public IEnumerable<DataFilterRule<T>> GetRulesAndModify()
		{
			this.MarkAllModified();
			return this._rules.Values;
		}

		// Token: 0x06006B9A RID: 27546 RVA: 0x000E24A0 File Offset: 0x000E06A0
		public R GetRuleAndModify<R>() where R : DataFilterRule<T>, new()
		{
			R r = this.EnsureRule<R>();
			r.IsModified = true;
			return r;
		}

		// Token: 0x06006B9B RID: 27547 RVA: 0x000E24B4 File Offset: 0x000E06B4
		public void RemoveRule<R>() where R : DataFilterRule<T>
		{
			Type typeFromHandle = typeof(R);
			this._rules.Remove(typeFromHandle);
			this.MarkAllModified();
		}

		// Token: 0x06006B9C RID: 27548 RVA: 0x000E24DF File Offset: 0x000E06DF
		private void MarkAllModified()
		{
			this._rules.Values.ForEach(delegate(DataFilterRule<T> rule)
			{
				rule.IsModified = true;
			});
		}

		// Token: 0x06006B9D RID: 27549 RVA: 0x000E2511 File Offset: 0x000E0711
		public void RemoveAllRule()
		{
			this._rules.Clear();
		}

		// Token: 0x06006B9E RID: 27550 RVA: 0x000E251E File Offset: 0x000E071E
		public T Get(int index)
		{
			return this._filteredItems[index];
		}

		// Token: 0x06006B9F RID: 27551 RVA: 0x000E252C File Offset: 0x000E072C
		public ReadOnlyCollection<T> Apply()
		{
			IOrderedEnumerable<DataFilterRule<T>> orderedEnumerable = from rule in this._rules.Values
			where rule.Enable
			orderby rule.Priority
			orderby rule.GetType().Name
			select rule;
			bool flag = false;
			ReadOnlyCollection<T> items = this._baseItems;
			foreach (DataFilterRule<T> dataFilterRule in orderedEnumerable)
			{
				flag |= dataFilterRule.IsModified;
				dataFilterRule.IsModified = false;
				if (dataFilterRule.Enable)
				{
					if (flag)
					{
						dataFilterRule.Filter(items);
					}
					items = dataFilterRule.Items;
				}
			}
			DataFilterRule<T> dataFilterRule2 = orderedEnumerable.LastOrDefault<DataFilterRule<T>>();
			ReadOnlyCollection<T> collection = ((dataFilterRule2 != null) ? dataFilterRule2.Items : null) ?? this._baseItems;
			this._filteredItems.Clear();
			this._filteredItems.AddRange(collection);
			Action onChange = this.OnChange;
			if (onChange != null)
			{
				onChange();
			}
			return this.FilteredItems;
		}

		// Token: 0x04002B47 RID: 11079
		private ReadOnlyCollection<T> _baseItems;

		// Token: 0x04002B48 RID: 11080
		private List<T> _filteredItems = new List<T>();

		// Token: 0x04002B49 RID: 11081
		private Dictionary<Type, DataFilterRule<T>> _rules = new Dictionary<Type, DataFilterRule<T>>();

		// Token: 0x04002B4A RID: 11082
		public Action OnChange;
	}
}
