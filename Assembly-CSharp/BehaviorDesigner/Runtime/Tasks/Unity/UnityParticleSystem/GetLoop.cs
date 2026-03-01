using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003AD RID: 941
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stores if the Particle System should loop.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetLoop : Action
	{
		// Token: 0x0600401C RID: 16412 RVA: 0x001AFD68 File Offset: 0x001ADF68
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

		// Token: 0x0600401D RID: 16413 RVA: 0x001AFDA8 File Offset: 0x001ADFA8
		public virtual TaskStatus gdp()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzf());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.loop;
			return TaskStatus.Success;
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x001AFDF0 File Offset: 0x001ADFF0
		public virtual TaskStatus mom()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzg());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.loop;
			return TaskStatus.Success;
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x001AFE36 File Offset: 0x001AE036
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x001AFE4C File Offset: 0x001AE04C
		public virtual TaskStatus cda()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzh());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.loop;
			return TaskStatus.Success;
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x001AFE36 File Offset: 0x001AE036
		public virtual void ksm()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x001AFE94 File Offset: 0x001AE094
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.loop;
			return TaskStatus.Success;
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x001AFE36 File Offset: 0x001AE036
		public virtual void mxj()
		{
			this.targetGameObject = null;
			this.storeResult = false;
		}

		// Token: 0x06004025 RID: 16421 RVA: 0x001AFEDC File Offset: 0x001AE0DC
		public virtual TaskStatus lah()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzi());
				return TaskStatus.Failure;
			}
			this.storeResult.Value = this.particleSystem.main.loop;
			return TaskStatus.Success;
		}

		// Token: 0x04001338 RID: 4920
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001339 RID: 4921
		[Tooltip("Should the ParticleSystem loop?")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;

		// Token: 0x0400133A RID: 4922
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400133B RID: 4923
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
