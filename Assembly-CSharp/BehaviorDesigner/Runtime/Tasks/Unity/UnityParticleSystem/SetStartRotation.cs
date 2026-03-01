using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BF RID: 959
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start rotation of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartRotation : Action
	{
		// Token: 0x060040D6 RID: 16598 RVA: 0x001B1B45 File Offset: 0x001AFD45
		public virtual void ion()
		{
			this.targetGameObject = null;
			this.startRotation = 6218f;
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001B1B5E File Offset: 0x001AFD5E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startRotation = 0f;
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001B1B77 File Offset: 0x001AFD77
		public virtual void gwk()
		{
			this.targetGameObject = null;
			this.startRotation = -8434f;
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x001B1B90 File Offset: 0x001AFD90
		public virtual void nvz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x001B1BD0 File Offset: 0x001AFDD0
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

		// Token: 0x060040DC RID: 16604 RVA: 0x001B1C10 File Offset: 0x001AFE10
		public virtual void fkz()
		{
			this.targetGameObject = null;
			this.startRotation = 4612f;
		}

		// Token: 0x060040DD RID: 16605 RVA: 0x001B1C29 File Offset: 0x001AFE29
		public virtual void jie()
		{
			this.targetGameObject = null;
			this.startRotation = 9754f;
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x001B1C44 File Offset: 0x001AFE44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startRotation = this.startRotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x001B1C90 File Offset: 0x001AFE90
		public virtual void guf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x001B1CD0 File Offset: 0x001AFED0
		public virtual void jja()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400137A RID: 4986
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400137B RID: 4987
		[Tooltip("The start rotation of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat startRotation;

		// Token: 0x0400137C RID: 4988
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400137D RID: 4989
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
