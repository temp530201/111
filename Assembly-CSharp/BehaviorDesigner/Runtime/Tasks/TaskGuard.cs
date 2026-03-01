using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CC RID: 716
	[TaskDescription("The task guard task is similar to a semaphore in multithreaded programming. The task guard task is there to ensure a limited resource is not being overused. \n\nFor example, you may place a task guard above a task that plays an animation. Elsewhere within your behavior tree you may also have another task that plays a different animation but uses the same bones for that animation. Because of this you don't want that animation to play twice at the same time. Placing a task guard will let you specify how many times a particular task can be accessed at the same time.\n\nIn the previous animation task example you would specify an access count of 1. With this setup the animation task can be only controlled by one task at a time. If the first task is playing the animation and a second task wants to control the animation as well, it will either have to wait or skip over the task completely.")]
	[TaskIcon("{SkinColor}TaskGuardIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class TaskGuard : Decorator
	{
		// Token: 0x060038B3 RID: 14515 RVA: 0x0019F6C4 File Offset: 0x0019D8C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildStarted()
		{
			this.executingTasks++;
			this.executing = true;
			for (int i = 0; i < this.linkedTaskGuards.Length; i++)
			{
				this.linkedTaskGuards[i].taskExecuting(true);
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x0019F708 File Offset: 0x0019D908
		public virtual void eht()
		{
			if (this.executing)
			{
				this.executingTasks--;
				for (int i = 0; i < this.linkedTaskGuards.Length; i++)
				{
					this.linkedTaskGuards[i].taskExecuting(false);
				}
				this.executing = false;
			}
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x0019F753 File Offset: 0x0019D953
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executingTasks < this.maxTaskAccessCount.Value && !this.executing;
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x0019F774 File Offset: 0x0019D974
		public virtual void lwj()
		{
			if (this.executing)
			{
				this.executingTasks--;
				for (int i = 0; i < this.linkedTaskGuards.Length; i++)
				{
					this.linkedTaskGuards[i].taskExecuting(false);
				}
				this.executing = false;
			}
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x0019F7C0 File Offset: 0x0019D9C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.executing)
			{
				this.executingTasks--;
				for (int i = 0; i < this.linkedTaskGuards.Length; i++)
				{
					this.linkedTaskGuards[i].taskExecuting(false);
				}
				this.executing = false;
			}
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x0019F80B File Offset: 0x0019DA0B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public void taskExecuting(bool increase)
		{
			this.executingTasks += (increase ? 1 : (-1));
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x0019F821 File Offset: 0x0019DA21
		public virtual void dgj()
		{
			this.maxTaskAccessCount = null;
			this.linkedTaskGuards = null;
			this.waitUntilTaskAvailable = true;
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x0019F753 File Offset: 0x0019D953
		public virtual bool boe()
		{
			return this.executingTasks < this.maxTaskAccessCount.Value && !this.executing;
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x0019F83D File Offset: 0x0019DA3D
		public virtual TaskStatus lxo(TaskStatus status)
		{
			if (this.executing || !this.waitUntilTaskAvailable.Value)
			{
				return status;
			}
			return TaskStatus.Running;
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x0019F80B File Offset: 0x0019DA0B
		public void moz(bool increase)
		{
			this.executingTasks += (increase ? 1 : (-1));
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x0019F80B File Offset: 0x0019DA0B
		public void dxk(bool increase)
		{
			this.executingTasks += (increase ? 1 : (-1));
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x0019F80B File Offset: 0x0019DA0B
		public void efh(bool increase)
		{
			this.executingTasks += (increase ? 1 : (-1));
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x0019F753 File Offset: 0x0019D953
		public virtual bool muf()
		{
			return this.executingTasks < this.maxTaskAccessCount.Value && !this.executing;
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x0019F83D File Offset: 0x0019DA3D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			if (this.executing || !this.waitUntilTaskAvailable.Value)
			{
				return status;
			}
			return TaskStatus.Running;
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x0019F80B File Offset: 0x0019DA0B
		public void gdu(bool increase)
		{
			this.executingTasks += (increase ? 1 : (-1));
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x0019F821 File Offset: 0x0019DA21
		public virtual void eba()
		{
			this.maxTaskAccessCount = null;
			this.linkedTaskGuards = null;
			this.waitUntilTaskAvailable = true;
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x0019F821 File Offset: 0x0019DA21
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.maxTaskAccessCount = null;
			this.linkedTaskGuards = null;
			this.waitUntilTaskAvailable = true;
		}

		// Token: 0x0400104D RID: 4173
		[Tooltip("The number of times the child tasks can be accessed by parallel tasks at once")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt maxTaskAccessCount;

		// Token: 0x0400104E RID: 4174
		[Tooltip("The linked tasks that also guard a task. If the task guard is not linked against any other tasks it doesn't have much purpose. Marked as LinkedTask to ensure all tasks linked are linked to the same set of tasks")]
		[LinkedTask]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public TaskGuard[] linkedTaskGuards;

		// Token: 0x0400104F RID: 4175
		[Tooltip("If true the task will wait until the child task is available. If false then any unavailable child tasks will be skipped over")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool waitUntilTaskAvailable;

		// Token: 0x04001050 RID: 4176
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int executingTasks;

		// Token: 0x04001051 RID: 4177
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool executing;
	}
}
