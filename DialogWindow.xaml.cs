using DialogModal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DialogModal
{
    /// <summary>
    /// Логика взаимодействия для DialogWindow.xaml
    /// </summary>
    public partial class DialogWindow : Window
    {
        public string Result => _Result;

        // Win32 константы
        private const int GWL_STYLE = -16;
        private const int GWL_EXSTYLE = -20;
        private const uint WS_SYSMENU = 0x00080000;
        private const uint WS_MINIMIZEBOX = 0x00020000;
        private const uint WS_MAXIMIZEBOX = 0x00010000;
        private const uint WS_THICKFRAME = 0x00040000; // resizable border
        private const uint WS_CAPTION = 0x00C00000; // WS_BORDER | WS_DLGFRAME

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        // на случай если 32 разрядность системы
        /*
         * в P/Invoke обычно делают две декларации и выбор в рантайме по IntPtr.Size. 
           CLR не перенаправит автоматически вызов GetWindowLongPtr на 32‑битную функцию — если объявить только GetWindowLongPtr и запустить в x86,
          вызов может упасть с EntryPointNotFoundException (в некоторых Windows сборках GetWindowLongPtr существует как синоним, но нельзя полагаться).
         * */
        [DllImport("user32.dll", EntryPoint = "GetWindowLong", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        private static IntPtr GetWindowLongPtrCompat(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8) return GetWindowLongPtr(hWnd, nIndex);
            return GetWindowLongPtr32(hWnd, nIndex);
        }

        private static IntPtr SetWindowLongPtrCompat(IntPtr hWnd, int nIndex, IntPtr newValue)
        {
            if (IntPtr.Size == 8) return SetWindowLongPtr64(hWnd, nIndex, newValue);
            return SetWindowLongPtr32(hWnd, nIndex, newValue);
        }

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_FRAMECHANGED = 0x0020;

        public DialogWindow()
        {
            InitializeComponent();
            this.Loaded += Window_Loaded;
        }

        //titleText -
        //okText - 
        //cancelText - 
        /// <summary>
        /// констрктор
        /// </summary>
        /// <param name="titleText"> текст заголовка</param>
        /// <param name="okText">    текст на кнпке ok</param>
        /// <param name="initText">  текст в текстовом поле, необязателен</param>
        /// <param name="cancelText">текст кнопки отмена, необязателен, если текст не передан(пустая строка), то кнопка не отображается,
        //                           по условиям кнопки "отмена" нет, добавил т.к. эта возможность для пользователя - отменить ввод ,
        //                           например , если случайно пользователь нажал кнопку, мне кажется естественной </param>
        /// <param name="onDataCompleteEvent">обработчик события по нажатию кнопки ok, не обязателен</param>
        /// <param name="onCancelEvent"> обработчик события по нажатию кнопки отмена, не обязателен</param>
        public DialogWindow(string titleText, string okText, string initText = "", string cancelText = "", EventHandler<string>? onDataCompleteEvent = null, EventHandler onCancelEvent = null)
     : this() // вызывает InitializeComponent
        {
            var vm = new DialogModel(titleText, okText, initText, cancelText, onDataCompleteEvent, onCancelEvent);
            vm.CloseRequested += (_, __) =>
            {
                // присваиваем DialogResult только если окно показано как диалог
                //// если не модально — бросит исключение
                try
                {
                    this.DialogResult = vm.DialogResult;
                    _Result = vm.InputTxt;
                }
                catch { }

                this.Close();
            };

            this.DataContext = vm;
        }


        /// <summary>
        /// Удобный на мой вкус конструктор, тоже самое, что выше, но вместо обработчиков событий - Action
        // для примера , вызов со всеми обработчиками и кнопкой отмена :
        // var dlg = new DialogWindow("Заголовок", "Ok", "Введите текст","Отмена",(txt) => { Data = txt; SetBussyFlag(false); } , () => SetBussyFlag(false));
        /// </summary>
        public DialogWindow(string titleText, string okText, string initText, string cancelText, Action<string>? onDataComplete, Action? onCancelAction = null)
            : this(titleText, okText, initText, cancelText, onDataComplete == null ? null : new EventHandler<string>((s, e) => onDataComplete(e)), onCancelAction == null ? null : new EventHandler((s, e) => onCancelAction()))
        {
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            var stylePtr = GetWindowLongPtrCompat(hwnd, GWL_STYLE);
            var style = (ulong)stylePtr.ToInt64();

            // меняем стиль окна
            // удаляет системное меню (вместе с кнопкой закрыть [х]), минимизации, максимализации, + устанавливает тонкое обрамление 

            style &= ~WS_SYSMENU;
            style &= ~WS_MINIMIZEBOX;
            style &= ~WS_MAXIMIZEBOX;
            style &= ~WS_THICKFRAME;

            //  
            // если был удален  WS_CAPTION, установим:
            style |= WS_CAPTION;
            //установим стиль окна 
            SetWindowLongPtrCompat(hwnd, GWL_STYLE, new IntPtr((long)style));

            // применим изменения
            SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
        }

        private string _Result = "";
    }
}
