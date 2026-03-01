using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BB RID: 955
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the playback speed of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPlaybackSpeed : Action
	{
		// Token: 0x060040AB RID: 16555 RVA: 0x001B1368 File Offset: 0x001AF568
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

		// Token: 0x060040AC RID: 16556 RVA: 0x001B13A8 File Offset: 0x001AF5A8
		public virtual TaskStatus bwz()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yah());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.simulationSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x001B13F0 File Offset: 0x001AF5F0
		public virtual void ofs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x001B1430 File Offset: 0x001AF630
		public virtual TaskStatus cvh()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yai());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.simulationSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x001B148E File Offset: 0x001AF68E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.playbackSpeed = 1f;
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x001B14A8 File Offset: 0x001AF6A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.simulationSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x001B14F0 File Offset: 0x001AF6F0
		public virtual TaskStatus hqm()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yaj());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.simulationSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x001B1538 File Offset: 0x001AF738
		public virtual void cxh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x001B1578 File Offset: 0x001AF778
		public virtual TaskStatus bvv()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yak());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.simulationSpeed = this.playbackSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0400136A RID: 4970
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400136B RID: 4971
		[Tooltip("The playback speed of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat playbackSpeed = 1f;

		// Token: 0x0400136C RID: 4972
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x0400136D RID: 4973
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
