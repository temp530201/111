using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem
{
	// Token: 0x020003BC RID: 956
	[TaskCategory("Unity/ParticleSystem")]
	[TaskDescription("Sets the start color of the Particle System.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStartColor : Action
	{
		// Token: 0x060040B5 RID: 16565 RVA: 0x001B15C0 File Offset: 0x001AF7C0
		public virtual void kdi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040B6 RID: 16566 RVA: 0x001B1600 File Offset: 0x001AF800
		public virtual void mxk()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x060040B7 RID: 16567 RVA: 0x001B1600 File Offset: 0x001AF800
		public virtual void bey()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x001B161C File Offset: 0x001AF81C
		public virtual void dyo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x001B165C File Offset: 0x001AF85C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.xzb());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x001B16A8 File Offset: 0x001AF8A8
		public virtual TaskStatus fzb()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yal());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040BB RID: 16571 RVA: 0x001B16F4 File Offset: 0x001AF8F4
		public virtual TaskStatus nsq()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yam());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x001B1740 File Offset: 0x001AF940
		public virtual TaskStatus byu()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yan());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x001B178C File Offset: 0x001AF98C
		public virtual TaskStatus jkl()
		{
			if (this.particleSystem == null)
			{
				Debug.LogWarning(a.yao());
				return TaskStatus.Failure;
			}
			this.particleSystem.main.startColor = this.startColor.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x001B1600 File Offset: 0x001AF800
		public virtual void dgi()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x001B1600 File Offset: 0x001AF800
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x001B17D8 File Offset: 0x001AF9D8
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

		// Token: 0x060040C2 RID: 16578 RVA: 0x001B1600 File Offset: 0x001AF800
		public virtual void liz()
		{
			this.targetGameObject = null;
			this.startColor = Color.white;
		}

		// Token: 0x0400136E RID: 4974
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400136F RID: 4975
		[Tooltip("The start color of the ParticleSystem")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor startColor;

		// Token: 0x04001370 RID: 4976
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private ParticleSystem particleSystem;

		// Token: 0x04001371 RID: 4977
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
