using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class MonologueService : IInitializable, IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly MonologueView _view;
    private readonly CoroutineRunner _runner;
    private readonly Queue<LineData> _queue = new();
    private bool _isPlaying;

    public MonologueService(SignalBus signalBus, MonologueView view, CoroutineRunner runner)
    {
        _signalBus = signalBus;
        _view = view;
        _runner = runner;
    }

    public void Initialize()
    {
        _signalBus.Subscribe<MonologueSignal>(Enqueue);
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<MonologueSignal>(Enqueue);
    }

    private void Enqueue(MonologueSignal signal)
    {
        if (signal?.Line == null) return;

        _queue.Enqueue(new LineData
        {
            text = signal.Line.GetText(),
            duration = signal.Line.duration
        });

        if (!_isPlaying)
        {
            _runner.StartCoroutine(PlayQueue());
        }
    }

    private IEnumerator PlayQueue()
    {
        _isPlaying = true;

        while (_queue.Count > 0)
        {
            var line = _queue.Dequeue();
            _view.Show(line.text);
            yield return new WaitForSeconds(line.duration);
        }

        _view.Hide();
        _isPlaying = false;
    }

    private struct LineData
    {
        public string text;
        public float duration;
    }
}