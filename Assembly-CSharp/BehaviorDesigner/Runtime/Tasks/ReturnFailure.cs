using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CA RID: 714
	[TaskDescription("The return failure task will always return failure except when the child task is running.")]
	[TaskIcon("{SkinColor}ReturnFailureIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ReturnFailure : Decorator
	{
		// Token: 0x06003899 RID: 14489 RVA: 0x0019F661 File Offset: 0x0019D861
		public virtual bool cag()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x0019F676 File Offset: 0x0019D876
		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus Decorate(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x0019F661 File Offset: 0x0019D861
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x0019F67F File Offset: 0x0019D87F
		public virtual void dtd(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x0019F688 File Offset: 0x0019D888
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x0019F67F File Offset: 0x0019D87F
		public virtual void kth(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x0019F67F File Offset: 0x0019D87F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x0019F676 File Offset: 0x0019D876
		public virtual TaskStatus dnx(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x0019F67F File Offset: 0x0019D87F
		public virtual void gke(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x0019F676 File Offset: 0x0019D876
		public virtual TaskStatus ohh(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x0019F676 File Offset: 0x0019D876
		public virtual TaskStatus mhd(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x0019F67F File Offset: 0x0019D87F
		public virtual void ica(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x0019F688 File Offset: 0x0019D888
		public virtual void gxv()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x0019F688 File Offset: 0x0019D888
		public virtual void zf()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x0019F661 File Offset: 0x0019D861
		public virtual bool nn()
		{
			return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x0019F688 File Offset: 0x0019D888
		public virtual void oaj()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x0019F676 File Offset: 0x0019D876
		public virtual TaskStatus ti(TaskStatus status)
		{
			if (status == TaskStatus.Success)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x0019F688 File Offset: 0x0019D888
		public virtual void jno()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0400104B RID: 4171
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
