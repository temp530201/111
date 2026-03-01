using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AC RID: 684
	[TaskDescription("Wait a specified amount of time. The task will return running until the task is done waiting. It will return success after the wait time has elapsed.")]
	[TaskIcon("{SkinColor}WaitIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Wait : Action
	{
		// Token: 0x06003665 RID: 13925 RVA: 0x0019A9E3 File Offset: 0x00198BE3
		public virtual void ivl()
		{
			this.waitTime = -8410f;
			this.randomWait = false;
			this.randomWaitMin = 1044f;
			this.randomWaitMax = 2727f;
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x0019AA21 File Offset: 0x00198C21
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.startTime + this.waitDuration < Time.time)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x0019AA3A File Offset: 0x00198C3A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.waitTime = 1f;
			this.randomWait = false;
			this.randomWaitMin = 1f;
			this.randomWaitMax = 1f;
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x0019AA78 File Offset: 0x00198C78
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnPause(bool paused)
		{
			if (paused)
			{
				this.pauseTime = Time.time;
				return;
			}
			this.startTime += Time.time - this.pauseTime;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0019AAA4 File Offset: 0x00198CA4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.startTime = Time.time;
			if (this.randomWait.Value)
			{
				this.waitDuration = global::UnityEngine.Random.Range(this.randomWaitMin.Value, this.randomWaitMax.Value);
				return;
			}
			this.waitDuration = this.waitTime.Value;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x0019AB4B File Offset: 0x00198D4B
		public virtual void fvt()
		{
			this.waitTime = -4213f;
			this.randomWait = false;
			this.randomWaitMin = -5245f;
			this.randomWaitMax = -6f;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x0019AB89 File Offset: 0x00198D89
		public virtual void klz()
		{
			this.waitTime = -56f;
			this.randomWait = false;
			this.randomWaitMin = -3550f;
			this.randomWaitMax = -1183f;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x0019ABC7 File Offset: 0x00198DC7
		public virtual void nxx()
		{
			this.waitTime = 3155f;
			this.randomWait = false;
			this.randomWaitMin = 693f;
			this.randomWaitMax = -5252f;
		}

		// Token: 0x04000FE4 RID: 4068
		[Tooltip("The amount of time to wait")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat waitTime = 1f;

		// Token: 0x04000FE5 RID: 4069
		[Tooltip("Should the wait be randomized?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool randomWait = false;

		// Token: 0x04000FE6 RID: 4070
		[Tooltip("The minimum wait time if random wait is enabled")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat randomWaitMin = 1f;

		// Token: 0x04000FE7 RID: 4071
		[Tooltip("The maximum wait time if random wait is enabled")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat randomWaitMax = 1f;

		// Token: 0x04000FE8 RID: 4072
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float waitDuration;

		// Token: 0x04000FE9 RID: 4073
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float startTime;

		// Token: 0x04000FEA RID: 4074
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private float pauseTime;
	}
}
