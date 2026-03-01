using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B8 RID: 952
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Enables or disables the Particle System emission.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetEnableEmission : Action
	{
		// Token: 0x0600408F RID: 16527 RVA: 0x001B0FE4 File Offset: 0x001AF1E4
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

		// Token: 0x06004090 RID: 16528 RVA: 0x001B1024 File Offset: 0x001AF224
		public virtual void dgy()
		{
			this.targetGameObject = null;
			this.enable = false;
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x001B103C File Offset: 0x001AF23C
		public virtual TaskStatus cpn()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yac());
				return TaskStatus.Failure;
			}
			this.particleSystem.emission.enabled = this.enable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x001B1084 File Offset: 0x001AF284
		public virtual TaskStatus kfz()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yad());
				return TaskStatus.Failure;
			}
			this.particleSystem.emission.enabled = this.enable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x001B1024 File Offset: 0x001AF224
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.enable = false;
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x001B10CC File Offset: 0x001AF2CC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.emission.enabled = this.enable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x001B1024 File Offset: 0x001AF224
		public virtual void ffp()
		{
			this.targetGameObject = null;
			this.enable = false;
		}

		// Token: 0x0400135E RID: 4958
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400135F RID: 4959
		[Tooltip("Enable the ParticleSystem emissions?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool enable;

		// Token: 0x04001360 RID: 4960
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001361 RID: 4961
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
