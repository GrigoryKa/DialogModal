using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogModal.Models
{
    public class DialogModel : ViewModelBase
    {
        public string Title => _Title;
        public string ButtonOkText => _ButtonOkText;
        public string ButtonCancelText => _ButtonCancelText;
        public string InputTxt { get => _InputTxt;
            set
            {
                _InputTxt = value;
                NotifyPropertyChanged(nameof(InputTxt));
                OkCommand?.OnCanExecuteChanged();
            }
          } 
        //когда невидима кнопка то 0 ширина, чтобы Ok была по центру
        public string CancelWidth => _IsCancelVisible ? "75" : "0";
        public string CancelVisible => _IsCancelVisible? "Visible" : "Hidden";
        public bool DialogResult => _DialogResult;

        public EventHandler<String>? OnDataComplete;

        public EventHandler? OnCancel;

        public event EventHandler? CloseRequested;
        public RelayCommand OkCommand => _OkCommand ??= new RelayCommand(
             obj =>
            {
              _DialogResult = !string.IsNullOrEmpty(InputTxt);
              OnDataComplete?.Invoke(this, InputTxt);
              CloseRequested?.Invoke(this, EventArgs.Empty);
            },
            _ => !string.IsNullOrEmpty(InputTxt)
        );

        public RelayCommand CancelCommand => _CancelCommand ??= new RelayCommand(
            obj =>
            {
                _DialogResult =  false;
                OnCancel?.Invoke(this,null);
                CloseRequested?.Invoke(this, EventArgs.Empty);
            },
           _ => !string.IsNullOrEmpty(InputTxt)
       );

        public DialogModel() 
        {
             
        }
        /// <summary>
        /// Конструктор модели
        /// </summary>
        /// <param name="titleText">Заголовок</param>
        /// <param name="okText">Текст на кнопке ок </param>
        /// <param name="initText">Текст в текстовом поле</param>
        /// <param name="cancelText">Текст на кнопке отмена, если нет текст, то кнопка , не отбражается</param>
        /// <param name="onDataCompleteEvent">Обработчик события по завршению</param>
        /// <param name="onCancel">Обработчик события отмены</param>
        public DialogModel(string titleText, string okText, string initText , string cancelText, EventHandler<String>? onDataCompleteEvent, EventHandler? onCancel)
        {
            _Title = titleText;
            _ButtonOkText = okText;
            _ButtonCancelText = cancelText;
            _InputTxt = initText;
            _IsCancelVisible = !String.IsNullOrEmpty(_ButtonCancelText);

            if (onDataCompleteEvent != null)
                OnDataComplete += onDataCompleteEvent;
            
            if (onCancel != null)
                OnCancel += onCancel;
        }

        private RelayCommand? _OkCommand;
        private RelayCommand? _CancelCommand ;
        private bool _DialogResult = false;
        private bool _IsCancelVisible = false;
        private string _InputTxt = "";
        private string _Title = "Введите данные";
        private string _ButtonOkText = "Ок";
        private string _ButtonCancelText = "Отмена";
    }
}
