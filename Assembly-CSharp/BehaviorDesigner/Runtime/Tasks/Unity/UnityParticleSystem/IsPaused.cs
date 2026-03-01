using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B3 RID: 947
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Is the Particle System paused?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsPaused : Conditional
	{
		// Token: 0x06004056 RID: 16470 RVA: 0x001B086D File Offset: 0x001AEA6D
		public virtual TaskStatus iwt()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzs());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPaused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x001B0899 File Offset: 0x001AEA99
		public virtual void ctd()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x001B08A4 File Offset: 0x001AEAA4
		public virtual void dts()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x001B08E4 File Offset: 0x001AEAE4
		public virtual void du()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x001B0899 File Offset: 0x001AEA99
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x001B0924 File Offset: 0x001AEB24
		public virtual void cjs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x001B0964 File Offset: 0x001AEB64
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

		// Token: 0x0600405E RID: 16478 RVA: 0x001B09A4 File Offset: 0x001AEBA4
		public virtual TaskStatus kwa()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzt());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPaused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x001B0899 File Offset: 0x001AEA99
		public virtual void fbz()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x001B0899 File Offset: 0x001AEA99
		public virtual void izx()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x001B09D0 File Offset: 0x001AEBD0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPaused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x001B09FC File Offset: 0x001AEBFC
		public virtual TaskStatus kvo()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzu());
				return TaskStatus.Failure;
			}
			if (!this.particleSystem.isPaused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x001B0A28 File Offset: 0x001AEC28
		public virtual void ioj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400134F RID: 4943
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001350 RID: 4944
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001351 RID: 4945
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
