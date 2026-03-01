using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003AC RID: 940
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stores if the Particle System is emitting particles.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetEnableEmission : Action
	{
		// Token: 0x06004014 RID: 16404 RVA: 0x001AFCCC File Offset: 0x001ADECC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.emission.enabled;
			return TaskStatus.Success;
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x001AFD12 File Offset: 0x001ADF12
		public virtual void lxs()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x001AFD12 File Offset: 0x001ADF12
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x001AFD12 File Offset: 0x001ADF12
		public virtual void jrn()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x001AFD12 File Offset: 0x001ADF12
		public virtual void hdg()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x001AFD12 File Offset: 0x001ADF12
		public virtual void efp()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x001AFD28 File Offset: 0x001ADF28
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

		// Token: 0x04001334 RID: 4916
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001335 RID: 4917
		[Tooltip("Is the Particle System emitting particles?")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;

		// Token: 0x04001336 RID: 4918
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001337 RID: 4919
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
