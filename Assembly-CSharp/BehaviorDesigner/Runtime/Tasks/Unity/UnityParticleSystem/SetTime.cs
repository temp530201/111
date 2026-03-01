using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003C2 RID: 962
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the time of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetTime : Action
	{
		// Token: 0x060040F2 RID: 16626 RVA: 0x001B208C File Offset: 0x001B028C
		public virtual void gmd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x001B20CC File Offset: 0x001B02CC
		public virtual void blp()
		{
			this.targetGameObject = null;
			this.time = 4447f;
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x001B20E5 File Offset: 0x001B02E5
		public virtual void bdo()
		{
			this.targetGameObject = null;
			this.time = -4672f;
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x001B20FE File Offset: 0x001B02FE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x060040F7 RID: 16631 RVA: 0x001B2118 File Offset: 0x001B0318
		public virtual void loc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040F8 RID: 16632 RVA: 0x001B2158 File Offset: 0x001B0358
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

		// Token: 0x060040F9 RID: 16633 RVA: 0x001B2198 File Offset: 0x001B0398
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.time = this.time.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040FA RID: 16634 RVA: 0x001B21CC File Offset: 0x001B03CC
		public virtual void obh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x001B220C File Offset: 0x001B040C
		public virtual void gkv()
		{
			this.targetGameObject = null;
			this.time = -4643f;
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x001B2228 File Offset: 0x001B0428
		public virtual void lik()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x001B2268 File Offset: 0x001B0468
		public virtual void bwc()
		{
			this.targetGameObject = null;
			this.time = 3531f;
		}

		// Token: 0x04001386 RID: 4998
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001387 RID: 4999
		[Tooltip("The time of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time;

		// Token: 0x04001388 RID: 5000
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001389 RID: 5001
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
