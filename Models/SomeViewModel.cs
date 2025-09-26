using DialogModal.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;
using Application = System.Windows.Application;

namespace DialogModal.Models
{
    public class SomeViewModel : ViewModelBase
    {
        public string Title => "Пример диалог-данные";
        public string ButtonText => "Получить данные";
        public bool  IsEnable => ! _isBussy;
        public string Data { get => _Data; 
                             set
                                {
                                    _Data = value;
                                    NotifyPropertyChanged("Data");
                                }
                           }

         
        public RelayCommand GetDataCommand => _getDataCommand ??= new RelayCommand( GetData, _ => !_isBussy);
          
        public void  GetData(object o)
        {
            //делает кнопку на главном окне недоступной.
            //необязателен при вызовах через ShowDialog()
            SetBussyFlag(true);
           SomeSource _someSource = new SomeSource();

            //Вариант 0. Использование ShowDialog(), обновление а главном окне  из dlg.Result
            //Минусы: блокирует UI (если желаемо обратное), тесная связь вызова с окном. Несработает  асинхронно или при вызове из другого потока.
            Data = _someSource.GetData();

            //Вариант 1. Использование Show вариант, обновление на главном окне через callback 
            //не блокирует главное окно
            // _someSource.GetData1((inTxt) => { Data = inTxt; SetBussyFlag(false); });

            // Вариант2. Использование ShowDialog() вариант, обновление на главном через callback 
            // Плюсы: можно реагировать асинхронно внутри вызывающего кода
            //_someSource.GetData2((inTxt) => { Data = inTxt; SetBussyFlag(false); });

            //Вариант 3. через DialogHostSimple если гарантировано надо, чтобы был только один  экземпляр класса и одно окно, поддерживает работу из разных потоков/тасков работает
            //тут, как пример, - SetBussyFlag(false) - делает сначало кнопку на главном окне  доступной, второе нажатие закроет, проверка в GetData3 также через DialogHostSimple
            //Смысл, подход - управление диалог/диалогами  через одну сущность, которая в данном случае следит, чтобы был открыт только один диалог 
            // также проверяет был ли вызов из потока UI, если нет, то вызывает необходимое для создания диалога через System.Windows.Threading.Dispatcher 
            // SetBussyFlag(false);
            //  _someSource.GetData3((inTxt) => { Data = inTxt; SetBussyFlag(false); });

            //// 4. Демонстрация через DialogHostSimple - много тасков (соответственно вызов из другого потока)
            /// но откроет только один диалог в одно время, пока другой не закрыт, не даст создать новое окно
            /// если вдруг это имелось ввиду под  "Отображаться должен один экземпляр формы. "
            //_someSource.DemoTestmultiRunSingletonInManyTasks((inTxt) => { Data = inTxt; SetBussyFlag(false); });
            //закомментиовать при GetData1, GetData2
            SetBussyFlag(false);

            //

        }

        private void SetBussyFlag(bool flag)
        {
            _isBussy = flag;
            NotifyPropertyChanged("GetDataCommand");
            NotifyPropertyChanged("IsEnable");
        }

        private string _Data = "";
        private bool _isBussy = false;
        
        private RelayCommand _getDataCommand;
    }
}
