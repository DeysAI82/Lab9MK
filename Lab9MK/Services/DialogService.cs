using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Lab9MK.Services
{
    public class DialogService : IDialogService
    {
        public void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация");
        }

        public void ShowWarning(string message)
        {
            MessageBox.Show(message, "Предупреждение");
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка");
        }

        public bool ShowConfirmation(string message)
        {
            return MessageBox.Show(message, "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        }
    }
}
