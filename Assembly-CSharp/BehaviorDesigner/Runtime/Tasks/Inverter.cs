using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C8 RID: 712
	[TaskDescription("The inverter task will invert the return value of the child task after it has finished executing. If the child returns success, the inverter task will return failure. If the child returns failure, the inverter task will return success.")]
	[TaskIcon("{SkinColor}InverterIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Inverter : Decorator
	{
		// Token: 0x0600387C RID: 14460 RVA: 0x0019F408 File Offset: 0x0019D608
		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			if (status == TaskStatus.Failure)
			{
				return TaskStatus.Success;
			}
			return status;
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x0019F41F File Offset: 0x0019D61F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x0019F428 File Offset: 0x0019D628
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x0019F43D File Offset: 0x0019D63D
		public virtual void fyt()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x0019F428 File Offset: 0x0019D628
		public virtual bool ue()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x0019F428 File Offset: 0x0019D628
		public virtual bool izw()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x0019F43D File Offset: 0x0019D63D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x0019F41F File Offset: 0x0019D61F
		public virtual void wt(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x0019F41F File Offset: 0x0019D61F
		public virtual void dlv(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x0019F41F File Offset: 0x0019D61F
		public virtual void bzo(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x0019F41F File Offset: 0x0019D61F
		public virtual void fu(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x04001045 RID: 4165
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
