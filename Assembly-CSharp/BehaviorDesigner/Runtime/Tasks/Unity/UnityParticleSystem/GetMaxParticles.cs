using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003AE RID: 942
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stores the max particles of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMaxParticles : Action
	{
		// Token: 0x06004026 RID: 16422 RVA: 0x001AFF24 File Offset: 0x001AE124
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

		// Token: 0x06004027 RID: 16423 RVA: 0x001AFF64 File Offset: 0x001AE164
		public virtual TaskStatus cju()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzj());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.main.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x001AFFAC File Offset: 0x001AE1AC
		public virtual TaskStatus lqk()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzk());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.main.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x001AFFF4 File Offset: 0x001AE1F4
		public virtual TaskStatus jdq()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzl());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.main.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x001B003C File Offset: 0x001AE23C
		public virtual void csh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x001B007C File Offset: 0x001AE27C
		public virtual void ns()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x001B00BC File Offset: 0x001AE2BC
		public virtual void eqj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x001B00FC File Offset: 0x001AE2FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x001B0118 File Offset: 0x001AE318
		public virtual TaskStatus glt()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzm());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.main.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x001B0160 File Offset: 0x001AE360
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = (float)this.particleSystem.main.maxParticles;
			return TaskStatus.Success;
		}

		// Token: 0x0400133C RID: 4924
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400133D RID: 4925
		[Tooltip("The max particles of the ParticleSystem")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;

		// Token: 0x0400133E RID: 4926
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400133F RID: 4927
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
