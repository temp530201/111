using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AE RID: 686
	[TaskDescription("Similar to the parallel selector task, except the parallel complete task will return the child status as soon as the child returns success or failure.The child tasks are executed simultaneously.")]
	[TaskIcon("{SkinColor}ParallelCompleteIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ParallelComplete : Composite
	{
		// Token: 0x06003689 RID: 13961 RVA: 0x0019AE10 File Offset: 0x00199010
		public virtual void ohj(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0019AE10 File Offset: 0x00199010
		public virtual void opr(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x0019AE1B File Offset: 0x0019901B
		public virtual int nyu()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x0019AE1B File Offset: 0x0019901B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x0019AE23 File Offset: 0x00199023
		public virtual void ud()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x0019AE3C File Offset: 0x0019903C
		public virtual TaskStatus enb(TaskStatus status)
		{
			if (this.currentChildIndex == 0)
			{
				return TaskStatus.Success;
			}
			for (int i = 0; i < this.currentChildIndex; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Success || this.executionStatus[i] == TaskStatus.Failure)
				{
					return this.executionStatus[i];
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x0019AE84 File Offset: 0x00199084
		public virtual TaskStatus kri(TaskStatus status)
		{
			if (this.currentChildIndex == 0)
			{
				return TaskStatus.Success;
			}
			for (int i = 0; i < this.currentChildIndex; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Success || this.executionStatus[i] == TaskStatus.Failure)
				{
					return this.executionStatus[i];
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x0019AECC File Offset: 0x001990CC
		public virtual void lxp()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x0019AEFC File Offset: 0x001990FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x0019AE1B File Offset: 0x0019901B
		public virtual int cjj()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0019AE23 File Offset: 0x00199023
		public virtual void gbq()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x0019AE23 File Offset: 0x00199023
		public virtual void emh()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x0019AEFC File Offset: 0x001990FC
		public virtual void nfu(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x0019AF18 File Offset: 0x00199118
		public virtual TaskStatus nov(TaskStatus status)
		{
			if (this.currentChildIndex == 0)
			{
				return TaskStatus.Success;
			}
			for (int i = 0; i < this.currentChildIndex; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Success || this.executionStatus[i] == TaskStatus.Failure)
				{
					return this.executionStatus[i];
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x0019AF60 File Offset: 0x00199160
		public virtual TaskStatus dfh(TaskStatus status)
		{
			if (this.currentChildIndex == 0)
			{
				return TaskStatus.Success;
			}
			for (int i = 0; i < this.currentChildIndex; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Success || this.executionStatus[i] == TaskStatus.Failure)
				{
					return this.executionStatus[i];
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0019AFA8 File Offset: 0x001991A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0019AE10 File Offset: 0x00199010
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x0019AEFC File Offset: 0x001990FC
		public virtual void ut(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x0019AFD8 File Offset: 0x001991D8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x0019B008 File Offset: 0x00199208
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0019B020 File Offset: 0x00199220
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			if (this.currentChildIndex == 0)
			{
				return TaskStatus.Success;
			}
			for (int i = 0; i < this.currentChildIndex; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Success || this.executionStatus[i] == TaskStatus.Failure)
				{
					return this.executionStatus[i];
				}
			}
			return TaskStatus.Running;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x0019AE23 File Offset: 0x00199023
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x0019AE10 File Offset: 0x00199010
		public virtual void bbu(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x0019AE23 File Offset: 0x00199023
		public virtual void gi()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x0019AE1B File Offset: 0x0019901B
		public virtual int loh()
		{
			return this.currentChildIndex;
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x0019AE1B File Offset: 0x0019901B
		public virtual int fxg()
		{
			return this.currentChildIndex;
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x0019B068 File Offset: 0x00199268
		public virtual void lzd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x04000FED RID: 4077
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04000FEE RID: 4078
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus[] executionStatus;
	}
}
