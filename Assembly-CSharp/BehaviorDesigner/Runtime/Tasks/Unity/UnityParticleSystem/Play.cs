using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003B7 RID: 951
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Play the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Play : Action
	{
		// Token: 0x06004084 RID: 16516 RVA: 0x001B0E70 File Offset: 0x001AF070
		public virtual void ie()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x001B0E7C File Offset: 0x001AF07C
		public virtual void fuj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004086 RID: 16518 RVA: 0x001B0EBC File Offset: 0x001AF0BC
		public virtual void dkr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004087 RID: 16519 RVA: 0x001B0EFC File Offset: 0x001AF0FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.Play();
			return TaskStatus.Success;
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x001B0F24 File Offset: 0x001AF124
		public virtual void gby()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x001B0F64 File Offset: 0x001AF164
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

		// Token: 0x0600408A RID: 16522 RVA: 0x001B0E70 File Offset: 0x001AF070
		public virtual void jou()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x001B0FA4 File Offset: 0x001AF1A4
		public virtual void gma()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x001B0E70 File Offset: 0x001AF070
		public virtual void jbs()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x001B0E70 File Offset: 0x001AF070
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400135B RID: 4955
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400135C RID: 4956
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400135D RID: 4957
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
