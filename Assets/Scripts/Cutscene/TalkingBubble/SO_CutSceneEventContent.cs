using System.Collections.Generic;
using UnityEngine;

[System.Flags]
public enum CUTSCENETYPE
{
    NONE = 0,
    TEXT = 1 << 0,
    ANIMATION = 1 << 1,//Custome anim clip(buggy af)
    POPIN = 1 << 2,//Object pop in
    PARTICLE_EFFECT = 1 << 3,//play particle effects
    CAMSHAKE = 1 << 4,//Shake cam
    DESTROY_BOSS = 1 << 5,//Destroy game object(usually a boss object)
    FADE_IN_CANVAS_RING = 1 << 6,//Create tunnel vision effect
    REMOVE_CANVAS_RING = 1 << 7,//Remove tunnel vision effect
    DELAY = 1 << 8,//Delay cutscene
    FADE_IN_OUT = 1 << 9,//Whole screen fade in/out effect
    ZOOM_IN_OUT = 1 << 10,//Zoom in to game object
    TEXT_FLY_IN = 1 <<11//Text fly in

}
public enum FOCUS_TYPE
{
    CIRCLE,
    ARROW,
    DOUBLE_ARROW
}



[CreateAssetMenu(fileName = "SO_CutSceneEvent", menuName = "Cutscene/SO_CutSceneEvent")]
public class SO_CutSceneEventContent : ScriptableObject
{

    public CUTSCENETYPE type;

    [Header("TEXTINTRO")]
    public string _speakerName;
    public string _speakerTagLine;
    [Header("TEXTDIALOUGE")]
    [TextArea(3, 10)]
    public List<string> _dialougeTexts = new();
    public bool _freezeGame;
    public TEXTBOX_TYPE TEXTBOX_TYPE;
    [Header("TEXTFLYIN")]
    [SerializeField] FLY_IN_DIRECTION _flyInDirection;
    [SerializeField] FLY_OUT_DIRECTION _flyOutDirection;

    [Header("ANIMATION")]
    public float _animDuration;

    [Header("POINT_OF_FOCUS")]
    public FOCUS_TYPE _focusType;

    [Header("POPIN")]
    public AnimationCurve _popInEffectLerp;
    public float _startScaleMultiplier;
    public float _endScaleMultiplier;
    public float _animationPopInDuration;

    [Header("PARTICLE_EFFECT")]
    public GameObject _particleEffectPrefab;

    [Header("CAM_SHAKE")]
    public float _duration;
    public float _trauma;

    [Header("RING_CANVAS")]
    public AnimationCurve _ringAnim;
    public float _animationFadeInDuration;
    public float _startAlpha;
    public float _endAlpha;

    [Header("MISC")]
    public float _timeDelay;

    [Header("FADE_TO_BLACK")]
    public AnimationCurve _FadeAnim;
    public float _Fadetime;
    public float _startFadeAlpha;
    public float _endFadeAlpha;
    
}
