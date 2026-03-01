using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B0 RID: 688
	[TaskDescription("Similar to the selector task, the priority selector task will return success as soon as a child task returns success. Instead of running the tasks sequentially from left to right within the tree, the priority selector will ask the task what its priority is to determine the order. The higher priority tasks have a higher chance at being run first.")]
	[TaskIcon("{SkinColor}PrioritySelectorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PrioritySelector : Composite
	{
		// Token: 0x060036BB RID: 14011 RVA: 0x0019B2B4 File Offset: 0x001994B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.childrenExecutionOrder.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float priority = this.children[i].GetPriority();
				int num = this.childrenExecutionOrder.Count;
				for (int j = 0; j < this.childrenExecutionOrder.Count; j++)
				{
					if (this.children[this.childrenExecutionOrder[j]].GetPriority() < priority)
					{
						num = j;
						break;
					}
				}
				this.childrenExecutionOrder.Insert(num, i);
			}
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x0019B346 File Offset: 0x00199546
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x0019B36C File Offset: 0x0019956C
		public virtual void lck()
		{
			this.childrenExecutionOrder.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float priority = this.children[i].GetPriority();
				int num = this.childrenExecutionOrder.Count;
				for (int j = 0; j < this.childrenExecutionOrder.Count; j++)
				{
					if (this.children[this.childrenExecutionOrder[j]].GetPriority() < priority)
					{
						num = j;
						break;
					}
				}
				this.childrenExecutionOrder.Insert(num, i);
			}
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x0019B3FE File Offset: 0x001995FE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x0019B415 File Offset: 0x00199615
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x0019B425 File Offset: 0x00199625
		public virtual int hcw()
		{
			return this.childrenExecutionOrder[this.currentChildIndex];
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x0019B438 File Offset: 0x00199638
		public virtual void emk()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x0019B448 File Offset: 0x00199648
		public virtual void lts()
		{
			this.childrenExecutionOrder.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				float priority = this.children[i].GetPriority();
				int num = this.childrenExecutionOrder.Count;
				for (int j = 0; j < this.childrenExecutionOrder.Count; j++)
				{
					if (this.children[this.childrenExecutionOrder[j]].GetPriority() < priority)
					{
						num = j;
						break;
					}
				}
				this.childrenExecutionOrder.Insert(num, i);
			}
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x0019B3FE File Offset: 0x001995FE
		public virtual void hoh(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x0019B438 File Offset: 0x00199638
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x0019B438 File Offset: 0x00199638
		public virtual void exi()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x0019B3FE File Offset: 0x001995FE
		public virtual void ltp(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x0019B415 File Offset: 0x00199615
		public virtual void jj(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x0019B425 File Offset: 0x00199625
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder[this.currentChildIndex];
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x0019B438 File Offset: 0x00199638
		public virtual void bnx()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x0019B425 File Offset: 0x00199625
		public virtual int lfz()
		{
			return this.childrenExecutionOrder[this.currentChildIndex];
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x0019B3FE File Offset: 0x001995FE
		public virtual void ioi(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x04000FF1 RID: 4081
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04000FF2 RID: 4082
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;

		// Token: 0x04000FF3 RID: 4083
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private List<int> childrenExecutionOrder = new List<int>();
	}
}
