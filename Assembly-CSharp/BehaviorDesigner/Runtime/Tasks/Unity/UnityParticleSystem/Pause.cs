using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B6 RID: 950
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Pause the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Pause : Action
	{
		// Token: 0x06004077 RID: 16503 RVA: 0x001B0D1C File Offset: 0x001AEF1C
		public virtual void cmh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x001B0D5C File Offset: 0x001AEF5C
		public virtual void lqp()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x001B0D5C File Offset: 0x001AEF5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x001B0D68 File Offset: 0x001AEF68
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

		// Token: 0x0600407B RID: 16507 RVA: 0x001B0D5C File Offset: 0x001AEF5C
		public virtual void lhw()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x001B0DA8 File Offset: 0x001AEFA8
		public virtual TaskStatus ghy()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzy());
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x001B0D5C File Offset: 0x001AEF5C
		public virtual void ngu()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x001B0D5C File Offset: 0x001AEF5C
		public virtual void nfp()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x001B0DD0 File Offset: 0x001AEFD0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x001B0DF8 File Offset: 0x001AEFF8
		public virtual TaskStatus kus()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzz());
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x001B0E20 File Offset: 0x001AF020
		public virtual TaskStatus cyo()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaa());
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x001B0E48 File Offset: 0x001AF048
		public virtual TaskStatus hpy()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yab());
				return TaskStatus.Failure;
			}
			this.particleSystem.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x04001358 RID: 4952
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001359 RID: 4953
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400135A RID: 4954
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
