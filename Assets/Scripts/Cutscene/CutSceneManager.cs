using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BOSSCUTSCENETOPLAY
{
    INTRO,
    DEFEATBOSS,
    GAMEOVER
}
public  class CutSceneManager : MonoBehaviour
{
    EpisodeTitleCardUI _episodeTitleCardUI;
    PaddleBallShooter _paddleBallShooter;
    PaddleMovement _paddleMovement;
    BallDirectionArrow _ballDirectionArrow;
    PaddleVacoom _paddleVacoom;
    BrickGenerator _brickGenerator;
    TimeManager _timeManager;
    [SerializeField] Ball _ball;

    public List<SO_CutSceneEventContent> _cutSceneEvent = new List<SO_CutSceneEventContent>();
    [SerializeField]GameObject _currentBossObject;

    //[Header("Tutorial")]
    Action _onTutorialCutsceneComplete;
    bool _isPlayingTutorialCutscene;

    [Header("EventType")]
    [SerializeField] TalkingBubbleCutsceneEvent _dialougeEvent;
    [SerializeField] PopInCutSceneEvent _popInCutSceneEvent;
    [SerializeField] ParticleEffectCutsceneEvent _particleEffectCutsceneEvent;
    [SerializeField] CamShakeCutSceneEvent _camshakeCutSceneEvent;
    [SerializeField] DestroyBossCutsceneEvent _destryoBossCutSceneEvent;
    [SerializeField] FadeInCanvasBlackRingEventCutScene _FadeInCanvasBlackRingEventCutScene;
    [SerializeField] FadeInOutScreenEventCutScene _FadeInOutScreenEventCutScene;
    [SerializeField] ZoomInOutCamEvent _zoomInOutEventCutScene;
    [SerializeField] TextSlideInEffect _textSlideInEffectCutScene;
    [SerializeField] CustomAnimationCutsceneEvent _customAnimationCutsceneEvent;

    BaseCutsceneEvent _currentEvent;
    [SerializeField] int _cutSceneIndex;


    public Action<bool> _setBoolOnStartCutScene;
    public Action<bool> _setBoolOnEndCutScene;
    private bool _skipRequested;

    public Action _onStartCutScene;
    public Action _onEndBossCutScene;

    [SerializeField]int _activeCutsceneEventCount;

    BOSSCUTSCENETOPLAY _cutsceneToPlay;

    private void Awake()
    {
        _episodeTitleCardUI = FindAnyObjectByType<EpisodeTitleCardUI>();
        _paddleBallShooter = FindAnyObjectByType<PaddleBallShooter>();
        _paddleMovement = FindAnyObjectByType<PaddleMovement>();
        _ballDirectionArrow = FindAnyObjectByType<BallDirectionArrow>();
        _paddleVacoom = FindAnyObjectByType<PaddleVacoom>();
        _brickGenerator = FindAnyObjectByType<BrickGenerator>();
        _timeManager = FindAnyObjectByType<TimeManager>();
    }
    private void Start()
    {
        _onStartCutScene += _ball.ResettingBall;

        _setBoolOnStartCutScene += _paddleBallShooter.DisableShoot;
        _setBoolOnStartCutScene += _paddleMovement.DisblePaddleMovement;
        _setBoolOnStartCutScene += _ballDirectionArrow.DisableArrow;
        _setBoolOnStartCutScene += _paddleVacoom.DisableVacoom;

        _setBoolOnEndCutScene += _paddleBallShooter.DisableShoot;
        _setBoolOnEndCutScene += _paddleMovement.DisblePaddleMovement;
        _setBoolOnEndCutScene += _ballDirectionArrow.DisableArrow;
        _setBoolOnEndCutScene += _paddleVacoom.DisableVacoom;

        _onEndBossCutScene += _episodeTitleCardUI.PlayBossDefeatTitleCardAnim;
    }
    private void OnDestroy()
    {
        _onStartCutScene -= _ball.ResettingBall;

        _setBoolOnStartCutScene -= _paddleBallShooter.DisableShoot;
        _setBoolOnStartCutScene -= _paddleMovement.DisblePaddleMovement;
        _setBoolOnStartCutScene -= _ballDirectionArrow.DisableArrow;
        _setBoolOnStartCutScene -= _paddleVacoom.DisableVacoom;

        _setBoolOnEndCutScene -= _paddleBallShooter.DisableShoot;
        _setBoolOnEndCutScene -= _paddleMovement.DisblePaddleMovement;
        _setBoolOnEndCutScene -= _ballDirectionArrow.DisableArrow;
        _setBoolOnEndCutScene -= _paddleVacoom.DisableVacoom;

        _onEndBossCutScene -= _episodeTitleCardUI.PlayBossDefeatTitleCardAnim;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            SkipCutscene();
    }
    public void StartCutScene()
    {
        _skipRequested = false;
        SetUpEvent();
        _setBoolOnStartCutScene?.Invoke(true);
        _onStartCutScene?.Invoke();
    }
    public void EventEnded()
    {
        _cutSceneIndex++;

        if (_cutSceneIndex < _cutSceneEvent.Count)
        {
            SetUpEvent();
            return;
        }

        // --------------------------------------------
        // Tutorial cutscene
        // --------------------------------------------

        if (_isPlayingTutorialCutscene)
        {
            _isPlayingTutorialCutscene = false;

            _setBoolOnEndCutScene?.Invoke(false);

            Action callback = _onTutorialCutsceneComplete;
            _onTutorialCutsceneComplete = null;

            _cutSceneEvent.Clear();
            _cutSceneIndex = 0;

            callback?.Invoke();

            return;
        }

        // --------------------------------------------
        // Existing boss cutscene logic
        // --------------------------------------------

        switch (_cutsceneToPlay)
        {
            case BOSSCUTSCENETOPLAY.INTRO:
                {
                    _cutSceneIndex = 0;
                    _setBoolOnEndCutScene?.Invoke(false);

                    BaseBossBrick bb =
                        _currentBossObject.GetComponent<BaseBossBrick>();

                    _episodeTitleCardUI.SetBossIntroText(
                        bb._bossIntroText
                    );

                    bb.onStartBossFight?.Invoke();
                    break;
                }

            case BOSSCUTSCENETOPLAY.DEFEATBOSS:
                {
                    ResetBoosFightCondition();

                    _setBoolOnEndCutScene?.Invoke(false);
                    _onEndBossCutScene?.Invoke();
                    _timeManager._onBossDefeated?.Invoke();

                    break;
                }

            case BOSSCUTSCENETOPLAY.GAMEOVER:
                {
                    ResetBoosFightCondition();
                    _setBoolOnEndCutScene?.Invoke(false);

                    break;
                }
        }
    }
    private void ResetBoosFightCondition()
    {
        _cutSceneIndex = 0;
        _cutsceneToPlay = BOSSCUTSCENETOPLAY.INTRO;
        _cutSceneEvent.Clear();
    }
    //Setting up and start playing cutscene event
    public void SetUpEvent()
    {
        _skipRequested = false;

        var content = _cutSceneEvent[_cutSceneIndex];
        var type = content.type;

        _activeCutsceneEventCount = GetActiveEventCount(type);

        if ((type & CUTSCENETYPE.TEXT) != 0)
        {
            _dialougeEvent.SetCutSceneManager(this);
            _dialougeEvent.SetUpContent(content);
            _dialougeEvent.OnEventFinished = HandleCutsceneEventFinished;
            _dialougeEvent.ExecuteEvent();
        }

        if ((type & CUTSCENETYPE.POPIN) != 0)
        {
            _popInCutSceneEvent.SetCutSceneManager(this);
            _popInCutSceneEvent.SetTarget(_currentBossObject);
            _popInCutSceneEvent.SetUpContent(content);
            _popInCutSceneEvent.OnEventFinished = HandleCutsceneEventFinished;
            _popInCutSceneEvent.ExecuteEvent();
        }

        if ((type & CUTSCENETYPE.PARTICLE_EFFECT) != 0)
        {
            GameObject effect = Instantiate(content._particleEffectPrefab, transform.position, Quaternion.identity);
            effect.SetActive(false);

            _particleEffectCutsceneEvent.SetParticleSystem(effect);
            _particleEffectCutsceneEvent.SetUpContent(content);
            _particleEffectCutsceneEvent.OnEventFinished = HandleCutsceneEventFinished;
            _particleEffectCutsceneEvent.ExecuteEvent();
        }

        if ((type & CUTSCENETYPE.CAMSHAKE) != 0)
        {
            _camshakeCutSceneEvent.SetUpContent(content);
            _camshakeCutSceneEvent.OnEventFinished = HandleCutsceneEventFinished;
            _camshakeCutSceneEvent.ExecuteEvent();
        }

        if ((type & CUTSCENETYPE.DESTROY_BOSS) != 0)
        {
            _destryoBossCutSceneEvent.SetUpContent(content);
            _destryoBossCutSceneEvent.SetTarget(_currentBossObject);
            _currentBossObject = null;
            _destryoBossCutSceneEvent.OnEventFinished = HandleCutsceneEventFinished;
            _destryoBossCutSceneEvent.ExecuteEvent();
        }
        if ((type & CUTSCENETYPE.FADE_IN_CANVAS_RING) != 0)
        {
            _FadeInCanvasBlackRingEventCutScene.SetUpContent(content);
            _FadeInCanvasBlackRingEventCutScene.OnEventFinished = HandleCutsceneEventFinished;
            _FadeInCanvasBlackRingEventCutScene.ExecuteEvent();
        }
        if ((type & CUTSCENETYPE.FADE_IN_OUT) != 0)
        {
            _FadeInOutScreenEventCutScene.SetUpContent(content);
            _FadeInOutScreenEventCutScene.OnEventFinished = HandleCutsceneEventFinished;
            _FadeInOutScreenEventCutScene.ExecuteEvent();
        }
        if ((type & CUTSCENETYPE.ZOOM_IN_OUT) != 0)
        {
            _zoomInOutEventCutScene.SetTarget(_currentBossObject.transform);
            _zoomInOutEventCutScene.SetUpContent(content);
            _zoomInOutEventCutScene.OnEventFinished = HandleCutsceneEventFinished;
            _zoomInOutEventCutScene.ExecuteEvent();
        }
        if ((type & CUTSCENETYPE.TEXT_FLY_IN) != 0)
        {
            _textSlideInEffectCutScene.SetUpContent(content);
            _textSlideInEffectCutScene.OnEventFinished = HandleCutsceneEventFinished;
            _textSlideInEffectCutScene.ExecuteEvent();
        }
        if ((type & CUTSCENETYPE.ANIMATION) != 0)
        {
            _customAnimationCutsceneEvent.SetUpContent(content);
            _customAnimationCutsceneEvent.OnEventFinished = HandleCutsceneEventFinished;
            _customAnimationCutsceneEvent.ExecuteEvent();
        }
        if (_activeCutsceneEventCount == 0)
        {
            EventEnded();
        }
    }
    public void SetCurrentBossGameObject(GameObject boss) => _currentBossObject = boss;
    public void FillCutSceneEvent(List<SO_CutSceneEventContent> content) => _cutSceneEvent = content;

    private void HandleCutsceneEventFinished()
    {
        if (_skipRequested)
            return;

        _activeCutsceneEventCount--;

        if (_activeCutsceneEventCount <= 0)
        {
            EventEnded();
        }
    }
    int GetActiveEventCount(CUTSCENETYPE type)
    {
        int count = 0;

        if ((type & CUTSCENETYPE.TEXT) != 0) count++;
        if ((type & CUTSCENETYPE.POPIN) != 0) count++;
        if ((type & CUTSCENETYPE.ANIMATION) != 0) count++;
        if ((type & CUTSCENETYPE.PARTICLE_EFFECT) != 0) count++;
        if ((type & CUTSCENETYPE.CAMSHAKE) != 0) count++;
        if ((type & CUTSCENETYPE.DESTROY_BOSS) != 0) count++;
        if ((type & CUTSCENETYPE.FADE_IN_CANVAS_RING) != 0) count++;
        if ((type & CUTSCENETYPE.FADE_IN_OUT) != 0) count++;
        if ((type & CUTSCENETYPE.ZOOM_IN_OUT) != 0) count++;
        if ((type & CUTSCENETYPE.TEXT_FLY_IN) != 0) count++;


        return count;
    }
    public void SkipCutscene()
    {
        if (_cutSceneEvent == null || _cutSceneEvent.Count == 0 || _skipRequested == true)
            return;

        _skipRequested = true;
        _activeCutsceneEventCount = 0;

        // Stop/cleanup every event type you use.
        _dialougeEvent?.EndEvent();
        _popInCutSceneEvent?.EndEvent();
        _particleEffectCutsceneEvent?.EndEvent();
        _camshakeCutSceneEvent?.EndEvent();
        _destryoBossCutSceneEvent?.EndEvent();
        _FadeInCanvasBlackRingEventCutScene?.EndEvent();
        _FadeInOutScreenEventCutScene?.EndEvent();
        _zoomInOutEventCutScene?.EndEvent();
        _textSlideInEffectCutScene?.EndEvent();
        _customAnimationCutsceneEvent?.EndEvent();

        switch (_cutsceneToPlay)
        {
            case BOSSCUTSCENETOPLAY.INTRO:
                {
                    _currentBossObject.transform.localScale = Vector3.one;
                    break;
                }
            case BOSSCUTSCENETOPLAY.DEFEATBOSS:
                {
                    Destroy(_currentBossObject);
                    _currentBossObject = null;
                    break;
                }
        }

        // Fast-forward to the end branch in EventEnded()
        _cutSceneIndex = Mathf.Max(0, _cutSceneEvent.Count - 1);
        EventEnded();
    }
    public void SetBossCutsceneToPlay(BOSSCUTSCENETOPLAY ct) => _cutsceneToPlay = ct;

    //TUTORIAL

    public void PlayTutorialCutscene(
    List<SO_CutSceneEventContent> content,
    Action onComplete)
    {
        if (content == null || content.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        _isPlayingTutorialCutscene = true;
        _onTutorialCutsceneComplete = onComplete;

        _cutSceneIndex = 0;
        _skipRequested = false;

        _cutSceneEvent = content;

        // Disable player control during cutscene
        _setBoolOnStartCutScene?.Invoke(true);

        SetUpEvent();
    }
    public void CancelTutorialCutscene()
    {
        if (!_isPlayingTutorialCutscene)
            return;

        // Prevent callbacks from advancing the cutscene while cleaning up.
        _skipRequested = true;
        _activeCutsceneEventCount = 0;

        // Prevent the tutorial order from starting after cancellation.
        _onTutorialCutsceneComplete = null;

        // Stop and clean up active cutscene events.
        _dialougeEvent?.EndEvent();
        _popInCutSceneEvent?.EndEvent();
        _particleEffectCutsceneEvent?.EndEvent();
        _camshakeCutSceneEvent?.EndEvent();
        _destryoBossCutSceneEvent?.EndEvent();
        _FadeInCanvasBlackRingEventCutScene?.EndEvent();
        _FadeInOutScreenEventCutScene?.EndEvent();
        _zoomInOutEventCutScene?.EndEvent();
        _textSlideInEffectCutScene?.EndEvent();
        _customAnimationCutsceneEvent?.EndEvent();

        // Restore player controls.
        _setBoolOnEndCutScene?.Invoke(false);

        // Clear tutorial cutscene state.
        _isPlayingTutorialCutscene = false;
        _cutSceneEvent.Clear();
        _cutSceneIndex = 0;
    }
}
