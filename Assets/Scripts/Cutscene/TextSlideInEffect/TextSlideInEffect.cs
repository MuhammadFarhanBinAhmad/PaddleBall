
using System.Collections;
using UnityEngine;
using TMPro;

public enum FLY_IN_DIRECTION
{
    RIGHT,
    LEFT,
    TOP,
    BOTTOM
}

public enum FLY_OUT_DIRECTION
{
    RIGHT,
    LEFT,
    TOP,
    BOTTOM
}

public class TextSlideInEffect : BaseCutsceneEvent
{
    [Header("UI References")]
    [SerializeField] RectTransform _textContainer;
    [SerializeField] TMP_Text _nameTextUI;
    [SerializeField] TMP_Text _taglineTextUI;

    [Header("Text Content")]
    [SerializeField] string _nameText;
    [SerializeField] string _taglineText;

    [Header("Fly In Settings")]
    [SerializeField] FLY_IN_DIRECTION _flyInDirection;
    [SerializeField] float _flyInDuration = 0.75f;
    [SerializeField] float _flyInDistance = 1500f;
    [SerializeField]
    AnimationCurve _flyInCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Hold Settings")]
    [SerializeField] float _holdDuration = 2f;

    [Header("Fly Out Settings")]
    [SerializeField] FLY_OUT_DIRECTION _flyOutDirection;
    [SerializeField] float _flyOutDuration = 0.75f;
    [SerializeField] float _flyOutDistance = 1500f;
    [SerializeField]
    AnimationCurve _flyOutCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    Vector2 _originalPosition;
    Coroutine _slideCoroutine;

    bool _isPlaying;

    public bool IsPlaying => _isPlaying;

    public float TotalDuration =>
        _flyInDuration + _holdDuration + _flyOutDuration;

    void Awake()
    {
        // Store the intended resting position.
        _originalPosition = _textContainer.anchoredPosition;

        _textContainer.gameObject.SetActive(false);
    }

    public override void SetUpContent(
        SO_CutSceneEventContent content)
    {
        base.SetUpContent(content);

        _nameText = _content._speakerName;
        _taglineText = _content._speakerTagLine;

        _nameTextUI.text = _nameText;
        _taglineTextUI.text = _taglineText;
    }

    public override void ExecuteEvent()
    {
        if (_slideCoroutine != null)
            StopCoroutine(_slideCoroutine);

        _slideCoroutine = StartCoroutine(SlideSequence());
    }

    IEnumerator SlideSequence()
    {
        _isPlaying = true;

        // Calculate the starting and ending positions.
        Vector2 startPosition = _originalPosition +
            GetFlyInOffset();

        Vector2 endPosition = _originalPosition +
            GetFlyOutOffset();

        _textContainer.anchoredPosition = startPosition;
        _textContainer.gameObject.SetActive(true);

        // Phase 1: Fly In
        yield return SlideText(
            startPosition,
            _originalPosition,
            _flyInDuration,
            _flyInCurve
        );

        // Phase 2: Hold
        yield return new WaitForSecondsRealtime(
            _holdDuration
        );

        // Phase 3: Fly Out
        yield return SlideText(
            _originalPosition,
            endPosition,
            _flyOutDuration,
            _flyOutCurve
        );
        EndEvent();

        // Animation completed.
        _slideCoroutine = null;
    }

    IEnumerator SlideText(
        Vector2 start,
        Vector2 end,
        float duration,
        AnimationCurve curve)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsedTime / duration);
            float easedT = curve.Evaluate(t);

            _textContainer.anchoredPosition =
                Vector2.LerpUnclamped(start, end, easedT);

            yield return null;
        }

        _textContainer.anchoredPosition = end;
    }

    Vector2 GetFlyInOffset()
    {
        switch (_flyInDirection)
        {
            case FLY_IN_DIRECTION.RIGHT:
                return Vector2.right * _flyInDistance;

            case FLY_IN_DIRECTION.LEFT:
                return Vector2.left * _flyInDistance;

            case FLY_IN_DIRECTION.TOP:
                return Vector2.up * _flyInDistance;

            case FLY_IN_DIRECTION.BOTTOM:
                return Vector2.down * _flyInDistance;

            default:
                return Vector2.zero;
        }
    }

    Vector2 GetFlyOutOffset()
    {
        switch (_flyOutDirection)
        {
            case FLY_OUT_DIRECTION.RIGHT:
                return Vector2.right * _flyOutDistance;

            case FLY_OUT_DIRECTION.LEFT:
                return Vector2.left * _flyOutDistance;

            case FLY_OUT_DIRECTION.TOP:
                return Vector2.up * _flyOutDistance;

            case FLY_OUT_DIRECTION.BOTTOM:
                return Vector2.down * _flyOutDistance;

            default:
                return Vector2.zero;
        }
    }

    public override void EndEvent()
    {
        if (_slideCoroutine != null)
        {
            StopCoroutine(_slideCoroutine);
            _slideCoroutine = null;
        }

        _isPlaying = false;

        _textContainer.gameObject.SetActive(false);

        // Reset position for the next execution.
        _textContainer.anchoredPosition = _originalPosition;
        NotifyFinished();

    }
}
