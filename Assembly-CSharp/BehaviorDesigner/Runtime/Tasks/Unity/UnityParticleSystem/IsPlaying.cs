using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B4 RID: 948
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Is the Particle System playing?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsPlaying : Conditional
	{
		// Token: 0x06004064 RID: 16484 RVA: 0x001B0A68 File Offset: 0x001AEC68
		public virtual TaskStatus bye()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzv());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPlaying)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x001B0A94 File Offset: 0x001AEC94
		public virtual void hjw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x001B0AD4 File Offset: 0x001AECD4
		public virtual void oy()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x001B0AE0 File Offset: 0x001AECE0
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

		// Token: 0x06004069 RID: 16489 RVA: 0x001B0AD4 File Offset: 0x001AECD4
		public virtual void kpt()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x001B0B20 File Offset: 0x001AED20
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPlaying)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x001B0B4C File Offset: 0x001AED4C
		public virtual TaskStatus dgq()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzw());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPlaying)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x001B0AD4 File Offset: 0x001AECD4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001352 RID: 4946
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001353 RID: 4947
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001354 RID: 4948
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
