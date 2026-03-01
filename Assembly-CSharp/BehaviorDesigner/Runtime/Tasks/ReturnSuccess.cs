using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CB RID: 715
	[TaskDescription("The return success task will always return success except when the child task is running.")]
	[TaskIcon("{SkinColor}ReturnSuccessIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ReturnSuccess : Decorator
	{
		// Token: 0x060038AC RID: 14508 RVA: 0x0019F691 File Offset: 0x0019D891
		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Failure)
			{
				return TaskStatus.Success;
			}
			return status;
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x0019F69A File Offset: 0x0019D89A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x0019F6A3 File Offset: 0x0019D8A3
		public virtual void jry(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x0019F6A3 File Offset: 0x0019D8A3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x0019F6A3 File Offset: 0x0019D8A3
		public virtual void bvu(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x0019F6AC File Offset: 0x0019D8AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x0400104C RID: 4172
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
