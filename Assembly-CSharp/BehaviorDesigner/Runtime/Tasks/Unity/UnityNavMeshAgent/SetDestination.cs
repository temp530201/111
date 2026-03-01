using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D1 RID: 977
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Sets the destination of the agent in world-space units. Returns Success if the destination is valid.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetDestination : Action
	{
		// Token: 0x06004186 RID: 16774 RVA: 0x001B3588 File Offset: 0x001B1788
		public virtual void bvp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x001B35C8 File Offset: 0x001B17C8
		public virtual TaskStatus cbq()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybm());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.SetDestination(this.destination.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x001B35FF File Offset: 0x001B17FF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.destination = Vector3.zero;
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x001B3618 File Offset: 0x001B1818
		public virtual void eqo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x001B3658 File Offset: 0x001B1858
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.SetDestination(this.destination.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x001B368F File Offset: 0x001B188F
		public virtual TaskStatus dqt()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybn());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.SetDestination(this.destination.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x001B36C8 File Offset: 0x001B18C8
		public virtual void jei()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x001B3708 File Offset: 0x001B1908
		public virtual TaskStatus cjn()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybo());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.SetDestination(this.destination.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x001B3740 File Offset: 0x001B1940
		public virtual void els()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x001B3780 File Offset: 0x001B1980
		public virtual TaskStatus ewt()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybp());
				return TaskStatus.Failure;
			}
			if (!this.navMeshAgent.SetDestination(this.destination.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x001B35FF File Offset: 0x001B17FF
		public virtual void kbn()
		{
			this.targetGameObject = null;
			this.destination = Vector3.zero;
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x001B37B8 File Offset: 0x001B19B8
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

		// Token: 0x040013BE RID: 5054
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013BF RID: 5055
		[SharedRequired]
		[Tooltip("The NavMeshAgent destination")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 destination;

		// Token: 0x040013C0 RID: 5056
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013C1 RID: 5057
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
