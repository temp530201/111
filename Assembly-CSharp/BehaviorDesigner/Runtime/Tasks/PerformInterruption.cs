using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A0 RID: 672
	[TaskDescription("Perform the actual interruption. This will immediately stop the specified tasks from running and will return success or failure depending on the value of interrupt success.")]
	[TaskIcon("{SkinColor}PerformInterruptionIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class PerformInterruption : Action
	{
		// Token: 0x060035D6 RID: 13782 RVA: 0x00197FA8 File Offset: 0x001961A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.interruptTasks.Length; i++)
			{
				this.interruptTasks[i].DoInterrupt(this.interruptSuccess.Value ? TaskStatus.Success : TaskStatus.Failure);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x00197FE7 File Offset: 0x001961E7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x00197FE7 File Offset: 0x001961E7
		public virtual void gfp()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x00197FE7 File Offset: 0x001961E7
		public virtual void mhm()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x00197FE7 File Offset: 0x001961E7
		public virtual void ibj()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x00197FE7 File Offset: 0x001961E7
		public virtual void cej()
		{
			this.interruptTasks = null;
			this.interruptSuccess = false;
		}

		// Token: 0x04000FB0 RID: 4016
		[Tooltip("The list of tasks to interrupt. Can be any number of tasks")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Interrupt[] interruptTasks;

		// Token: 0x04000FB1 RID: 4017
		[Tooltip("When we interrupt the task should we return a task status of success?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool interruptSuccess;
	}
}
