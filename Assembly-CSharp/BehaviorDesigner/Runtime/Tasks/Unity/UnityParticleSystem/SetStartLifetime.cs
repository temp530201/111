using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BE RID: 958
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start lifetime of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartLifetime : Action
	{
		// Token: 0x060040CC RID: 16588 RVA: 0x001B196C File Offset: 0x001AFB6C
		public virtual void ifb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x001B19AC File Offset: 0x001AFBAC
		public virtual void cxz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x001B19EC File Offset: 0x001AFBEC
		public virtual void fwo()
		{
			this.targetGameObject = null;
			this.startLifetime = 8177f;
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x001B1A08 File Offset: 0x001AFC08
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startLifetime = this.startLifetime.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x001B1A53 File Offset: 0x001AFC53
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startLifetime = 0f;
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x001B1A6C File Offset: 0x001AFC6C
		public virtual void jfo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x001B1AAC File Offset: 0x001AFCAC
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

		// Token: 0x060040D4 RID: 16596 RVA: 0x001B1AEC File Offset: 0x001AFCEC
		public virtual void lxt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x001B1B2C File Offset: 0x001AFD2C
		public virtual void epq()
		{
			this.targetGameObject = null;
			this.startLifetime = 7889f;
		}

		// Token: 0x04001376 RID: 4982
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001377 RID: 4983
		[Tooltip("The start lifetime of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat startLifetime;

		// Token: 0x04001378 RID: 4984
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001379 RID: 4985
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
