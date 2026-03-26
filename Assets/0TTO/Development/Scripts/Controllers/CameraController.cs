using System;
using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [Header("Setup")]
    [SerializeField] private Transform  _target;
    [SerializeField] private Transform  _cameraParent;
    [SerializeField] private Transform  _cameraHolder;
    [SerializeField] private Camera     _camera;

    private Transform _cameraTransform;

    [Header("Settings")]
    [SerializeField, Range(.0f, 100.0f)] private float _distance;
    [SerializeField, Range(1.0f, 20.0f)] private float _lerpTime;
    [SerializeField, Range(1.0f, 20.0f)] private float _camHolderLerpTime;

    [SerializeField] private InGameEventChannel _inGameEventChannel;

    public bool Follow = true;

    private Vector3 _cameraHolderOffset;
    private Vector3 _targetPosition;
    private Vector3 _targetHolderPosition;

    void Start()
    {
        BuildStruct();
        _cameraHolderOffset = _cameraHolder.localPosition;
        _targetPosition = _cameraParent.position;
    }

    //void LateUpdate()
    //{
    //    if (Follow)
    //    {
    //        _targetPosition = _target.position;

    //        _cameraParent.position = Vector3.Lerp(_cameraParent.position, _targetPosition, Time.deltaTime * _lerpTime);
    //        //_cameraHolder.localPosition = Vector3.Lerp(_cameraHolder.localPosition, _targetHolderPosition, Time.deltaTime * camHolderLerpTime);
    //    }
    //}

    public void ChangeCameraHolderPositionY(float height)
    {
        Vector3 holderPos = _cameraHolder.localPosition;
        holderPos.y += height;
        _targetHolderPosition = holderPos;
    }

    public void ResetCameraHolderPosition()
    {
        _targetHolderPosition = _cameraHolderOffset;
    }

    void BuildStruct()
    {
        _camera = _camera != null ? _camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        _cameraHolder = _cameraHolder == null ? _camera.transform.parent : _cameraHolder;
        _cameraParent = _cameraParent == null ? _cameraHolder.parent : _cameraParent;
        _cameraTransform = _camera.transform;
    }
}