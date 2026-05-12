using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SaveableMonoBehaviour : MonoBehaviour, ISaveable
{
    public abstract string SavePath { get; }

    private void Awake()
    {
        EventManager.Subscribe(GameEventKeys.OnSave, OnSave);
        EventManager.Subscribe(GameEventKeys.OnLoad, OnLoad);
        OnObjectAwake();
    }

    private void OnDisable()
    {
        EventManager.Unsubscribe(GameEventKeys.OnSave, OnSave);
        EventManager.Unsubscribe(GameEventKeys.OnLoad, OnLoad);
        OnObjectDisable();
    }

    public abstract void OnLoad();
    public abstract void OnSave();

    protected virtual void OnObjectAwake() { }     // Override this function instead of Start()
    protected virtual void OnObjectDisable() { }   // Override this function instead of OnDestory()
}
