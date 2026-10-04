using System;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    internal sealed class ActionDisposable : IDisposable
    {
        private Action _action;

        public ActionDisposable(Action action) => _action = action;

        public void Dispose()
        {
            var action = _action;
            _action = null;
            action?.Invoke();
        }
    }
}
