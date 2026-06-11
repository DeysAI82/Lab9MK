using System;
using System.Collections.Generic;
using System.Text;

namespace Lab9MK.Services
{
    public interface IDialogService
    {
        void ShowInfo(string message);
        void ShowWarning(string message);
        void ShowError(string message);
        bool ShowConfirmation(string message);
    }
}
