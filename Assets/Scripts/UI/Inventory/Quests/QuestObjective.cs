using System;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using UnityEngine;

[Serializable]
public abstract class QuestObjective
{
    public string Description;
    public bool StopAtThisObjective;
    public bool StayCompleted;
    public bool isComplete;
    public int ObjectiveIDCollection;
    public string flagCompleteOverride;
    
    public bool ObjectiveComplete()
    {
        if (isComplete)
            return true;

        bool result = CheckObjectiveComplete();
        if (!flagCompleteOverride.IsNullOrEmpty() && FlagManager.Get_Flag_Value(flagCompleteOverride))
        {
            result = true;
        }
        if (result && StayCompleted)
        {
            isComplete = true;
        }
        return result;
    }

    protected abstract bool CheckObjectiveComplete();
}
