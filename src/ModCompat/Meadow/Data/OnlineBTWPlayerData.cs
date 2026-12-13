using System;
using RainMeadow;
using JetBrains.Annotations;
using UnityEngine;

namespace BeyondTheWest.MeadowCompat.Data;
public class OnlineBTWPlayerData : OnlineEntity.EntityData
{
    [UsedImplicitly]
    public OnlineBTWPlayerData() { }

    public override EntityDataState MakeState(OnlineEntity entity, OnlineResource inResource)
    {
        return new State(entity);
    }

    //-------- State

    public class State : EntityDataState
    {
        //--------- Variables
        [OnlineField(group = "BTWCounter")]
        public ushort dizzy = 0;
        [OnlineField(group = "BTWCounter")]
        public ushort onlineBlind = 0;
        [OnlineField(group = "BTWCounter")]
        public ushort exhausted = 0;
        

        //--------- ctor

        [UsedImplicitly]
        public State() { }
        public State(OnlineEntity onlineEntity)
        {
            if ((onlineEntity as OnlinePhysicalObject)?.apo.realizedObject is not Player player
                || player.GetBTWPlayerData() is not BTWPlayerData bTWPlayerData)
            {
                return;
            }

            dizzy = (ushort)Mathf.Clamp(bTWPlayerData.dizzy, 0, ushort.MaxValue);
            onlineBlind = (ushort)Mathf.Clamp(bTWPlayerData.onlineBlind, 0, ushort.MaxValue);
            exhausted = (ushort)Mathf.Clamp(bTWPlayerData.exhausted, 0, ushort.MaxValue);
        }
        //--------- Functions
        public override void ReadTo(OnlineEntity.EntityData data, OnlineEntity onlineEntity)
        {
            if ((onlineEntity as OnlinePhysicalObject)?.apo.realizedObject is not Player player
                || player.GetBTWPlayerData() is not BTWPlayerData bTWPlayerData)
            {
                return;
            }

            bTWPlayerData.dizzy = dizzy;
            bTWPlayerData.onlineBlind = onlineBlind;
            bTWPlayerData.exhausted = exhausted;
        }
        public override Type GetDataType()
        {
            return typeof(OnlineBTWPlayerData);
        }

    }
}