using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace prack6_TRPO
{
    internal class MainWindowClass : INotifyPropertyChanged
    {
        private WorkWithData _wordData = new WorkWithData();

        public Doctor RegistrationForm { get; } = new Doctor();
        public Doctor LoginForm { get; set; } = new Doctor();
        public Doctor? ShowInfoForm { get; set; }
        private string _massage = "";
        public string Massage
        {
            get => _massage;
            set
            {
                if (_massage != value)
                {
                    _massage = value;
                    OnPropertyChanged();
                }
            }
        }


        public void SaveDataRegistrationForm()
        {
            if (string.IsNullOrWhiteSpace(RegistrationForm.Name))
            {
                Massage = "Введите фамилию";
                return;
            }
            if (string.IsNullOrWhiteSpace(RegistrationForm.LastName))
            {
                Massage = "Введите имя";
                return;
            }
            if (string.IsNullOrWhiteSpace(RegistrationForm.MiddleName))
            {
                Massage = "Введите отчество";
                return;
            }
            if (string.IsNullOrWhiteSpace(RegistrationForm.Password))
            {
                Massage = "Введите пароль";
                return;
            }

            if (string.IsNullOrWhiteSpace(RegistrationForm.Specialisation))
            {
                Massage = "Введите специализацию";
                return;
            }

            if (string.IsNullOrWhiteSpace(RegistrationForm.RepeatPassword))
            {
                Massage = "Введите подтверждение пароля";
                return;
            }

            if (RegistrationForm.Password != RegistrationForm.RepeatPassword)
            {
                Massage = "пароль должны совпадать";
                return;
            }

            _wordData.SaveDoctorInFile(RegistrationForm);
            Massage = $"Врач {RegistrationForm.Name} сохранен с ID: {RegistrationForm.Id}";
        }



        public void EnterLoginForm()
        {
            if (LoginForm.Id == 0)
            {
                Massage = "Введите id";
                return;
            }

            if (string.IsNullOrWhiteSpace(LoginForm.Password))
            {
                Massage = "Введите пароль";
                return;
            }

            if (_wordData.IsValidData(LoginForm.Id, LoginForm.Password))
            {
                ShowInfoForm = _wordData.DoctorById(LoginForm.Id);
                Massage = "Вход выполнен";
            }
            else
            {
                Massage = "Неверный id или пароль";
                return;
            }



        }



        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

       
        public MainWindowClass()
        {
            LoginForm.Id = 0;
        }





        public void TestData()
        {
            var testDoctor = new Doctor();
            testDoctor.Name = "Анна";
            testDoctor.LastName = "Петрова";
            testDoctor.MiddleName = "Сергеевна";
            testDoctor.Specialisation = "Терапевт";

            ShowInfoForm = testDoctor;
            Massage = "Тестовые данные показаны!";
        }
    }
}
