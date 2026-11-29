using System;
using UnityEngine;

public class ObjectiveRandomizer : MonoBehaviour
{
    [Serializable]
    public struct ObjectiveCandidate
    {
        public GameObject objectiveObject;
        [Tooltip("비워두면 objectiveObject의 Transform을 사용합니다.")]
        public Transform markerPoint;
        [Tooltip("인디케이터 텍스트")]
        public string markerLabel;
    }

    [Header("목표물 후보 3개(노트북, 케이스, 파일)")]
    [SerializeField] ObjectiveCandidate[] _candidates;

    [Header("일반 모드 랜덤 활성화 여부(초보자 : false / 일반 : true")]
    [SerializeField] bool _randomizeOnStart = true;

    [Tooltip("_randomizeOnStart가 false일 때 기본으로 켜둘 인덱스")]
    [SerializeField] int _defaultActiveIndex = 0;

    [Header("인디케이터 연동")]
    [SerializeField] GameUIManager _uIManager;

     void Awake()
    {
        if (_candidates == null || _candidates.Length == 0)
            return;
        int chosenIndex = _randomizeOnStart ? UnityEngine.Random.Range(0, _candidates.Length) : Mathf.Clamp(_defaultActiveIndex, 0, _candidates.Length - 1);
        Transform activeMarker = null;
        string activeLabel = "◆ 목표물";

        for(int i = 0; i< _candidates.Length; i++)
        {
            bool isSelected = (i == chosenIndex);
            GameObject obj = _candidates[i].objectiveObject;

            if(obj != null)
            {
                obj.SetActive(isSelected);
            }

            if (isSelected)
            {
                activeMarker = _candidates[i].markerPoint != null ? _candidates[i].markerPoint : (obj != null ? obj.transform : null);
                if (!string.IsNullOrWhiteSpace(_candidates[i].markerLabel))
                    activeLabel = _candidates[i].markerLabel;
            }
        }
        if(_uIManager != null)
        {
            _uIManager.SetObjectiveMarkerTarget(activeMarker,activeLabel);
        }
    }

}
