using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D0 RID: 976
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Sets the maximum turning speed in (deg/s) while following a path. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAngularSpeed : Action
	{
		// Token: 0x0600417E RID: 16766 RVA: 0x001B3408 File Offset: 0x001B1608
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x001B3448 File Offset: 0x001B1648
		public virtual void lgi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x001B3488 File Offset: 0x001B1688
		public virtual TaskStatus eky()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybl());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.angularSpeed = this.angularSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x001B34BC File Offset: 0x001B16BC
		public virtual void npg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004182 RID: 16770 RVA: 0x001B34FC File Offset: 0x001B16FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularSpeed = 0f;
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x001B3515 File Offset: 0x001B1715
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.angularSpeed = this.angularSpeed.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x001B3548 File Offset: 0x001B1748
		public virtual void bbb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040013BA RID: 5050
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013BB RID: 5051
		[Tooltip("The NavMeshAgent angular speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat angularSpeed;

		// Token: 0x040013BC RID: 5052
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013BD RID: 5053
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
