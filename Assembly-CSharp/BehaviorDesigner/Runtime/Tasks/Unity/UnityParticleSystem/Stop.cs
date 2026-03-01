using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003C4 RID: 964
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stop the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Stop : Action
	{
		// Token: 0x06004109 RID: 16649 RVA: 0x001B2494 File Offset: 0x001B0694
		public virtual void dfj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x001B24D4 File Offset: 0x001B06D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x001B24D4 File Offset: 0x001B06D4
		public virtual void nyh()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x001B24E0 File Offset: 0x001B06E0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x001B2520 File Offset: 0x001B0720
		public virtual TaskStatus ewb()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yax());
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x001B2548 File Offset: 0x001B0748
		public virtual TaskStatus bgk()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yay());
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x001B24D4 File Offset: 0x001B06D4
		public virtual void krv()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x001B2570 File Offset: 0x001B0770
		public virtual TaskStatus ffg()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaz());
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x001B2598 File Offset: 0x001B0798
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x001B24D4 File Offset: 0x001B06D4
		public virtual void jlv()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x001B25C0 File Offset: 0x001B07C0
		public virtual TaskStatus jru()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yba());
				return TaskStatus.Failure;
			}
			this.particleSystem.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x001B24D4 File Offset: 0x001B06D4
		public virtual void deb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400138E RID: 5006
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400138F RID: 5007
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001390 RID: 5008
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
