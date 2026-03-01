using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B6 RID: 694
	[TaskDescription("The utility selector task evaluates the child tasks using Utility Theory AI. The child task can override the GetUtility method and return the utility value at that particular time. The task with the highest utility value will be selected and the existing running task will be aborted. The utility selector task reevaluates its children every tick.")]
	[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class UtilitySelector : Composite
	{
		// Token: 0x06003745 RID: 14149 RVA: 0x0019BD30 File Offset: 0x00199F30
		public virtual bool hyn()
		{
			return this.executionStatus != TaskStatus.Success && this.executionStatus != TaskStatus.Running && !this.reevaluating && this.availableChildren.Count > 0;
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x0019BD5C File Offset: 0x00199F5C
		public virtual int kfz()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x0019BD64 File Offset: 0x00199F64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.highestUtility = float.MinValue;
			this.availableChildren.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float utility = this.children[i].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = i;
				}
				this.availableChildren.Add(i);
			}
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x0019BDD2 File Offset: 0x00199FD2
		public virtual void nrt(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x0019BDE4 File Offset: 0x00199FE4
		public virtual void fz()
		{
			this.highestUtility = -1984f;
			this.availableChildren.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float utility = this.children[i].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = i;
				}
				this.availableChildren.Add(i);
			}
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x0019BDD2 File Offset: 0x00199FD2
		public virtual void kom(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x0019BE54 File Offset: 0x0019A054
		public virtual void fuq(TaskStatus status)
		{
			this.reevaluating = false;
			int num = this.currentChildIndex;
			this.highestUtility = -1812f;
			for (int i = 0; i < this.availableChildren.Count; i++)
			{
				float utility = this.children[this.availableChildren[i]].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = this.availableChildren[i];
				}
			}
			if (num != this.currentChildIndex)
			{
				BehaviorManager.instance.Interrupt(base.Owner, this.children[num], this, TaskStatus.Failure);
				this.executionStatus = TaskStatus.Inactive;
			}
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x0019BF00 File Offset: 0x0019A100
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReevaluationEnded(TaskStatus status)
		{
			this.reevaluating = false;
			int num = this.currentChildIndex;
			this.highestUtility = float.MinValue;
			for (int i = 0; i < this.availableChildren.Count; i++)
			{
				float utility = this.children[this.availableChildren[i]].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = this.availableChildren[i];
				}
			}
			if (num != this.currentChildIndex)
			{
				BehaviorManager.instance.Interrupt(base.Owner, this.children[num], this, TaskStatus.Failure);
				this.executionStatus = TaskStatus.Inactive;
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x0019BFA9 File Offset: 0x0019A1A9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanReevaluate()
		{
			return true;
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x0019BFB9 File Offset: 0x0019A1B9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool OnReevaluationStarted()
		{
			if (this.executionStatus == TaskStatus.Inactive)
			{
				return false;
			}
			this.reevaluating = true;
			return true;
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x0019BFB9 File Offset: 0x0019A1B9
		public virtual bool fqq()
		{
			if (this.executionStatus == TaskStatus.Inactive)
			{
				return false;
			}
			this.reevaluating = true;
			return true;
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x0019BDD2 File Offset: 0x00199FD2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x0019BFCD File Offset: 0x0019A1CD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted(int childIndex)
		{
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x0019BFCD File Offset: 0x0019A1CD
		public virtual void lcd(int childIndex)
		{
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x0019BD5C File Offset: 0x00199F5C
		public virtual int llt()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x0019BFD8 File Offset: 0x0019A1D8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
				if (this.executionStatus == TaskStatus.Failure)
				{
					this.availableChildren.Remove(childIndex);
					this.highestUtility = float.MinValue;
					for (int i = 0; i < this.availableChildren.Count; i++)
					{
						float utility = this.children[this.availableChildren[i]].GetUtility();
						if (utility > this.highestUtility)
						{
							this.highestUtility = utility;
							this.currentChildIndex = this.availableChildren[i];
						}
					}
				}
			}
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x0019C070 File Offset: 0x0019A270
		public virtual void btb()
		{
			this.highestUtility = 3073f;
			this.availableChildren.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float utility = this.children[i].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = i;
				}
				this.availableChildren.Add(i);
			}
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x0019BFCD File Offset: 0x0019A1CD
		public virtual void bzt(int childIndex)
		{
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x0019BD30 File Offset: 0x00199F30
		public virtual bool lyh()
		{
			return this.executionStatus != TaskStatus.Success && this.executionStatus != TaskStatus.Running && !this.reevaluating && this.availableChildren.Count > 0;
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x0019BD30 File Offset: 0x00199F30
		public virtual bool ffc()
		{
			return this.executionStatus != TaskStatus.Success && this.executionStatus != TaskStatus.Running && !this.reevaluating && this.availableChildren.Count > 0;
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x0019BFCD File Offset: 0x0019A1CD
		public virtual void gdj(int childIndex)
		{
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x0019C0DE File Offset: 0x0019A2DE
		public virtual TaskStatus gj(TaskStatus status)
		{
			return this.executionStatus;
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x0019BDD2 File Offset: 0x00199FD2
		public virtual void dfo(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x0019BDD2 File Offset: 0x00199FD2
		public virtual void izd(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x0019BFA9 File Offset: 0x0019A1A9
		public virtual void dqp()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x0019C0DE File Offset: 0x0019A2DE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			return this.executionStatus;
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool hum()
		{
			return true;
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x0019BD30 File Offset: 0x00199F30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus != TaskStatus.Success && this.executionStatus != TaskStatus.Running && !this.reevaluating && this.availableChildren.Count > 0;
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x0019C0FC File Offset: 0x0019A2FC
		public virtual void ngm(TaskStatus status)
		{
			this.reevaluating = false;
			int num = this.currentChildIndex;
			this.highestUtility = -6785f;
			for (int i = 0; i < this.availableChildren.Count; i++)
			{
				float utility = this.children[this.availableChildren[i]].GetUtility();
				if (utility > this.highestUtility)
				{
					this.highestUtility = utility;
					this.currentChildIndex = this.availableChildren[i];
				}
			}
			if (num != this.currentChildIndex)
			{
				BehaviorManager.instance.Interrupt(base.Owner, this.children[num], this, TaskStatus.Failure);
				this.executionStatus = TaskStatus.Inactive;
			}
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x0019BD5C File Offset: 0x00199F5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x04001006 RID: 4102
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04001007 RID: 4103
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float highestUtility;

		// Token: 0x04001008 RID: 4104
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;

		// Token: 0x04001009 RID: 4105
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool reevaluating;

		// Token: 0x0400100A RID: 4106
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private List<int> availableChildren = new List<int>();
	}
}
