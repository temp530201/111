using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B0 RID: 944
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Stores the playback speed of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetPlaybackSpeed : Action
	{
		// Token: 0x06004038 RID: 16440 RVA: 0x001B02F4 File Offset: 0x001AE4F4
		public virtual TaskStatus hii()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzn());
				return TaskStatus.Failure;
			}
			ParticleSystem.MainModule main = this.particleSystem.main;
			this.storeResult.Value = main.simulationSpeed;
			return TaskStatus.Success;
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x001B033A File Offset: 0x001AE53A
		public virtual void nqd()
		{
			this.targetGameObject = null;
			this.storeResult = 6786f;
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x001B0353 File Offset: 0x001AE553
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeResult = 0f;
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x001B036C File Offset: 0x001AE56C
		public virtual TaskStatus hud()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzo());
				return TaskStatus.Failure;
			}
			ParticleSystem.MainModule main = this.particleSystem.main;
			this.storeResult.Value = main.simulationSpeed;
			return TaskStatus.Success;
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x001B03B4 File Offset: 0x001AE5B4
		public virtual void iol()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x001B03F4 File Offset: 0x001AE5F4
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

		// Token: 0x0600403F RID: 16447 RVA: 0x001B0434 File Offset: 0x001AE634
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			ParticleSystem.MainModule main = this.particleSystem.main;
			this.storeResult.Value = main.simulationSpeed;
			return TaskStatus.Success;
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x001B047C File Offset: 0x001AE67C
		public virtual void fpz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x001B04BC File Offset: 0x001AE6BC
		public virtual TaskStatus hjg()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzp());
				return TaskStatus.Failure;
			}
			ParticleSystem.MainModule main = this.particleSystem.main;
			this.storeResult.Value = main.simulationSpeed;
			return TaskStatus.Success;
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x001B0504 File Offset: 0x001AE704
		public virtual void ti()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001344 RID: 4932
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001345 RID: 4933
		[Tooltip("The playback speed of the ParticleSystem")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;

		// Token: 0x04001346 RID: 4934
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001347 RID: 4935
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
