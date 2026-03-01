using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C7 RID: 711
	[TaskDescription("The interrupt task will stop all child tasks from running if it is interrupted. The interruption can be triggered by the perform interruption task. The interrupt task will keep running its child until this interruption is called. If no interruption happens and the child task completed its execution the interrupt task will return the value assigned by the child task.")]
	[TaskIcon("{SkinColor}InterruptIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Interrupt : Decorator
	{
		// Token: 0x0600386A RID: 14442 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
		public virtual bool juc()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x0019F3CC File Offset: 0x0019D5CC
		public virtual TaskStatus beb()
		{
			return this.interruptStatus;
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x0019F3D4 File Offset: 0x0019D5D4
		public virtual void irg()
		{
			this.interruptStatus = TaskStatus.Failure;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x0019F3CC File Offset: 0x0019D5CC
		public virtual TaskStatus kjo()
		{
			return this.interruptStatus;
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x0019F3E4 File Offset: 0x0019D5E4
		public void fau(TaskStatus status)
		{
			this.interruptStatus = status;
			BehaviorManager.instance.Interrupt(base.Owner, this, status);
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x0019F3FF File Offset: 0x0019D5FF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x0019F3E4 File Offset: 0x0019D5E4
		public void ldx(TaskStatus status)
		{
			this.interruptStatus = status;
			BehaviorManager.instance.Interrupt(base.Owner, this, status);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x0019F3E4 File Offset: 0x0019D5E4
		public void hfb(TaskStatus status)
		{
			this.interruptStatus = status;
			BehaviorManager.instance.Interrupt(base.Owner, this, status);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x0019F3FF File Offset: 0x0019D5FF
		public virtual void jku(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x0019F3FF File Offset: 0x0019D5FF
		public virtual void fzb(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x0019F3CC File Offset: 0x0019D5CC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus()
		{
			return this.interruptStatus;
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x0019F3CC File Offset: 0x0019D5CC
		public virtual TaskStatus fyq()
		{
			return this.interruptStatus;
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
		public virtual bool jgf()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x0019F3E4 File Offset: 0x0019D5E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public void DoInterrupt(TaskStatus status)
		{
			this.interruptStatus = status;
			BehaviorManager.instance.Interrupt(base.Owner, this, status);
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x0019F3D4 File Offset: 0x0019D5D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.interruptStatus = TaskStatus.Failure;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
		public virtual bool cnv()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x04001043 RID: 4163
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus interruptStatus = TaskStatus.Failure;

		// Token: 0x04001044 RID: 4164
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
