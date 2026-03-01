using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BD RID: 957
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start delay of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartDelay : Action
	{
		// Token: 0x060040C3 RID: 16579 RVA: 0x001B1818 File Offset: 0x001AFA18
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

		// Token: 0x060040C4 RID: 16580 RVA: 0x001B1858 File Offset: 0x001AFA58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startDelay = this.startDelay.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x001B18A3 File Offset: 0x001AFAA3
		public virtual void lum()
		{
			this.targetGameObject = null;
			this.startDelay = 5960f;
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x001B18BC File Offset: 0x001AFABC
		public virtual void csq()
		{
			this.targetGameObject = null;
			this.startDelay = -6295f;
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x001B18D5 File Offset: 0x001AFAD5
		public virtual void dzp()
		{
			this.targetGameObject = null;
			this.startDelay = 4022f;
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x001B18EE File Offset: 0x001AFAEE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startDelay = 0f;
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x001B1908 File Offset: 0x001AFB08
		public virtual TaskStatus ccy()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yap());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startDelay = this.startDelay.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x001B1953 File Offset: 0x001AFB53
		public virtual void kft()
		{
			this.targetGameObject = null;
			this.startDelay = -1520f;
		}

		// Token: 0x04001372 RID: 4978
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001373 RID: 4979
		[Tooltip("The start delay of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat startDelay;

		// Token: 0x04001374 RID: 4980
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001375 RID: 4981
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
