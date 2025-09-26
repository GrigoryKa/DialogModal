using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DialogModal
{
    public static class DialogHostSimple
    {       
        public static DialogWindow? Dialog => _current;
        private static readonly object _sync = new();
        private static DialogWindow? _current;
        private static readonly SemaphoreSlim _sem = new SemaphoreSlim(1, 1);

        public static void CloseCurrent()
        {
            if (_current == null)
                return;

            DialogWindow? wnd;
            lock (_sync) { wnd = _current; }
            if (wnd == null) return;

            var dispatcher = wnd.Dispatcher;
            if (dispatcher.CheckAccess()) wnd.Close();
            else dispatcher.Invoke(() => wnd.Close());
            _current = null;
        }

        /// <summary>
        /// Попытка показать диалог , проверка, что нет уже созданного экземпляра 
        /// Возврат - результат диалога , если используется ShowDialog (useShowWindow = false)
        /// Если useShowWindow = false , возвращает true, в случае если диалог был показан и закрыт пользователем.
        /// Возвращает false сразу, если диалог уже открыт или если ShowDialog вернул false/null , 
        /// Если useShowWindow = True, всегда false
        /// При вызыве с фонового потока не UI  — метод маршалит ShowDialog через Dispatcher).
        /// </summary>
        /// <param name="useShowWindow">true - использует Show для показа окна, иначе окно</param>
        /// <param name="windowFactory"></param>
        /// <returns></returns>
        public static bool ShowDialog(Func<DialogWindow> windowFactory, bool useShowWindow = false)
        {
            if (windowFactory == null) throw new ArgumentNullException(nameof(windowFactory));

            if (!_sem.Wait(0)) return false; // уже занят

            try
            {
                var dispatcher = App.Current.Dispatcher;
                bool? result;
                if (dispatcher.CheckAccess())
                    result = CreateCurrent(windowFactory, useShowWindow, OnClosed);
                else
                    result = dispatcher.Invoke(() => CreateCurrent(windowFactory, useShowWindow, OnClosed));

                return useShowWindow ? false : (result ?? false);
            }
            finally
            {
                // не освобождаем здесь — освобождается в OnClosed
            }

            void OnClosed(object? s, EventArgs e)
            {
                if (_current != null)
                {
                    _current.Closed -= OnClosed;
                    _current = null;
                }
                _sem.Release();
            }

            return false;
        }
        /// <summary>
        /// Создать экземпляр диалога и показать
        /// </summary>
        /// <param name="useShowWindow"></param>
        /// <param name="OnClosed"></param>
        /// <returns></returns>
        private static bool? CreateCurrent(Func<DialogWindow> factory, bool useShowWindow, EventHandler onClosed)
        {
            bool? result = false;
            // Создаём окно и помечаем его текущим
            _current = factory();
            // Подпишемся, чтобы очистить _current при закрытии и освободить блокировку
            _current.Closed += onClosed;

            if (useShowWindow)
            {
                _current.Show();
            }
            else
            {
                result = _current.ShowDialog();
            }

            return result;
        }
    }
}
