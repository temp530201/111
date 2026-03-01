using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BA RID: 954
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the max particles of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMaxParticles : Action
	{
		// Token: 0x060040A1 RID: 16545 RVA: 0x001B1238 File Offset: 0x001AF438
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

		// Token: 0x060040A2 RID: 16546 RVA: 0x001B1278 File Offset: 0x001AF478
		public virtual void ckb()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x001B1290 File Offset: 0x001AF490
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.maxParticles = this.maxParticles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x001B1278 File Offset: 0x001AF478
		public virtual void rv()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x001B1278 File Offset: 0x001AF478
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x001B1278 File Offset: 0x001AF478
		public virtual void knk()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x001B1278 File Offset: 0x001AF478
		public virtual void ely()
		{
			this.targetGameObject = null;
			this.maxParticles = 0;
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x001B12D8 File Offset: 0x001AF4D8
		public virtual TaskStatus mmu()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaf());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.maxParticles = this.maxParticles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x001B1320 File Offset: 0x001AF520
		public virtual TaskStatus hyf()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yag());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.maxParticles = this.maxParticles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001366 RID: 4966
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001367 RID: 4967
		[Tooltip("The max particles of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt maxParticles;

		// Token: 0x04001368 RID: 4968
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001369 RID: 4969
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
