using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AF RID: 687
	[TaskDescription("Similar to the selector task, the parallel selector task will return success as soon as a child task returns success. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. If one tasks returns success the parallel selector task will end all of the child tasks and return success. If every child task returns failure then the parallel selector task will return failure.")]
	[TaskIcon("{SkinColor}ParallelSelectorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ParallelSelector : Composite
	{
		// Token: 0x060036A6 RID: 13990 RVA: 0x0019B098 File Offset: 0x00199298
		public virtual void muo(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x0019B0B4 File Offset: 0x001992B4
		public virtual void esp()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x0019B0E4 File Offset: 0x001992E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x0019B114 File Offset: 0x00199314
		public virtual void dzn()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x0019B12C File Offset: 0x0019932C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			this.executionStatus[childIndex] = childStatus;
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x0019B137 File Offset: 0x00199337
		public virtual int dic()
		{
			return this.currentChildIndex;
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x0019B140 File Offset: 0x00199340
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x0019B170 File Offset: 0x00199370
		public virtual TaskStatus nuq(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Success)
				{
					return TaskStatus.Success;
				}
			}
			if (!flag)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x0019B1B4 File Offset: 0x001993B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x0019B1CC File Offset: 0x001993CC
		public virtual void jle()
		{
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
			this.currentChildIndex = 0;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x0019B1FC File Offset: 0x001993FC
		public virtual void chd(int childIndex)
		{
			this.currentChildIndex = 0;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				this.executionStatus[i] = TaskStatus.Inactive;
			}
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x0019B098 File Offset: 0x00199298
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus[childIndex] = TaskStatus.Running;
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool exy()
		{
			return true;
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x0019B137 File Offset: 0x00199337
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool oam()
		{
			return true;
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x0019B114 File Offset: 0x00199314
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.executionStatus = new TaskStatus[this.children.Count];
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x0019B22C File Offset: 0x0019942C
		public virtual TaskStatus oti(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Success)
				{
					return TaskStatus.Success;
				}
			}
			if (!flag)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x0019B270 File Offset: 0x00199470
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			bool flag = true;
			for (int i = 0; i < this.executionStatus.Length; i++)
			{
				if (this.executionStatus[i] == TaskStatus.Running)
				{
					flag = false;
				}
				else if (this.executionStatus[i] == TaskStatus.Success)
				{
					return TaskStatus.Success;
				}
			}
			if (!flag)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool mdn()
		{
			return true;
		}

		// Token: 0x04000FEF RID: 4079
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04000FF0 RID: 4080
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus[] executionStatus;
	}
}
