using Lab9MK.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab9MK.ViewModels
{
    public class AboutViewModel : ObservableObject
    {
        public string Info => "Телефонная книга MVVM + DI + Navigation";
    }
}
