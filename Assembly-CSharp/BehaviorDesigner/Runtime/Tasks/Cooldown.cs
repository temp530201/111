using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C6 RID: 710
	[TaskDescription("Waits the specified duration after the child has completed before returning the child's status of success or failure.")]
	[TaskIcon("{SkinColor}CooldownIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Cooldown : Decorator
	{
		// Token: 0x06003858 RID: 14424 RVA: 0x0019F25F File Offset: 0x0019D45F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus()
		{
			if (!this.CanExecute())
			{
				return TaskStatus.Running;
			}
			return this.executionStatus;
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x0019F271 File Offset: 0x0019D471
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			if (this.cooldownTime == -1f)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x0019F25F File Offset: 0x0019D45F
		public virtual TaskStatus jop()
		{
			if (!this.CanExecute())
			{
				return TaskStatus.Running;
			}
			return this.executionStatus;
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x0019F283 File Offset: 0x0019D483
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.cooldownTime == -1f || this.cooldownTime + this.duration.Value > Time.time;
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x0019F2AD File Offset: 0x0019D4AD
		public virtual TaskStatus jce(TaskStatus status)
		{
			if (status == TaskStatus.Running)
			{
				return status;
			}
			return this.executionStatus;
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x0019F2AD File Offset: 0x0019D4AD
		public virtual TaskStatus cfm(TaskStatus status)
		{
			if (status == TaskStatus.Running)
			{
				return status;
			}
			return this.executionStatus;
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x0019F2DE File Offset: 0x0019D4DE
		public virtual int fpv()
		{
			if (this.cooldownTime == 4184f)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x0019F2F0 File Offset: 0x0019D4F0
		public virtual bool muy()
		{
			return this.cooldownTime == 4167f || this.cooldownTime + this.duration.Value > Time.time;
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x0019F2AD File Offset: 0x0019D4AD
		public virtual TaskStatus olc(TaskStatus status)
		{
			if (status == TaskStatus.Running)
			{
				return status;
			}
			return this.executionStatus;
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x0019F25F File Offset: 0x0019D45F
		public virtual TaskStatus ggc()
		{
			if (!this.CanExecute())
			{
				return TaskStatus.Running;
			}
			return this.executionStatus;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x0019F31A File Offset: 0x0019D51A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.cooldownTime = -1f;
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x0019F25F File Offset: 0x0019D45F
		public virtual TaskStatus ejv()
		{
			if (!this.CanExecute())
			{
				return TaskStatus.Running;
			}
			return this.executionStatus;
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x0019F32E File Offset: 0x0019D52E
		public virtual bool mas()
		{
			return this.cooldownTime == 2889f || this.cooldownTime + this.duration.Value > Time.time;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x0019F2AD File Offset: 0x0019D4AD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			if (status == TaskStatus.Running)
			{
				return status;
			}
			return this.executionStatus;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x0019F358 File Offset: 0x0019D558
		public virtual bool igo()
		{
			return this.cooldownTime == -4008f || this.cooldownTime + this.duration.Value > Time.time;
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x0019F382 File Offset: 0x0019D582
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
			if (this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Success)
			{
				this.cooldownTime = Time.time;
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x0019F2AD File Offset: 0x0019D4AD
		public virtual TaskStatus fdz(TaskStatus status)
		{
			if (status == TaskStatus.Running)
			{
				return status;
			}
			return this.executionStatus;
		}

		// Token: 0x04001040 RID: 4160
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat duration = 2f;

		// Token: 0x04001041 RID: 4161
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;

		// Token: 0x04001042 RID: 4162
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float cooldownTime = -1f;
	}
}
