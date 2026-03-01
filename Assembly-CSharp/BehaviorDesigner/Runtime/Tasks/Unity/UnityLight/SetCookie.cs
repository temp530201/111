using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F8 RID: 1016
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the cookie of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCookie : Action
	{
		// Token: 0x06004296 RID: 17046 RVA: 0x001B6438 File Offset: 0x001B4638
		public virtual void bhm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x001B6478 File Offset: 0x001B4678
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x001B64A8 File Offset: 0x001B46A8
		public virtual void jw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x001B64E8 File Offset: 0x001B46E8
		public virtual TaskStatus mec()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycs());
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x001B6516 File Offset: 0x001B4716
		public virtual TaskStatus fiw()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yct());
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x001B6544 File Offset: 0x001B4744
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x001B6584 File Offset: 0x001B4784
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.cookie = null;
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x001B6594 File Offset: 0x001B4794
		public virtual TaskStatus bee()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycu());
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x001B65C2 File Offset: 0x001B47C2
		public virtual TaskStatus lmp()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycv());
				return TaskStatus.Failure;
			}
			this.light.cookie = this.cookie;
			return TaskStatus.Success;
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x001B65F0 File Offset: 0x001B47F0
		public virtual void kyf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x001B6584 File Offset: 0x001B4784
		public virtual void nxx()
		{
			this.targetGameObject = null;
			this.cookie = null;
		}

		// Token: 0x0400144A RID: 5194
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400144B RID: 5195
		[Tooltip("The cookie to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Texture2D cookie;

		// Token: 0x0400144C RID: 5196
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x0400144D RID: 5197
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
