using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C9 RID: 713
	[TaskDescription("The repeater task will repeat execution of its child task until the child task has been run a specified number of times. It has the option of continuing to execute the child task even if the child task returns a failure.")]
	[TaskIcon("{SkinColor}RepeaterIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Repeater : Decorator
	{
		// Token: 0x06003888 RID: 14472 RVA: 0x0019F446 File Offset: 0x0019D646
		public virtual void mcw()
		{
			this.executionCount = 0;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x0019F458 File Offset: 0x0019D658
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x0019F4B1 File Offset: 0x0019D6B1
		public virtual void rh(TaskStatus childStatus)
		{
			this.executionCount++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x0019F4B1 File Offset: 0x0019D6B1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionCount++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x0019F4C8 File Offset: 0x0019D6C8
		public virtual bool nxf()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x0019F521 File Offset: 0x0019D721
		public virtual void zv()
		{
			this.count = 0;
			this.endOnFailure = true;
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x0019F53C File Offset: 0x0019D73C
		public virtual bool zi()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x0019F446 File Offset: 0x0019D646
		public virtual void fwu()
		{
			this.executionCount = 0;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x0019F4B1 File Offset: 0x0019D6B1
		public virtual void lmc(TaskStatus childStatus)
		{
			this.executionCount++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x0019F521 File Offset: 0x0019D721
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.count = 0;
			this.endOnFailure = true;
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x0019F521 File Offset: 0x0019D721
		public virtual void fqg()
		{
			this.count = 0;
			this.endOnFailure = true;
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x0019F4B1 File Offset: 0x0019D6B1
		public virtual void lva(TaskStatus childStatus)
		{
			this.executionCount++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x0019F598 File Offset: 0x0019D798
		public virtual bool lly()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x0019F446 File Offset: 0x0019D646
		public virtual void lxd()
		{
			this.executionCount = 0;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x0019F5F4 File Offset: 0x0019D7F4
		public virtual bool doe()
		{
			return (this.repeatForever.Value || this.executionCount < this.count.Value) && (!this.endOnFailure.Value || (this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure));
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x0019F446 File Offset: 0x0019D646
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionCount = 0;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04001046 RID: 4166
		[Tooltip("The number of times to repeat the execution of its child task")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt count = 1;

		// Token: 0x04001047 RID: 4167
		[Tooltip("Allows the repeater to repeat forever")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool repeatForever;

		// Token: 0x04001048 RID: 4168
		[Tooltip("Should the task return if the child task returns a failure")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool endOnFailure;

		// Token: 0x04001049 RID: 4169
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int executionCount;

		// Token: 0x0400104A RID: 4170
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
