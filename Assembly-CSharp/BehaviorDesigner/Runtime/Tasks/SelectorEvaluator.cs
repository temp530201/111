using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B4 RID: 692
	[TaskDescription("The selector evaluator is a selector task which reevaluates its children every tick. It will run the lowest priority child which returns a task status of running. This is done each tick. If a higher priority child is running and the next frame a lower priority child wants to run it will interrupt the higher priority child. The selector evaluator will return success as soon as the first child returns success otherwise it will keep trying higher priority children. This task mimics the conditional abort functionality except the child tasks don't always have to be conditional tasks.")]
	[TaskIcon("{SkinColor}SelectorEvaluatorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SelectorEvaluator : Composite
	{
		// Token: 0x0600370F RID: 14095 RVA: 0x0019BB0B File Offset: 0x00199D0B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
			if (childStatus == TaskStatus.Inactive && this.children[childIndex].Disabled)
			{
				this.executionStatus = TaskStatus.Failure;
			}
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x0019BB38 File Offset: 0x00199D38
		public virtual void gfe(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x0019BB48 File Offset: 0x00199D48
		public virtual void nee(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x0019BB0B File Offset: 0x00199D0B
		public virtual void hxs(int childIndex, TaskStatus childStatus)
		{
			if (childStatus == TaskStatus.Inactive && this.children[childIndex].Disabled)
			{
				this.executionStatus = TaskStatus.Failure;
			}
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x0019BB38 File Offset: 0x00199D38
		public virtual void dce(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool cpq()
		{
			return true;
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x0019BB5F File Offset: 0x00199D5F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			return this.executionStatus;
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanRunParallelChildren()
		{
			return true;
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x0019BB67 File Offset: 0x00199D67
		public virtual int iwp()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x0019BB0B File Offset: 0x00199D0B
		public virtual void bte(int childIndex, TaskStatus childStatus)
		{
			if (childStatus == TaskStatus.Inactive && this.children[childIndex].Disabled)
			{
				this.executionStatus = TaskStatus.Failure;
			}
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x0019BB0B File Offset: 0x00199D0B
		public virtual void zt(int childIndex, TaskStatus childStatus)
		{
			if (childStatus == TaskStatus.Inactive && this.children[childIndex].Disabled)
			{
				this.executionStatus = TaskStatus.Failure;
			}
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x0019BB5F File Offset: 0x00199D5F
		public virtual TaskStatus kfw(TaskStatus status)
		{
			return this.executionStatus;
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x0019BB38 File Offset: 0x00199D38
		public virtual void bwo(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x0019BB0B File Offset: 0x00199D0B
		public virtual void iyc(int childIndex, TaskStatus childStatus)
		{
			if (childStatus == TaskStatus.Inactive && this.children[childIndex].Disabled)
			{
				this.executionStatus = TaskStatus.Failure;
			}
			if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
			{
				this.executionStatus = childStatus;
			}
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool iuv()
		{
			return true;
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x0019BB67 File Offset: 0x00199D67
		public virtual int pk()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool dha()
		{
			return true;
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x0019BB67 File Offset: 0x00199D67
		public virtual int gmw()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x0019BB48 File Offset: 0x00199D48
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x0019BB67 File Offset: 0x00199D67
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x0019BB7E File Offset: 0x00199D7E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool OnReevaluationStarted()
		{
			if (this.executionStatus == TaskStatus.Inactive)
			{
				return false;
			}
			this.storedCurrentChildIndex = this.currentChildIndex;
			this.storedExecutionStatus = this.executionStatus;
			this.currentChildIndex = 0;
			this.executionStatus = TaskStatus.Inactive;
			return true;
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x0019BB38 File Offset: 0x00199D38
		public virtual void guj(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool jvk()
		{
			return true;
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x0019BB48 File Offset: 0x00199D48
		public virtual void ngf(int childIndex)
		{
			this.currentChildIndex++;
			this.executionStatus = TaskStatus.Running;
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x0019BBB1 File Offset: 0x00199DB1
		public virtual void gyx()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x0019BBB1 File Offset: 0x00199DB1
		public virtual void kzk()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x0019BBC4 File Offset: 0x00199DC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReevaluationEnded(TaskStatus status)
		{
			if (this.executionStatus != TaskStatus.Failure && this.executionStatus != TaskStatus.Inactive)
			{
				BehaviorManager.instance.Interrupt(base.Owner, this.children[this.storedCurrentChildIndex - 1], this, TaskStatus.Inactive);
			}
			else
			{
				this.currentChildIndex = this.storedCurrentChildIndex;
				this.executionStatus = this.storedExecutionStatus;
			}
			this.storedCurrentChildIndex = -1;
			this.storedExecutionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x0019BB38 File Offset: 0x00199D38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x0019BC30 File Offset: 0x00199E30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			if (this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Running)
			{
				return false;
			}
			if (this.storedCurrentChildIndex != -1)
			{
				return this.currentChildIndex < this.storedCurrentChildIndex - 1;
			}
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool jyr()
		{
			return true;
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x0019BBB1 File Offset: 0x00199DB1
		public virtual void idr()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x0019BBB1 File Offset: 0x00199DB1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x0001A436 File Offset: 0x00018636
		public virtual bool gss()
		{
			return true;
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanReevaluate()
		{
			return true;
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x0019BC80 File Offset: 0x00199E80
		public virtual bool nvj()
		{
			if (this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Running)
			{
				return false;
			}
			if (this.storedCurrentChildIndex != -1)
			{
				return this.currentChildIndex < this.storedCurrentChildIndex - 1;
			}
			return this.currentChildIndex < this.children.Count;
		}

		// Token: 0x04001000 RID: 4096
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04001001 RID: 4097
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;

		// Token: 0x04001002 RID: 4098
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int storedCurrentChildIndex = -1;

		// Token: 0x04001003 RID: 4099
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus storedExecutionStatus;
	}
}
