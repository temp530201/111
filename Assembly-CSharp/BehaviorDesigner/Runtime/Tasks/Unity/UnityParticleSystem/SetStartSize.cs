using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003C0 RID: 960
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start size of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartSize : Action
	{
		// Token: 0x060040E1 RID: 16609 RVA: 0x001B1D10 File Offset: 0x001AFF10
		public virtual void mpz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x001B1D50 File Offset: 0x001AFF50
		public virtual TaskStatus hso()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaq());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x001B1D9C File Offset: 0x001AFF9C
		public virtual TaskStatus mxk()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yar());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040E4 RID: 16612 RVA: 0x001B1DE8 File Offset: 0x001AFFE8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x001B1E34 File Offset: 0x001B0034
		public virtual TaskStatus iuk()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yas());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x001B1E80 File Offset: 0x001B0080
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

		// Token: 0x060040E8 RID: 16616 RVA: 0x001B1EC0 File Offset: 0x001B00C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startSize = 0f;
		}

		// Token: 0x060040E9 RID: 16617 RVA: 0x001B1EDC File Offset: 0x001B00DC
		public virtual TaskStatus ich()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yat());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSize = this.startSize.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0400137E RID: 4990
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400137F RID: 4991
		[Tooltip("The start size of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat startSize;

		// Token: 0x04001380 RID: 4992
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001381 RID: 4993
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
