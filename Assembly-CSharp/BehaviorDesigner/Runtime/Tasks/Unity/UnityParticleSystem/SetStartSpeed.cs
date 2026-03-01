using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003C1 RID: 961
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start speed of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartSpeed : Action
	{
		// Token: 0x060040EA RID: 16618 RVA: 0x001B1F27 File Offset: 0x001B0127
		public virtual void fge()
		{
			this.targetGameObject = null;
			this.startSpeed = 3193f;
		}

		// Token: 0x060040EC RID: 16620 RVA: 0x001B1F40 File Offset: 0x001B0140
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startSpeed = 0f;
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x001B1F5C File Offset: 0x001B015C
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

		// Token: 0x060040EE RID: 16622 RVA: 0x001B1F9C File Offset: 0x001B019C
		public virtual TaskStatus lsg()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yau());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSpeed = this.startSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040EF RID: 16623 RVA: 0x001B1FE8 File Offset: 0x001B01E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startSpeed = this.startSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x001B2033 File Offset: 0x001B0233
		public virtual void lhj()
		{
			this.targetGameObject = null;
			this.startSpeed = 6676f;
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x001B204C File Offset: 0x001B024C
		public virtual void nyb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001382 RID: 4994
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001383 RID: 4995
		[Tooltip("The start speed of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat startSpeed;

		// Token: 0x04001384 RID: 4996
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001385 RID: 4997
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
