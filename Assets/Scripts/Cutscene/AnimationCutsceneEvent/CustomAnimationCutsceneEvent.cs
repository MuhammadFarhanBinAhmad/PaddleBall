using System.Collections;
using UnityEngine;

public class CustomAnimationCutsceneEvent : BaseCutsceneEvent
{
    public override void EndEvent()
    {
        NotifyFinished();
    }

    public override void ExecuteEvent()
    {
        StartCoroutine(PlayEvent());
    }

    IEnumerator PlayEvent()
    {
        print("Start custom ANImation");
        yield return new WaitForSeconds(_content._animDuration);
        EndEvent();
    }

}
