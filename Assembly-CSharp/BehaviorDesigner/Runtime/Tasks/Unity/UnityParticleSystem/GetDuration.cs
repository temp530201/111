using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003AB RID: 939
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stores the duration of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetDuration : Action
	{
		// Token: 0x06004005 RID: 16389 RVA: 0x001AF9E8 File Offset: 0x001ADBE8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x06004006 RID: 16390 RVA: 0x001AFA04 File Offset: 0x001ADC04
		public virtual void mmg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004007 RID: 16391 RVA: 0x001AFA44 File Offset: 0x001ADC44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.duration;
			return TaskStatus.Success;
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x001AFA8C File Offset: 0x001ADC8C
		public virtual TaskStatus bxm()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzc());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.duration;
			return TaskStatus.Success;
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x001AFAD2 File Offset: 0x001ADCD2
		public virtual void nup()
		{
			this.targetGameObject = null;
			this.storeResult = -3733f;
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x001AFAEC File Offset: 0x001ADCEC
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

		// Token: 0x0600400C RID: 16396 RVA: 0x001AFB2C File Offset: 0x001ADD2C
		public virtual void fe()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x001AFB6C File Offset: 0x001ADD6C
		public virtual TaskStatus gc()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzd());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.duration;
			return TaskStatus.Success;
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x001AFBB4 File Offset: 0x001ADDB4
		public virtual TaskStatus hnz()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xze());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.duration;
			return TaskStatus.Success;
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x001AFBFC File Offset: 0x001ADDFC
		public virtual void jmy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x001AFC3C File Offset: 0x001ADE3C
		public virtual void lgy()
		{
			this.targetGameObject = null;
			this.storeResult = -3743f;
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x001AFC55 File Offset: 0x001ADE55
		public virtual void fpe()
		{
			this.targetGameObject = null;
			this.storeResult = -6149f;
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x001AFC70 File Offset: 0x001ADE70
		public virtual void hur()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x001AFCB0 File Offset: 0x001ADEB0
		public virtual void fyj()
		{
			this.targetGameObject = null;
			this.storeResult = 4730f;
		}

		// Token: 0x04001330 RID: 4912
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001331 RID: 4913
		[Tooltip("The duration of the ParticleSystem")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;

		// Token: 0x04001332 RID: 4914
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001333 RID: 4915
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
