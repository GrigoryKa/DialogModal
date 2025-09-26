using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogModal.Data
{
    public class SomeSource
    {
        public SomeSource() 
        { 
        
        }

        //   Вариант. Использование ShowDialog(), обновление из   dlg.Result
        //   Плюсы: простой синхронный код, вызывающий получает результат сразу.
        ///  Минусы: блокирует UI (если желаемо обратное), тесная связь вызова с окном.
        public string GetData()
        {
            // для примера , вызов со всеми обработчиками и кнопкой отмена
            // var dlg = new DialogWindow("Заголовок", "Ok", "Введите текст","Отмена",(txt) => { Data = txt; SetBussyFlag(false); } , () => SetBussyFlag(false));
            var dlg = new DialogWindow("Заголовок", "Ok", "Введите текст");
            if (dlg.ShowDialog() ?? false)
                return dlg.Result;
            
            return "";
        }

        // Использование Show вариант, обновление на главном через callback 

        //   Плюсы: не блокирует UI, можно продолжать работу. (если требуется)
        //   Минусы: если надо блокировать UI , то надо присвоить Owner(как в данном случае - блокирует), сложнее дождаться результата; нужен callback.
        public void GetData1(Action<string> onComplete)
        {

            var dlg = new DialogWindow("Заголовок", "Ok", "Введите текст", "", onComplete);
            //    { Owner = Application.Current?.MainWindow }; // <- если надо блокировать  типа как ShowDialog
            dlg.Show();
        }

        // Вариант. Использование ShowDialog() вариант, обновление на главном через callback 
        // Плюсы: можно реагировать асинхронно внутри вызывающего кода
        public void GetData2(Action<string> onComplete)
        {
            var dlg = new DialogWindow("Заголовок", "Ok", "Введите текст","",onComplete);
            dlg.ShowDialog();
           
        }

        //Вариант . Через DialogHostSimple, внутри вызов через Show (последний последний useShowWindow = true )
        // если гарантировано надо, чтобы один только экземпляр класса DialogWindow,
        // поддерживает работу из разных потоков/тасков
        // В данном случае для примера-демонстрации, один вызов открывает другой закрывет
        // Смысл , - сам подход - дефакто стандарт, - управление диалогами через - отдельный объет / службу который следит за диалогами, позволяет взаимодействовать  из разных потоков, решает что можно создать, а что нет 
        public void GetData3(Action<string> onComplete)
        {
             if (DialogHostSimple.Dialog != null)
                 DialogHostSimple.CloseCurrent();
             else
               DialogHostSimple.ShowDialog(() => new DialogWindow("Заголовок", "Ok", "Введите текст", "", onComplete, null), true);
        }

        // Демонстрация синглетон - много тасков 
        // Вызывает 12 раз ShowModalSingleton из разных потоках, но создается только один Диалог
        // создать второй диалог не дает
        public void DemoTestmultiRunSingletonInManyTasks(Action<string> onComplete)
        {
            for (int i = 0; i < 12; i++)
            {
                var tsk= Task.Run(() =>
                    {
                        var mtid = Thread.CurrentThread.ManagedThreadId;
                        var tname = Thread.CurrentThread.Name;
                        var tstate = Thread.CurrentThread.ThreadState;
                        var istbg = Thread.CurrentThread.IsBackground;
                        DialogHostSimple.ShowDialog(() => new DialogWindow("Заголовок", "Ok", $"{tname}, {mtid}, {tstate}, {istbg} ", "Отмена", onComplete, null));
                    }
                );
               
            }
        }

       
    }
}
