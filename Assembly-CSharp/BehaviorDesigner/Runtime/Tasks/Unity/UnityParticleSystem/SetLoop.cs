using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B9 RID: 953
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets if the Particle System should loop.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLoop : Action
	{
		// Token: 0x06004097 RID: 16535 RVA: 0x001B1112 File Offset: 0x001AF312
		public virtual void ory()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x001B1128 File Offset: 0x001AF328
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.loop = this.loop.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x001B1112 File Offset: 0x001AF312
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x001B1170 File Offset: 0x001AF370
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

		// Token: 0x0600409C RID: 16540 RVA: 0x001B11B0 File Offset: 0x001AF3B0
		public virtual TaskStatus eah()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yae());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.loop = this.loop.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x001B1112 File Offset: 0x001AF312
		public virtual void vj()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x001B1112 File Offset: 0x001AF312
		public virtual void ddx()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x001B11F8 File Offset: 0x001AF3F8
		public virtual void dst()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x001B1112 File Offset: 0x001AF312
		public virtual void nwf()
		{
			this.targetGameObject = null;
			this.loop = false;
		}

		// Token: 0x04001362 RID: 4962
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001363 RID: 4963
		[Tooltip("Should the ParticleSystem loop?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool loop;

		// Token: 0x04001364 RID: 4964
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001365 RID: 4965
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
