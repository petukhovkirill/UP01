using System.Collections.ObjectModel;
using System.Globalization;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        // Данные
        public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();
        public ObservableCollection<Doctor> Doctors { get; set; } = new ObservableCollection<Doctor>();
        public ObservableCollection<Appointment> Appointments { get; set; } = new ObservableCollection<Appointment>();
        public ObservableCollection<HistoryRecord> HistoryRecords { get; set; } = new ObservableCollection<HistoryRecord>();
        public ObservableCollection<Patient> PatientsArchive { get; set; } = new ObservableCollection<Patient>();
        public ObservableCollection<Doctor> DoctorsArchive { get; set; } = new ObservableCollection<Doctor>();

        // Для фильтрации
        private List<Patient> _allPatients = new List<Patient>();
        private List<Doctor> _allDoctors = new List<Doctor>();
        private List<Appointment> _allAppointments = new List<Appointment>();
        private List<HistoryRecord> _allHistoryRecords = new List<HistoryRecord>();
        private List<Patient> _allPatientsArchive = new List<Patient>();
        private List<Doctor> _allDoctorsArchive = new List<Doctor>();

        // Текущая вкладка
        private string _currentTab = "patients";

        // Для сортировки
        private string _patientsSortField = "fio";
        private bool _patientsSortAsc = true;
        private string _doctorsSortField = "fio";
        private bool _doctorsSortAsc = true;
        private string _appointmentsSortField = "date";
        private bool _appointmentsSortAsc = true;
        private string _historySortField = "startdate";
        private bool _historySortAsc = true;
        private string _patientsArchiveSortField = "fio";
        private bool _patientsArchiveSortAsc = true;
        private string _doctorsArchiveSortField = "fio";
        private bool _doctorsArchiveSortAsc = true;

        // Для редактирования
        private Patient _editingPatient = null;
        private Doctor _editingDoctor = null;
        private Appointment _editingAppointment = null;
        private HistoryRecord _editingHistory = null;

        // UI элементы форм
        private Entry _patientFioEntry, _patientBirthdayEntry, _patientPhoneEntry, _patientAddressEntry;
        private Entry _doctorFioEntry, _doctorPhoneEntry, _doctorSpecEntry;
        private DatePicker _appointmentDatePicker;
        private TimePicker _appointmentTimePicker;
        private Picker _appointmentDoctorPicker, _appointmentPatientPicker;
        private Entry _historyDiagnosisEntry, _historySymptomsEntry;
        private DatePicker _historyStartPicker, _historyEndPicker;
        private Picker _historyPatientPicker;

        public MainPage()
        {
            InitializeComponent();
            LoadTestData();
            UpdateStatistics();
            SwitchTab("patients");
        }

        private void LoadTestData()
        {
            Patient p1 = new Patient();
            p1.Id = 1;
            p1.Fio = "Иванов Иван Иванович";
            p1.Birthday = "01.01.1990";
            p1.Telefon = "+7 (999) 123-45-67";
            p1.Address = "ул. Ленина, д. 1";

            Patient p2 = new Patient();
            p2.Id = 2;
            p2.Fio = "Петров Петр Петрович";
            p2.Birthday = "15.05.1985";
            p2.Telefon = "+7 (999) 765-43-21";
            p2.Address = "ул. Гагарина, д. 2";

            Patient p3 = new Patient();
            p3.Id = 3;
            p3.Fio = "Сидорова Анна Сергеевна";
            p3.Birthday = "20.03.1995";
            p3.Telefon = "+7 (999) 111-22-33";
            p3.Address = "пр. Мира, д. 10";

            Patients.Add(p1);
            Patients.Add(p2);
            Patients.Add(p3);
            _allPatients = Patients.ToList();

            Doctor d1 = new Doctor();
            d1.Id = 1;
            d1.Fio = "Смирнов Алексей Борисович";
            d1.Telefon = "+7 (999) 100-20-30";
            d1.Speciality = "Терапевт";

            Doctor d2 = new Doctor();
            d2.Id = 2;
            d2.Fio = "Волкова Мария Сергеевна";
            d2.Telefon = "+7 (999) 200-30-40";
            d2.Speciality = "Хирург";

            Doctor d3 = new Doctor();
            d3.Id = 3;
            d3.Fio = "Козлов Дмитрий Иванович";
            d3.Telefon = "+7 (999) 300-40-50";
            d3.Speciality = "Кардиолог";

            Doctors.Add(d1);
            Doctors.Add(d2);
            Doctors.Add(d3);
            _allDoctors = Doctors.ToList();

            DateTime today = DateTime.Today;

            Appointment a1 = new Appointment();
            a1.Id = 1;
            a1.Date = today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            a1.Time = "09:00";
            a1.DoctorId = 1;
            a1.PatientId = 1;

            Appointment a2 = new Appointment();
            a2.Id = 2;
            a2.Date = today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            a2.Time = "10:30";
            a2.DoctorId = 2;
            a2.PatientId = 2;

            Appointment a3 = new Appointment();
            a3.Id = 3;
            a3.Date = today.AddDays(-5).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            a3.Time = "14:00";
            a3.DoctorId = 1;
            a3.PatientId = 3;

            Appointments.Add(a1);
            Appointments.Add(a2);
            Appointments.Add(a3);
            _allAppointments = Appointments.ToList();

            HistoryRecord h1 = new HistoryRecord();
            h1.Id = 1;
            h1.Diagnosis = "ОРВИ";
            h1.Symptoms = "Температура, кашель";
            h1.StartDate = today.AddDays(-7).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            h1.EndDate = today.AddDays(-2).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            h1.PatientId = 1;

            HistoryRecord h2 = new HistoryRecord();
            h2.Id = 2;
            h2.Diagnosis = "Гастрит";
            h2.Symptoms = "Боли в животе";
            h2.StartDate = today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            h2.EndDate = "";
            h2.PatientId = 2;

            HistoryRecords.Add(h1);
            HistoryRecords.Add(h2);
            _allHistoryRecords = HistoryRecords.ToList();
        }

        private void UpdateStatistics()
        {
            PatientsCountLabel.Text = Patients.Count.ToString();
            DoctorsCountLabel.Text = Doctors.Count.ToString();
            AppointmentsCountLabel.Text = Appointments.Count.ToString();
            HistoryCountLabel.Text = HistoryRecords.Count.ToString();

            DateTime today = DateTime.Today;
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            int appointmentsToday = 0;
            int appointmentsMonth = 0;
            foreach (Appointment a in Appointments)
            {
                DateTime date;
                if (TryParseDate(a.Date, out date))
                {
                    if (date == today) appointmentsToday++;
                    if (date >= monthStart) appointmentsMonth++;
                }
            }
            AppointmentsTodayMonthLabel.Text = appointmentsToday.ToString() + " / " + appointmentsMonth.ToString();

            int historyToday = 0;
            int historyMonth = 0;
            foreach (HistoryRecord h in HistoryRecords)
            {
                DateTime date;
                if (TryParseDate(h.StartDate, out date))
                {
                    if (date == today) historyToday++;
                    if (date >= monthStart) historyMonth++;
                }
            }
            HistoryTodayMonthLabel.Text = historyToday.ToString() + " / " + historyMonth.ToString();
        }

        private bool TryParseDate(string dateStr, out DateTime result)
        {
            return DateTime.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }

        private void OnTabClicked(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                string tab = "patients";
                if (btn.Text == "Пациенты") tab = "patients";
                else if (btn.Text == "Врачи") tab = "doctors";
                else if (btn.Text == "Записи") tab = "appointments";
                else if (btn.Text == "История") tab = "history";
                else if (btn.Text == "Архив пац.") tab = "patients_archive";
                else if (btn.Text == "Архив врач.") tab = "doctors_archive";

                SwitchTab(tab);
            }
        }

        private void SwitchTab(string tab)
        {
            _currentTab = tab;

            _editingPatient = null;
            _editingDoctor = null;
            _editingAppointment = null;
            _editingHistory = null;

            UpdateTabButtonStyles(tab);

            View content = null;
            if (tab == "patients") content = CreatePatientsView();
            else if (tab == "doctors") content = CreateDoctorsView();
            else if (tab == "appointments") content = CreateAppointmentsView();
            else if (tab == "history") content = CreateHistoryView();
            else if (tab == "patients_archive") content = CreatePatientsArchiveView();
            else if (tab == "doctors_archive") content = CreateDoctorsArchiveView();
            else content = new Label { Text = "Неизвестная вкладка" };

            TabContent.Content = content;
        }

        private void UpdateTabButtonStyles(string activeTab)
        {
            Color primaryColor = Color.FromArgb("#42A5F5");
            Color grayColor = Color.FromArgb("#E0E0E0");

            TabPatients.BackgroundColor = activeTab == "patients" ? primaryColor : grayColor;
            TabPatients.TextColor = activeTab == "patients" ? Colors.White : Colors.Black;

            TabDoctors.BackgroundColor = activeTab == "doctors" ? primaryColor : grayColor;
            TabDoctors.TextColor = activeTab == "doctors" ? Colors.White : Colors.Black;

            TabAppointments.BackgroundColor = activeTab == "appointments" ? primaryColor : grayColor;
            TabAppointments.TextColor = activeTab == "appointments" ? Colors.White : Colors.Black;

            TabHistory.BackgroundColor = activeTab == "history" ? primaryColor : grayColor;
            TabHistory.TextColor = activeTab == "history" ? Colors.White : Colors.Black;

            TabPatientsArchive.BackgroundColor = activeTab == "patients_archive" ? primaryColor : grayColor;
            TabPatientsArchive.TextColor = activeTab == "patients_archive" ? Colors.White : Colors.Black;

            TabDoctorsArchive.BackgroundColor = activeTab == "doctors_archive" ? primaryColor : grayColor;
            TabDoctorsArchive.TextColor = activeTab == "doctors_archive" ? Colors.White : Colors.Black;
        }

        private Button CreateSortButton(string text, string field, string currentField, bool isAsc)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.FontSize = 12;
            btn.Padding = new Thickness(8, 4);
            btn.CornerRadius = 5;

            if (field == currentField)
            {
                btn.BackgroundColor = Color.FromArgb("#42A5F5");
                btn.TextColor = Colors.White;
                btn.Text = text + (isAsc ? " [A-Z]" : " [Z-A]");
            }
            else
            {
                btn.BackgroundColor = Color.FromArgb("#E0E0E0");
                btn.TextColor = Colors.Black;
            }

            return btn;
        }

        #region Patients Tab

        private View CreatePatientsView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label formTitle = new Label();
            formTitle.Text = "Новый пациент";
            formTitle.FontAttributes = FontAttributes.Bold;
            formTitle.FontSize = 16;

            Frame formFrame = new Frame();
            formFrame.BackgroundColor = Color.FromArgb("#E3F2FD");
            formFrame.BorderColor = Color.FromArgb("#42A5F5");
            formFrame.Padding = 10;
            formFrame.CornerRadius = 8;

            VerticalStackLayout formLayout = new VerticalStackLayout();
            formLayout.Spacing = 8;

            _patientFioEntry = new Entry();
            _patientFioEntry.Placeholder = "ФИО";

            _patientBirthdayEntry = new Entry();
            _patientBirthdayEntry.Placeholder = "Дата рождения (дд.мм.гггг)";
            _patientBirthdayEntry.Text = "01.01.2000";

            _patientPhoneEntry = new Entry();
            _patientPhoneEntry.Placeholder = "Телефон";
            _patientPhoneEntry.Text = "+7 () - -";
            _patientPhoneEntry.Keyboard = Keyboard.Telephone;

            _patientAddressEntry = new Entry();
            _patientAddressEntry.Placeholder = "Адрес";

            HorizontalStackLayout buttonsLayout = new HorizontalStackLayout();
            buttonsLayout.Spacing = 10;

            Button saveButton = new Button();
            saveButton.Text = "Добавить";
            saveButton.BackgroundColor = Color.FromArgb("#66BB6A");
            saveButton.TextColor = Colors.White;

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.BackgroundColor = Color.FromArgb("#9E9E9E");
            cancelButton.TextColor = Colors.White;
            cancelButton.IsVisible = false;

            saveButton.Clicked += (s, e) => OnSavePatientClicked(formTitle, saveButton, cancelButton);
            cancelButton.Clicked += (s, e) =>
            {
                _editingPatient = null;
                formTitle.Text = "Новый пациент";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                ClearPatientForm();
            };

            buttonsLayout.Children.Add(saveButton);
            buttonsLayout.Children.Add(cancelButton);

            formLayout.Children.Add(formTitle);
            formLayout.Children.Add(_patientFioEntry);
            formLayout.Children.Add(_patientBirthdayEntry);
            formLayout.Children.Add(_patientPhoneEntry);
            formLayout.Children.Add(_patientAddressEntry);
            formLayout.Children.Add(buttonsLayout);
            formFrame.Content = formLayout;

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск пациентов...";
            searchBar.TextChanged += (s, e) => FilterPatients(e.NewTextValue);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortFioBtn = CreateSortButton("По ФИО", "fio", _patientsSortField, _patientsSortAsc);
            Button sortBirthdayBtn = CreateSortButton("По дате рождения", "birthday", _patientsSortField, _patientsSortAsc);
            Button sortAddressBtn = CreateSortButton("По адресу", "address", _patientsSortField, _patientsSortAsc);

            sortFioBtn.Clicked += (s, e) => { TogglePatientsSort("fio"); SwitchTab("patients"); };
            sortBirthdayBtn.Clicked += (s, e) => { TogglePatientsSort("birthday"); SwitchTab("patients"); };
            sortAddressBtn.Clicked += (s, e) => { TogglePatientsSort("address"); SwitchTab("patients"); };

            sortLayout.Children.Add(sortFioBtn);
            sortLayout.Children.Add(sortBirthdayBtn);
            sortLayout.Children.Add(sortAddressBtn);

            HorizontalStackLayout controlLayout = new HorizontalStackLayout();
            controlLayout.Spacing = 10;

            Button deleteOldButton = new Button();
            deleteOldButton.Text = "Удалить старые";
            deleteOldButton.BackgroundColor = Color.FromArgb("#FF5722");
            deleteOldButton.TextColor = Colors.White;
            deleteOldButton.FontSize = 12;
            deleteOldButton.Clicked += OnDeleteOldPatientsClicked;
            controlLayout.Children.Add(deleteOldButton);

            ApplyPatientsSort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = Patients;
            collectionView.ItemTemplate = new DataTemplate(() => CreatePatientItemTemplate(formTitle, saveButton, cancelButton));

            layout.Children.Add(formFrame);
            layout.Children.Add(searchBar);
            layout.Children.Add(sortLabel);
            layout.Children.Add(sortLayout);
            layout.Children.Add(controlLayout);
            layout.Children.Add(collectionView);

            return layout;
        }

        private void TogglePatientsSort(string field)
        {
            if (_patientsSortField == field)
            {
                _patientsSortAsc = !_patientsSortAsc;
            }
            else
            {
                _patientsSortField = field;
                _patientsSortAsc = true;
            }
        }

        private void ApplyPatientsSort()
        {
            List<Patient> sorted = _allPatients.ToList();

            if (_patientsSortField == "fio")
            {
                if (_patientsSortAsc)
                    sorted = sorted.OrderBy(p => p.Fio).ToList();
                else
                    sorted = sorted.OrderByDescending(p => p.Fio).ToList();
            }
            else if (_patientsSortField == "birthday")
            {
                sorted = sorted.OrderBy(p =>
                {
                    DateTime date;
                    if (TryParseDate(p.Birthday, out date)) return date;
                    return DateTime.MaxValue;
                }).ToList();
                if (!_patientsSortAsc) sorted.Reverse();
            }
            else if (_patientsSortField == "address")
            {
                if (_patientsSortAsc)
                    sorted = sorted.OrderBy(p => p.Address).ToList();
                else
                    sorted = sorted.OrderByDescending(p => p.Address).ToList();
            }

            Patients.Clear();
            foreach (Patient p in sorted)
            {
                Patients.Add(p);
            }
        }

        private View CreatePatientItemTemplate(Label formTitle, Button saveButton, Button cancelButton)
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Colors.White;
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label fioLabel = new Label();
            fioLabel.FontAttributes = FontAttributes.Bold;

            Label infoLabel = new Label();
            infoLabel.FontSize = 12;
            infoLabel.TextColor = Colors.Gray;

            Label addressLabel = new Label();
            addressLabel.FontSize = 12;
            addressLabel.TextColor = Colors.Gray;

            VerticalStackLayout buttonsStack = new VerticalStackLayout();
            buttonsStack.Spacing = 5;

            Button editBtn = new Button();
            editBtn.Text = "Ред.";
            editBtn.BackgroundColor = Color.FromArgb("#FFD54F");
            editBtn.TextColor = Colors.Black;
            editBtn.WidthRequest = 60;
            editBtn.HeightRequest = 35;
            editBtn.Padding = 0;
            editBtn.FontSize = 12;

            Button archiveBtn = new Button();
            archiveBtn.Text = "Архив";
            archiveBtn.BackgroundColor = Color.FromArgb("#FF9800");
            archiveBtn.TextColor = Colors.White;
            archiveBtn.WidthRequest = 60;
            archiveBtn.HeightRequest = 35;
            archiveBtn.Padding = 0;
            archiveBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(editBtn);
            buttonsStack.Children.Add(archiveBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(fioLabel);
            infoStack.Children.Add(infoLabel);
            infoStack.Children.Add(addressLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                Patient p = frame.BindingContext as Patient;
                if (p != null)
                {
                    fioLabel.Text = p.Fio;
                    infoLabel.Text = "Дата рождения: " + p.Birthday + " | Тел: " + p.Telefon;
                    addressLabel.Text = "Адрес: " + p.Address;

                    editBtn.Command = new Command(() =>
                    {
                        _editingPatient = p;
                        _patientFioEntry.Text = p.Fio;
                        _patientBirthdayEntry.Text = p.Birthday;
                        _patientPhoneEntry.Text = p.Telefon;
                        _patientAddressEntry.Text = p.Address;
                        formTitle.Text = "Редактирование пациента";
                        saveButton.Text = "Сохранить";
                        cancelButton.IsVisible = true;
                    });

                    archiveBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Переместить пациента " + p.Fio + " в архив?", "Да", "Нет");
                        if (confirm) MovePatientToArchive(p);
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить пациента " + p.Fio + "?", "Да", "Нет");
                        if (confirm) DeletePatient(p);
                    });
                }
            };

            return frame;
        }

        private void OnSavePatientClicked(Label formTitle, Button saveButton, Button cancelButton)
        {
            if (string.IsNullOrWhiteSpace(_patientFioEntry.Text))
            {
                DisplayAlert("Ошибка", "ФИО обязательно для заполнения", "OK");
                return;
            }

            if (_editingPatient != null)
            {
                _editingPatient.Fio = _patientFioEntry.Text.Trim();
                _editingPatient.Birthday = _patientBirthdayEntry.Text != null ? _patientBirthdayEntry.Text.Trim() : "";
                _editingPatient.Telefon = _patientPhoneEntry.Text != null ? _patientPhoneEntry.Text.Trim() : "";
                _editingPatient.Address = _patientAddressEntry.Text != null ? _patientAddressEntry.Text.Trim() : "";

                _editingPatient = null;
                formTitle.Text = "Новый пациент";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                RefreshPatientsList();
            }
            else
            {
                int newId = 1;
                if (Patients.Count > 0)
                {
                    foreach (Patient p in Patients)
                    {
                        if (p.Id >= newId) newId = p.Id + 1;
                    }
                }

                Patient newPatient = new Patient();
                newPatient.Id = newId;
                newPatient.Fio = _patientFioEntry.Text.Trim();
                newPatient.Birthday = _patientBirthdayEntry.Text != null ? _patientBirthdayEntry.Text.Trim() : "";
                newPatient.Telefon = _patientPhoneEntry.Text != null ? _patientPhoneEntry.Text.Trim() : "";
                newPatient.Address = _patientAddressEntry.Text != null ? _patientAddressEntry.Text.Trim() : "";

                Patients.Add(newPatient);
                _allPatients.Add(newPatient);
            }

            ClearPatientForm();
            UpdateStatistics();
            SwitchTab("patients");
        }

        private void ClearPatientForm()
        {
            if (_patientFioEntry != null) _patientFioEntry.Text = "";
            if (_patientBirthdayEntry != null) _patientBirthdayEntry.Text = "01.01.2000";
            if (_patientPhoneEntry != null) _patientPhoneEntry.Text = "+7 () - -";
            if (_patientAddressEntry != null) _patientAddressEntry.Text = "";
        }

        private void FilterPatients(string query)
        {
            Patients.Clear();
            List<Patient> filtered;

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allPatients;
            }
            else
            {
                filtered = new List<Patient>();
                foreach (Patient p in _allPatients)
                {
                    bool match = p.Fio.ToLower().Contains(query.ToLower()) ||
                                 p.Telefon.ToLower().Contains(query.ToLower()) ||
                                 p.Address.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(p);
                }
            }

            foreach (Patient p in filtered)
            {
                Patients.Add(p);
            }
        }

        private void RefreshPatientsList()
        {
            _allPatients = Patients.ToList();
            List<Patient> temp = Patients.ToList();
            Patients.Clear();
            foreach (Patient p in temp)
            {
                Patients.Add(p);
            }
        }

        private void MovePatientToArchive(Patient patient)
        {
            Patients.Remove(patient);
            _allPatients.Remove(patient);
            patient.ArchiveDate = DateTime.Today.ToString("dd.MM.yyyy", 
                CultureInfo.InvariantCulture);
            PatientsArchive.Add(patient);
            _allPatientsArchive.Add(patient);
            UpdateStatistics();
        }

        private void DeletePatient(Patient patient)
        {
            Patients.Remove(patient);
            _allPatients.Remove(patient);

            List<Appointment> appointmentsToRemove = new List<Appointment>();
            foreach (Appointment a in Appointments)
            {
                if (a.PatientId == patient.Id) appointmentsToRemove.Add(a);
            }
            foreach (Appointment a in appointmentsToRemove)
            {
                Appointments.Remove(a);
                _allAppointments.Remove(a);
            }

            List<HistoryRecord> historiesToRemove = new List<HistoryRecord>();
            foreach (HistoryRecord h in HistoryRecords)
            {
                if (h.PatientId == patient.Id) historiesToRemove.Add(h);
            }
            foreach (HistoryRecord h in historiesToRemove)
            {
                HistoryRecords.Remove(h);
                _allHistoryRecords.Remove(h);
            }

            UpdateStatistics();
        }

        private async void OnDeleteOldPatientsClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Подтверждение", "Удалить пациентов без записей за последний год?", "Да", "Нет");
            if (!confirm) return;

            DateTime oneYearAgo = DateTime.Today.AddYears(-1);
            List<Patient> patientsToArchive = new List<Patient>();

            foreach (Patient p in Patients.ToList())
            {
                bool hasRecentAppointment = false;
                foreach (Appointment a in Appointments)
                {
                    if (a.PatientId == p.Id)
                    {
                        DateTime date;
                        if (TryParseDate(a.Date, out date) && date >= oneYearAgo)
                        {
                            hasRecentAppointment = true;
                            break;
                        }
                    }
                }

                if (!hasRecentAppointment)
                {
                    patientsToArchive.Add(p);
                }
            }

            foreach (Patient p in patientsToArchive)
            {
                MovePatientToArchive(p);
            }

            await DisplayAlert("Готово", "Перемещено в архив: " + patientsToArchive.Count.ToString() + " пациентов", "OK");
            SwitchTab("patients");
        }

        #endregion

        #region Doctors Tab

        private View CreateDoctorsView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label formTitle = new Label();
            formTitle.Text = "Новый врач";
            formTitle.FontAttributes = FontAttributes.Bold;
            formTitle.FontSize = 16;

            Frame formFrame = new Frame();
            formFrame.BackgroundColor = Color.FromArgb("#E3F2FD");
            formFrame.BorderColor = Color.FromArgb("#42A5F5");
            formFrame.Padding = 10;
            formFrame.CornerRadius = 8;

            VerticalStackLayout formLayout = new VerticalStackLayout();
            formLayout.Spacing = 8;

            _doctorFioEntry = new Entry();
            _doctorFioEntry.Placeholder = "ФИО";

            _doctorPhoneEntry = new Entry();
            _doctorPhoneEntry.Placeholder = "Телефон";
            _doctorPhoneEntry.Text = "+7 () - -";
            _doctorPhoneEntry.Keyboard = Keyboard.Telephone;

            _doctorSpecEntry = new Entry();
            _doctorSpecEntry.Placeholder = "Специальность";

            HorizontalStackLayout buttonsLayout = new HorizontalStackLayout();
            buttonsLayout.Spacing = 10;

            Button saveButton = new Button();
            saveButton.Text = "Добавить";
            saveButton.BackgroundColor = Color.FromArgb("#66BB6A");
            saveButton.TextColor = Colors.White;

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.BackgroundColor = Color.FromArgb("#9E9E9E");
            cancelButton.TextColor = Colors.White;
            cancelButton.IsVisible = false;

            saveButton.Clicked += (s, e) => OnSaveDoctorClicked(formTitle, saveButton, cancelButton);
            cancelButton.Clicked += (s, e) =>
            {
                _editingDoctor = null;
                formTitle.Text = "Новый врач";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                ClearDoctorForm();
            };

            buttonsLayout.Children.Add(saveButton);
            buttonsLayout.Children.Add(cancelButton);

            formLayout.Children.Add(formTitle);
            formLayout.Children.Add(_doctorFioEntry);
            formLayout.Children.Add(_doctorPhoneEntry);
            formLayout.Children.Add(_doctorSpecEntry);
            formLayout.Children.Add(buttonsLayout);
            formFrame.Content = formLayout;

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск врачей...";
            searchBar.TextChanged += (s, e) => FilterDoctors(e.NewTextValue);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortFioBtn = CreateSortButton("По ФИО", "fio", _doctorsSortField, _doctorsSortAsc);
            Button sortSpecBtn = CreateSortButton("По специальности", "speciality", _doctorsSortField, _doctorsSortAsc);

            sortFioBtn.Clicked += (s, e) => { ToggleDoctorsSort("fio"); SwitchTab("doctors"); };
            sortSpecBtn.Clicked += (s, e) => { ToggleDoctorsSort("speciality"); SwitchTab("doctors"); };

            sortLayout.Children.Add(sortFioBtn);
            sortLayout.Children.Add(sortSpecBtn);

            ApplyDoctorsSort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = Doctors;
            collectionView.ItemTemplate = new DataTemplate(() => CreateDoctorItemTemplate(formTitle, saveButton, cancelButton));

            layout.Children.Add(formFrame);
            layout.Children.Add(searchBar);
            layout.Children.Add(sortLabel);
            layout.Children.Add(sortLayout);
            layout.Children.Add(collectionView);

            return layout;
        }

        private void ToggleDoctorsSort(string field)
        {
            if (_doctorsSortField == field)
            {
                _doctorsSortAsc = !_doctorsSortAsc;
            }
            else
            {
                _doctorsSortField = field;
                _doctorsSortAsc = true;
            }
        }

        private void ApplyDoctorsSort()
        {
            List<Doctor> sorted = _allDoctors.ToList();

            if (_doctorsSortField == "fio")
            {
                if (_doctorsSortAsc)
                    sorted = sorted.OrderBy(d => d.Fio).ToList();
                else
                    sorted = sorted.OrderByDescending(d => d.Fio).ToList();
            }
            else if (_doctorsSortField == "speciality")
            {
                if (_doctorsSortAsc)
                    sorted = sorted.OrderBy(d => d.Speciality).ToList();
                else
                    sorted = sorted.OrderByDescending(d => d.Speciality).ToList();
            }

            Doctors.Clear();
            foreach (Doctor d in sorted)
            {
                Doctors.Add(d);
            }
        }

        private View CreateDoctorItemTemplate(Label formTitle, Button saveButton, Button cancelButton)
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Colors.White;
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label fioLabel = new Label();
            fioLabel.FontAttributes = FontAttributes.Bold;

            Label infoLabel = new Label();
            infoLabel.FontSize = 12;
            infoLabel.TextColor = Colors.Gray;

            HorizontalStackLayout buttonsStack = new HorizontalStackLayout();
            buttonsStack.Spacing = 5;

            Button editBtn = new Button();
            editBtn.Text = "Ред.";
            editBtn.BackgroundColor = Color.FromArgb("#FFD54F");
            editBtn.TextColor = Colors.Black;
            editBtn.WidthRequest = 60;
            editBtn.HeightRequest = 35;
            editBtn.Padding = 0;
            editBtn.FontSize = 12;

            Button archiveBtn = new Button();
            archiveBtn.Text = "Архив";
            archiveBtn.BackgroundColor = Color.FromArgb("#FF9800");
            archiveBtn.TextColor = Colors.White;
            archiveBtn.WidthRequest = 60;
            archiveBtn.HeightRequest = 35;
            archiveBtn.Padding = 0;
            archiveBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(editBtn);
            buttonsStack.Children.Add(archiveBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(fioLabel);
            infoStack.Children.Add(infoLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                Doctor d = frame.BindingContext as Doctor;
                if (d != null)
                {
                    fioLabel.Text = d.Fio;
                    infoLabel.Text = "Тел: " + d.Telefon + " | Специальность: " + d.Speciality;

                    editBtn.Command = new Command(() =>
                    {
                        _editingDoctor = d;
                        _doctorFioEntry.Text = d.Fio;
                        _doctorPhoneEntry.Text = d.Telefon;
                        _doctorSpecEntry.Text = d.Speciality;
                        formTitle.Text = "Редактирование врача";
                        saveButton.Text = "Сохранить";
                        cancelButton.IsVisible = true;
                    });

                    archiveBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Переместить врача " + d.Fio + " в архив?", "Да", "Нет");
                        if (confirm) MoveDoctorToArchive(d);
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить врача " + d.Fio + "?", "Да", "Нет");
                        if (confirm) DeleteDoctor(d);
                    });
                }
            };

            return frame;
        }

        private void OnSaveDoctorClicked(Label formTitle, Button saveButton, Button cancelButton)
        {
            if (string.IsNullOrWhiteSpace(_doctorFioEntry.Text) || string.IsNullOrWhiteSpace(_doctorSpecEntry.Text))
            {
                DisplayAlert("Ошибка", "ФИО и специальность обязательны", "OK");
                return;
            }

            if (_editingDoctor != null)
            {
                _editingDoctor.Fio = _doctorFioEntry.Text.Trim();
                _editingDoctor.Telefon = _doctorPhoneEntry.Text != null ? _doctorPhoneEntry.Text.Trim() : "";
                _editingDoctor.Speciality = _doctorSpecEntry.Text.Trim();

                _editingDoctor = null;
                formTitle.Text = "Новый врач";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                RefreshDoctorsList();
            }
            else
            {
                int newId = 1;
                if (Doctors.Count > 0)
                {
                    foreach (Doctor d in Doctors)
                    {
                        if (d.Id >= newId) newId = d.Id + 1;
                    }
                }

                Doctor newDoctor = new Doctor();
                newDoctor.Id = newId;
                newDoctor.Fio = _doctorFioEntry.Text.Trim();
                newDoctor.Telefon = _doctorPhoneEntry.Text != null ? _doctorPhoneEntry.Text.Trim() : "";
                newDoctor.Speciality = _doctorSpecEntry.Text.Trim();

                Doctors.Add(newDoctor);
                _allDoctors.Add(newDoctor);
            }

            ClearDoctorForm();
            UpdateStatistics();
            SwitchTab("doctors");
        }

        private void ClearDoctorForm()
        {
            if (_doctorFioEntry != null) _doctorFioEntry.Text = "";
            if (_doctorPhoneEntry != null) _doctorPhoneEntry.Text = "+7 () - -";
            if (_doctorSpecEntry != null) _doctorSpecEntry.Text = "";
        }

        private void FilterDoctors(string query)
        {
            Doctors.Clear();
            List<Doctor> filtered;

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allDoctors;
            }
            else
            {
                filtered = new List<Doctor>();
                foreach (Doctor d in _allDoctors)
                {
                    bool match = d.Fio.ToLower().Contains(query.ToLower()) ||
                                 d.Telefon.ToLower().Contains(query.ToLower()) ||
                                 d.Speciality.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(d);
                }
            }

            foreach (Doctor d in filtered)
            {
                Doctors.Add(d);
            }
        }

        private void RefreshDoctorsList()
        {
            _allDoctors = Doctors.ToList();
            List<Doctor> temp = Doctors.ToList();
            Doctors.Clear();
            foreach (Doctor d in temp)
            {
                Doctors.Add(d);
            }
        }

        private void MoveDoctorToArchive(Doctor doctor)
        {
            Doctors.Remove(doctor);
            _allDoctors.Remove(doctor);
            doctor.ArchiveDate = DateTime.Today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            DoctorsArchive.Add(doctor);
            _allDoctorsArchive.Add(doctor);
            UpdateStatistics();
        }

        private void DeleteDoctor(Doctor doctor)
        {
            Doctors.Remove(doctor);
            _allDoctors.Remove(doctor);

            List<Appointment> appointmentsToRemove = new List<Appointment>();
            foreach (Appointment a in Appointments)
            {
                if (a.DoctorId == doctor.Id) appointmentsToRemove.Add(a);
            }
            foreach (Appointment a in appointmentsToRemove)
            {
                Appointments.Remove(a);
                _allAppointments.Remove(a);
            }

            UpdateStatistics();
        }

        #endregion

        #region Appointments Tab

        private View CreateAppointmentsView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label formTitle = new Label();
            formTitle.Text = "Новая запись";
            formTitle.FontAttributes = FontAttributes.Bold;
            formTitle.FontSize = 16;

            Frame formFrame = new Frame();
            formFrame.BackgroundColor = Color.FromArgb("#E3F2FD");
            formFrame.BorderColor = Color.FromArgb("#42A5F5");
            formFrame.Padding = 10;
            formFrame.CornerRadius = 8;

            VerticalStackLayout formLayout = new VerticalStackLayout();
            formLayout.Spacing = 8;

            Label dateLabel = new Label();
            dateLabel.Text = "Дата:";

            _appointmentDatePicker = new DatePicker();
            _appointmentDatePicker.Date = DateTime.Today;

            Label timeLabel = new Label();
            timeLabel.Text = "Время:";

            _appointmentTimePicker = new TimePicker();
            _appointmentTimePicker.Time = TimeSpan.FromHours(9);
            _appointmentTimePicker.Format = "HH:mm";

            _appointmentPatientPicker = new Picker();
            _appointmentPatientPicker.Title = "Выберите пациента";
            foreach (Patient p in Patients)
            {
                _appointmentPatientPicker.Items.Add(p.Fio);
            }

            _appointmentDoctorPicker = new Picker();
            _appointmentDoctorPicker.Title = "Выберите врача";
            foreach (Doctor d in Doctors)
            {
                _appointmentDoctorPicker.Items.Add(d.Fio);
            }

            HorizontalStackLayout buttonsLayout = new HorizontalStackLayout();
            buttonsLayout.Spacing = 10;

            Button saveButton = new Button();
            saveButton.Text = "Записать";
            saveButton.BackgroundColor = Color.FromArgb("#66BB6A");
            saveButton.TextColor = Colors.White;

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.BackgroundColor = Color.FromArgb("#9E9E9E");
            cancelButton.TextColor = Colors.White;
            cancelButton.IsVisible = false;

            saveButton.Clicked += (s, e) => OnSaveAppointmentClicked(formTitle, saveButton, cancelButton);
            cancelButton.Clicked += (s, e) =>
            {
                _editingAppointment = null;
                formTitle.Text = "Новая запись";
                saveButton.Text = "Записать";
                cancelButton.IsVisible = false;
                ClearAppointmentForm();
            };

            buttonsLayout.Children.Add(saveButton);
            buttonsLayout.Children.Add(cancelButton);

            formLayout.Children.Add(formTitle);
            formLayout.Children.Add(dateLabel);
            formLayout.Children.Add(_appointmentDatePicker);
            formLayout.Children.Add(timeLabel);
            formLayout.Children.Add(_appointmentTimePicker);
            formLayout.Children.Add(_appointmentPatientPicker);
            formLayout.Children.Add(_appointmentDoctorPicker);
            formLayout.Children.Add(buttonsLayout);
            formFrame.Content = formLayout;

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск записей...";
            searchBar.TextChanged += (s, e) => FilterAppointments(e.NewTextValue);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortDateBtn = CreateSortButton("По дате", "date", _appointmentsSortField, _appointmentsSortAsc);
            Button sortTimeBtn = CreateSortButton("По времени", "time", _appointmentsSortField, _appointmentsSortAsc);
            Button sortDoctorBtn = CreateSortButton("По врачу", "doctor", _appointmentsSortField, _appointmentsSortAsc);
            Button sortPatientBtn = CreateSortButton("По пациенту", "patient", _appointmentsSortField, _appointmentsSortAsc);

            sortDateBtn.Clicked += (s, e) => { ToggleAppointmentsSort("date"); SwitchTab("appointments"); };
            sortTimeBtn.Clicked += (s, e) => { ToggleAppointmentsSort("time"); SwitchTab("appointments"); };
            sortDoctorBtn.Clicked += (s, e) => { ToggleAppointmentsSort("doctor"); SwitchTab("appointments"); };
            sortPatientBtn.Clicked += (s, e) => { ToggleAppointmentsSort("patient"); SwitchTab("appointments"); };

            sortLayout.Children.Add(sortDateBtn);
            sortLayout.Children.Add(sortTimeBtn);
            sortLayout.Children.Add(sortDoctorBtn);
            sortLayout.Children.Add(sortPatientBtn);

            HorizontalStackLayout controlLayout = new HorizontalStackLayout();
            controlLayout.Spacing = 10;

            Button deleteOldButton = new Button();
            deleteOldButton.Text = "Удалить старые (>30 дней)";
            deleteOldButton.BackgroundColor = Color.FromArgb("#FF5722");
            deleteOldButton.TextColor = Colors.White;
            deleteOldButton.FontSize = 12;
            deleteOldButton.Clicked += OnDeleteOldAppointmentsClicked;
            controlLayout.Children.Add(deleteOldButton);

            ApplyAppointmentsSort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = Appointments;
            collectionView.ItemTemplate = new DataTemplate(() => CreateAppointmentItemTemplate(formTitle, saveButton, cancelButton));

            layout.Children.Add(formFrame);
            layout.Children.Add(searchBar);
            layout.Children.Add(sortLabel);
            layout.Children.Add(sortLayout);
            layout.Children.Add(controlLayout);
            layout.Children.Add(collectionView);

            return layout;
        }

        private void ToggleAppointmentsSort(string field)
        {
            if (_appointmentsSortField == field)
            {
                _appointmentsSortAsc = !_appointmentsSortAsc;
            }
            else
            {
                _appointmentsSortField = field;
                _appointmentsSortAsc = true;
            }
        }

        private void ApplyAppointmentsSort()
        {
            List<Appointment> sorted = _allAppointments.ToList();

            if (_appointmentsSortField == "date")
            {
                sorted = sorted.OrderBy(a =>
                {
                    DateTime date;
                    if (TryParseDate(a.Date, out date)) return date;
                    return DateTime.MaxValue;
                }).ToList();
                if (!_appointmentsSortAsc) sorted.Reverse();
            }
            else if (_appointmentsSortField == "time")
            {
                sorted = sorted.OrderBy(a =>
                {
                    TimeSpan time;
                    if (TimeSpan.TryParse(a.Time, out time)) return time;
                    return TimeSpan.MaxValue;
                }).ToList();
                if (!_appointmentsSortAsc) sorted.Reverse();
            }
            else if (_appointmentsSortField == "doctor")
            {
                sorted = sorted.OrderBy(a =>
                {
                    foreach (Doctor d in Doctors)
                    {
                        if (d.Id == a.DoctorId) return d.Fio;
                    }
                    return "";
                }).ToList();
                if (!_appointmentsSortAsc) sorted.Reverse();
            }
            else if (_appointmentsSortField == "patient")
            {
                sorted = sorted.OrderBy(a =>
                {
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == a.PatientId) return p.Fio;
                    }
                    return "";
                }).ToList();
                if (!_appointmentsSortAsc) sorted.Reverse();
            }

            Appointments.Clear();
            foreach (Appointment a in sorted)
            {
                Appointments.Add(a);
            }
        }

        private View CreateAppointmentItemTemplate(Label formTitle, Button saveButton, Button cancelButton)
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Colors.White;
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label dateTimeLabel = new Label();
            dateTimeLabel.FontAttributes = FontAttributes.Bold;

            Label infoLabel = new Label();
            infoLabel.FontSize = 12;
            infoLabel.TextColor = Colors.Gray;

            HorizontalStackLayout buttonsStack = new HorizontalStackLayout();
            buttonsStack.Spacing = 5;

            Button editBtn = new Button();
            editBtn.Text = "Ред.";
            editBtn.BackgroundColor = Color.FromArgb("#FFD54F");
            editBtn.TextColor = Colors.Black;
            editBtn.WidthRequest = 60;
            editBtn.HeightRequest = 35;
            editBtn.Padding = 0;
            editBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(editBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(dateTimeLabel);
            infoStack.Children.Add(infoLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                Appointment a = frame.BindingContext as Appointment;
                if (a != null)
                {
                    dateTimeLabel.Text = "Дата: " + a.Date + " | Время: " + a.Time;

                    string doctorName = "Неизвестный врач";
                    foreach (Doctor d in Doctors)
                    {
                        if (d.Id == a.DoctorId)
                        {
                            doctorName = d.Fio;
                            break;
                        }
                    }

                    string patientName = "Неизвестный пациент";
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == a.PatientId)
                        {
                            patientName = p.Fio;
                            break;
                        }
                    }

                    infoLabel.Text = "Врач: " + doctorName + " | Пациент: " + patientName;

                    editBtn.Command = new Command(() =>
                    {
                        _editingAppointment = a;
                        DateTime date;
                        if (TryParseDate(a.Date, out date))
                        {
                            _appointmentDatePicker.Date = date;
                        }

                        TimeSpan time;
                        if (TimeSpan.TryParse(a.Time, out time))
                        {
                            _appointmentTimePicker.Time = time;
                        }

                        int doctorIndex = -1;
                        int patientIndex = -1;
                        int idx = 0;
                        foreach (Doctor d in Doctors)
                        {
                            if (d.Id == a.DoctorId) doctorIndex = idx;
                            idx++;
                        }
                        idx = 0;
                        foreach (Patient p in Patients)
                        {
                            if (p.Id == a.PatientId) patientIndex = idx;
                            idx++;
                        }

                        if (doctorIndex >= 0) _appointmentDoctorPicker.SelectedIndex = doctorIndex;
                        if (patientIndex >= 0) _appointmentPatientPicker.SelectedIndex = patientIndex;

                        formTitle.Text = "Редактирование записи";
                        saveButton.Text = "Сохранить";
                        cancelButton.IsVisible = true;
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить запись?", "Да", "Нет");
                        if (confirm) DeleteAppointment(a);
                    });
                }
            };

            return frame;
        }

        private void OnSaveAppointmentClicked(Label formTitle, Button saveButton, Button cancelButton)
        {
            if (_appointmentPatientPicker.SelectedIndex < 0 || _appointmentDoctorPicker.SelectedIndex < 0)
            {
                DisplayAlert("Ошибка", "Выберите пациента и врача", "OK");
                return;
            }

            string date = FormatDate(_appointmentDatePicker?.Date);
            string time = FormatTime(_appointmentTimePicker?.Time);

            Patient selectedPatient = null;
            int idx = 0;
            foreach (Patient p in Patients)

            {
                if (idx == _appointmentPatientPicker.SelectedIndex)
                {
                    selectedPatient = p;
                    break;
                }
                idx++;
            }

            Doctor selectedDoctor = null;
            idx = 0;
            foreach (Doctor d in Doctors)
            {
                if (idx == _appointmentDoctorPicker.SelectedIndex)
                {
                    selectedDoctor = d;
                    break;
                }
                idx++;
            }

            if (selectedPatient == null || selectedDoctor == null)
            {
                DisplayAlert("Ошибка", "Ошибка выбора пациента или врача", "OK");
                return;
            }

            if (_editingAppointment != null)
            {
                _editingAppointment.Date = date;
                _editingAppointment.Time = time;
                _editingAppointment.PatientId = selectedPatient.Id;
                _editingAppointment.DoctorId = selectedDoctor.Id;

                _editingAppointment = null;
                formTitle.Text = "Новая запись";
                saveButton.Text = "Записать";
                cancelButton.IsVisible = false;
                RefreshAppointmentsList();
            }
            else
            {
                int newId = 1;
                if (Appointments.Count > 0)
                {
                    foreach (Appointment a in Appointments)
                    {
                        if (a.Id >= newId) newId = a.Id + 1;
                    }
                }

                Appointment newAppointment = new Appointment();
                newAppointment.Id = newId;
                newAppointment.Date = date;
                newAppointment.Time = time;
                newAppointment.PatientId = selectedPatient.Id;
                newAppointment.DoctorId = selectedDoctor.Id;

                Appointments.Add(newAppointment);
                _allAppointments.Add(newAppointment);
            }

            ClearAppointmentForm();
            UpdateStatistics();
            SwitchTab("appointments");
        }

        private void ClearAppointmentForm()
        {
            if (_appointmentDatePicker != null) _appointmentDatePicker.Date = DateTime.Today;
            if (_appointmentTimePicker != null) _appointmentTimePicker.Time = TimeSpan.FromHours(9);
            if (_appointmentPatientPicker != null) _appointmentPatientPicker.SelectedIndex = -1;
            if (_appointmentDoctorPicker != null) _appointmentDoctorPicker.SelectedIndex = -1;
        }

        private void FilterAppointments(string query)
        {
            Appointments.Clear();
            List<Appointment> filtered = new List<Appointment>();

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allAppointments;
            }
            else
            {
                foreach (Appointment a in _allAppointments)
                {
                    string doctorName = "";
                    foreach (Doctor d in Doctors)
                    {
                        if (d.Id == a.DoctorId) doctorName = d.Fio;
                    }

                    string patientName = "";
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == a.PatientId) patientName = p.Fio;
                    }

                    bool match = a.Date.ToLower().Contains(query.ToLower()) ||
                                 a.Time.ToLower().Contains(query.ToLower()) ||
                                 doctorName.ToLower().Contains(query.ToLower()) ||
                                 patientName.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(a);
                }
            }

            foreach (Appointment a in filtered)
            {
                Appointments.Add(a);
            }
        }

        private void RefreshAppointmentsList()
        {
            _allAppointments = Appointments.ToList();
            List<Appointment> temp = Appointments.ToList();
            Appointments.Clear();
            foreach (Appointment a in temp)
            {
                Appointments.Add(a);
            }
        }

        private void DeleteAppointment(Appointment appointment)
        {
            Appointments.Remove(appointment);
            _allAppointments.Remove(appointment);
            UpdateStatistics();
        }

        private async void OnDeleteOldAppointmentsClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Подтверждение", "Удалить записи старше 30 дней?", "Да", "Нет");
            if (!confirm) return;

            DateTime cutoffDate = DateTime.Today.AddDays(-30);
            List<Appointment> toRemove = new List<Appointment>();

            foreach (Appointment a in Appointments)
            {
                DateTime date;
                if (TryParseDate(a.Date, out date) && date < cutoffDate)
                {
                    toRemove.Add(a);
                }
            }

            foreach (Appointment a in toRemove)
            {
                Appointments.Remove(a);
                _allAppointments.Remove(a);
            }

            await DisplayAlert("Готово", "Удалено записей: " + toRemove.Count.ToString(), "OK");
            UpdateStatistics();
            SwitchTab("appointments");
        }

        #endregion

        #region History Tab

        private View CreateHistoryView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label formTitle = new Label();
            formTitle.Text = "Новая история болезни";
            formTitle.FontAttributes = FontAttributes.Bold;
            formTitle.FontSize = 16;

            Frame formFrame = new Frame();
            formFrame.BackgroundColor = Color.FromArgb("#E3F2FD");
            formFrame.BorderColor = Color.FromArgb("#42A5F5");
            formFrame.Padding = 10;
            formFrame.CornerRadius = 8;

            VerticalStackLayout formLayout = new VerticalStackLayout();
            formLayout.Spacing = 8;

            _historyDiagnosisEntry = new Entry();
            _historyDiagnosisEntry.Placeholder = "Диагноз";

            _historySymptomsEntry = new Entry();
            _historySymptomsEntry.Placeholder = "Симптомы";

            Grid datesLayout = new Grid();
            datesLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            datesLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            datesLayout.ColumnSpacing = 10;

            VerticalStackLayout startLayout = new VerticalStackLayout();
            Label startLabel = new Label();
            startLabel.Text = "Начало болезни:";
            _historyStartPicker = new DatePicker();
            _historyStartPicker.Date = DateTime.Today;
            startLayout.Children.Add(startLabel);
            startLayout.Children.Add(_historyStartPicker);

            VerticalStackLayout endLayout = new VerticalStackLayout();
            Label endLabel = new Label();
            endLabel.Text = "Окончание:";
            _historyEndPicker = new DatePicker();
            _historyEndPicker.Date = DateTime.Today;
            endLayout.Children.Add(endLabel);
            endLayout.Children.Add(_historyEndPicker);

            datesLayout.Add(startLayout, 0, 0);
            datesLayout.Add(endLayout, 1, 0);

            _historyPatientPicker = new Picker();
            _historyPatientPicker.Title = "Выберите пациента";
            foreach (Patient p in Patients)
            {
                _historyPatientPicker.Items.Add(p.Fio);
            }

            HorizontalStackLayout buttonsLayout = new HorizontalStackLayout();
            buttonsLayout.Spacing = 10;

            Button saveButton = new Button();
            saveButton.Text = "Добавить";
            saveButton.BackgroundColor = Color.FromArgb("#66BB6A");
            saveButton.TextColor = Colors.White;

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.BackgroundColor = Color.FromArgb("#9E9E9E");
            cancelButton.TextColor = Colors.White;
            cancelButton.IsVisible = false;

            saveButton.Clicked += (s, e) => OnSaveHistoryClicked(formTitle, saveButton, cancelButton);
            cancelButton.Clicked += (s, e) =>
            {
                _editingHistory = null;
                formTitle.Text = "Новая история болезни";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                ClearHistoryForm();
            };

            buttonsLayout.Children.Add(saveButton);
            buttonsLayout.Children.Add(cancelButton);

            formLayout.Children.Add(formTitle);
            formLayout.Children.Add(_historyDiagnosisEntry);
            formLayout.Children.Add(_historySymptomsEntry);
            formLayout.Children.Add(datesLayout);
            formLayout.Children.Add(_historyPatientPicker);
            formLayout.Children.Add(buttonsLayout);
            formFrame.Content = formLayout;

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск в истории...";
            searchBar.TextChanged += (s, e) => FilterHistory(e.NewTextValue);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortDiagnosisBtn = CreateSortButton("По диагнозу", "diagnosis", _historySortField, _historySortAsc);
            Button sortStartDateBtn = CreateSortButton("По дате начала", "startdate", _historySortField, _historySortAsc);
            Button sortPatientBtn = CreateSortButton("По пациенту", "patient", _historySortField, _historySortAsc);

            sortDiagnosisBtn.Clicked += (s, e) => { ToggleHistorySort("diagnosis"); SwitchTab("history"); };
            sortStartDateBtn.Clicked += (s, e) => { ToggleHistorySort("startdate"); SwitchTab("history"); };
            sortPatientBtn.Clicked += (s, e) => { ToggleHistorySort("patient"); SwitchTab("history"); };

            sortLayout.Children.Add(sortDiagnosisBtn);
            sortLayout.Children.Add(sortStartDateBtn);
            sortLayout.Children.Add(sortPatientBtn);

            HorizontalStackLayout controlLayout = new HorizontalStackLayout();
            controlLayout.Spacing = 10;

            Button deleteOldButton = new Button();
            deleteOldButton.Text = "Удалить старые (>1 год)";
            deleteOldButton.BackgroundColor = Color.FromArgb("#FF5722");
            deleteOldButton.TextColor = Colors.White;
            deleteOldButton.FontSize = 12;
            deleteOldButton.Clicked += OnDeleteOldHistoryClicked;
            controlLayout.Children.Add(deleteOldButton);

            ApplyHistorySort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = HistoryRecords;
            collectionView.ItemTemplate = new DataTemplate(() => CreateHistoryItemTemplate(formTitle, saveButton, cancelButton));

            layout.Children.Add(formFrame);
            layout.Children.Add(searchBar);
            layout.Children.Add(sortLabel);
            layout.Children.Add(sortLayout);
            layout.Children.Add(controlLayout);
            layout.Children.Add(collectionView);

            return layout;
        }

        private void ToggleHistorySort(string field)
        {
            if (_historySortField == field)
            {
                _historySortAsc = !_historySortAsc;
            }
            else
            {
                _historySortField = field;
                _historySortAsc = true;
            }
        }

        private void ApplyHistorySort()
        {
            List<HistoryRecord> sorted = _allHistoryRecords.ToList();

            if (_historySortField == "diagnosis")
            {
                if (_historySortAsc)
                    sorted = sorted.OrderBy(h => h.Diagnosis).ToList();
                else
                    sorted = sorted.OrderByDescending(h => h.Diagnosis).ToList();
            }
            else if (_historySortField == "startdate")
            {
                sorted = sorted.OrderBy(h =>
                {
                    DateTime date;
                    if (TryParseDate(h.StartDate, out date)) return date;
                    return DateTime.MaxValue;
                }).ToList();
                if (!_historySortAsc) sorted.Reverse();
            }
            else if (_historySortField == "patient")
            {
                sorted = sorted.OrderBy(h =>
                {
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == h.PatientId) return p.Fio;
                    }
                    return "";
                }).ToList();
                if (!_historySortAsc) sorted.Reverse();
            }

            HistoryRecords.Clear();
            foreach (HistoryRecord h in sorted)
            {
                HistoryRecords.Add(h);
            }
        }

        private View CreateHistoryItemTemplate(Label formTitle, Button saveButton, Button cancelButton)
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Colors.White;
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label diagnosisLabel = new Label();
            diagnosisLabel.FontAttributes = FontAttributes.Bold;

            Label symptomsLabel = new Label();
            symptomsLabel.FontSize = 12;
            symptomsLabel.TextColor = Colors.Gray;

            Label datesLabel = new Label();
            datesLabel.FontSize = 12;
            datesLabel.TextColor = Colors.Gray;

            Label patientLabel = new Label();
            patientLabel.FontSize = 12;
            patientLabel.TextColor = Color.FromArgb("#42A5F5");

            HorizontalStackLayout buttonsStack = new HorizontalStackLayout();
            buttonsStack.Spacing = 5;

            Button editBtn = new Button();
            editBtn.Text = "Ред.";
            editBtn.BackgroundColor = Color.FromArgb("#FFD54F");
            editBtn.TextColor = Colors.Black;
            editBtn.WidthRequest = 60;
            editBtn.HeightRequest = 35;
            editBtn.Padding = 0;
            editBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(editBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(diagnosisLabel);
            infoStack.Children.Add(symptomsLabel);
            infoStack.Children.Add(datesLabel);
            infoStack.Children.Add(patientLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                HistoryRecord h = frame.BindingContext as HistoryRecord;
                if (h != null)
                {
                    diagnosisLabel.Text = "Диагноз: " + h.Diagnosis;
                    symptomsLabel.Text = "Симптомы: " + h.Symptoms;

                    string endDate = string.IsNullOrEmpty(h.EndDate) ? "настоящее время" : h.EndDate;
                    datesLabel.Text = "Период: " + h.StartDate + " - " + endDate;

                    string patientName = "Неизвестный пациент";
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == h.PatientId)
                        {
                            patientName = p.Fio;
                            break;
                        }
                    }
                    patientLabel.Text = "Пациент: " + patientName;

                    editBtn.Command = new Command(() =>
                    {
                        _editingHistory = h;
                        _historyDiagnosisEntry.Text = h.Diagnosis;
                        _historySymptomsEntry.Text = h.Symptoms;

                        DateTime startDate;
                        if (TryParseDate(h.StartDate, out startDate))
                        {
                            _historyStartPicker.Date = startDate;
                        }

                        if (!string.IsNullOrEmpty(h.EndDate))
                        {
                            DateTime endDateParsed;
                            if (TryParseDate(h.EndDate, out endDateParsed))
                            {
                                _historyEndPicker.Date = endDateParsed;
                            }
                        }

                        int patientIndex = -1;
                        int idx = 0;
                        foreach (Patient p in Patients)
                        {
                            if (p.Id == h.PatientId) patientIndex = idx;
                            idx++;
                        }
                        if (patientIndex >= 0) _historyPatientPicker.SelectedIndex = patientIndex;

                        formTitle.Text = "Редактирование истории";
                        saveButton.Text = "Сохранить";
                        cancelButton.IsVisible = true;
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить запись из истории?", "Да", "Нет");
                        if (confirm) DeleteHistory(h);
                    });
                }
            };

            return frame;
        }

        private string FormatDate(DateTime? date)
        {
            return date?.ToString("dd.MM.yyyy") ?? DateTime.Today.ToString("dd.MM.yyyy");
        }

        private string FormatTime(TimeSpan? time)
        {
            return time?.ToString(@"hh\:mm") ?? "09:00";
        }

        private void OnSaveHistoryClicked(Label formTitle, Button saveButton, Button cancelButton)
        {
            if (string.IsNullOrWhiteSpace(_historyDiagnosisEntry.Text) ||
                string.IsNullOrWhiteSpace(_historySymptomsEntry.Text) ||
                _historyPatientPicker.SelectedIndex < 0)
            {
                DisplayAlert("Ошибка", "Заполните все обязательные поля", "OK");
                return;
            }

            if (_historyEndPicker.Date < _historyStartPicker.Date)
            {
                DisplayAlert("Ошибка", "Дата окончания не может быть раньше даты начала", "OK");
                return;
            }

            string startDate = FormatDate(_historyStartPicker?.Date);
            string endDate = FormatDate(_historyEndPicker?.Date);

            Patient selectedPatient = null;
            int idx = 0;
            foreach (Patient p in Patients)
            {
                if (idx == _historyPatientPicker.SelectedIndex)
                {
                    selectedPatient = p;
                    break;
                }
                idx++;
            }

            if (selectedPatient == null)
            {
                DisplayAlert("Ошибка", "Ошибка выбора пациента", "OK");
                return;
            }

            if (_editingHistory != null)
            {
                _editingHistory.Diagnosis = _historyDiagnosisEntry.Text.Trim();
                _editingHistory.Symptoms = _historySymptomsEntry.Text.Trim();
                _editingHistory.StartDate = startDate;
                _editingHistory.EndDate = endDate;
                _editingHistory.PatientId = selectedPatient.Id;

                _editingHistory = null;
                formTitle.Text = "Новая история болезни";
                saveButton.Text = "Добавить";
                cancelButton.IsVisible = false;
                RefreshHistoryList();
            }
            else
            {
                int newId = 1;
                if (HistoryRecords.Count > 0)
                {
                    foreach (HistoryRecord h in HistoryRecords)
                    {
                        if (h.Id >= newId) newId = h.Id + 1;
                    }
                }

                HistoryRecord newHistory = new HistoryRecord();
                newHistory.Id = newId;
                newHistory.Diagnosis = _historyDiagnosisEntry.Text.Trim();
                newHistory.Symptoms = _historySymptomsEntry.Text.Trim();
                newHistory.StartDate = startDate;
                newHistory.EndDate = endDate;
                newHistory.PatientId = selectedPatient.Id;

                HistoryRecords.Add(newHistory);
                _allHistoryRecords.Add(newHistory);
            }

            ClearHistoryForm();
            UpdateStatistics();
            SwitchTab("history");
        }

        private void ClearHistoryForm()
        {
            if (_historyDiagnosisEntry != null) _historyDiagnosisEntry.Text = "";
            if (_historySymptomsEntry != null) _historySymptomsEntry.Text = "";
            if (_historyStartPicker != null) _historyStartPicker.Date = DateTime.Today;
            if (_historyEndPicker != null) _historyEndPicker.Date = DateTime.Today;
            if (_historyPatientPicker != null) _historyPatientPicker.SelectedIndex = -1;
        }

        private void FilterHistory(string query)
        {
            HistoryRecords.Clear();
            List<HistoryRecord> filtered = new List<HistoryRecord>();

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allHistoryRecords;
            }
            else
            {
                foreach (HistoryRecord h in _allHistoryRecords)
                {
                    string patientName = "";
                    foreach (Patient p in Patients)
                    {
                        if (p.Id == h.PatientId) patientName = p.Fio;
                    }

                    bool match = h.Diagnosis.ToLower().Contains(query.ToLower()) ||
                                 h.Symptoms.ToLower().Contains(query.ToLower()) ||
                                 h.StartDate.ToLower().Contains(query.ToLower()) ||
                                 patientName.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(h);
                }
            }

            foreach (HistoryRecord h in filtered)
            {
                HistoryRecords.Add(h);
            }
        }

        private void RefreshHistoryList()
        {
            _allHistoryRecords = HistoryRecords.ToList();
            List<HistoryRecord> temp = HistoryRecords.ToList();
            HistoryRecords.Clear();
            foreach (HistoryRecord h in temp)
            {
                HistoryRecords.Add(h);
            }
        }

        private void DeleteHistory(HistoryRecord history)
        {
            HistoryRecords.Remove(history);
            _allHistoryRecords.Remove(history);
            UpdateStatistics();
        }

        private async void OnDeleteOldHistoryClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Подтверждение", "Удалить истории старше 1 года?", "Да", "Нет");
            if (!confirm) return;

            DateTime cutoffDate = DateTime.Today.AddYears(-1);
            List<HistoryRecord> toRemove = new List<HistoryRecord>();

            foreach (HistoryRecord h in HistoryRecords)
            {
                DateTime date;
                if (TryParseDate(h.StartDate, out date) && date < cutoffDate)
                {
                    toRemove.Add(h);
                }
            }

            foreach (HistoryRecord h in toRemove)
            {
                HistoryRecords.Remove(h);
                _allHistoryRecords.Remove(h);
            }

            await DisplayAlert("Готово", "Удалено записей: " + toRemove.Count.ToString(), "OK");
            UpdateStatistics();
            SwitchTab("history");
        }

        #endregion

        #region Patients Archive Tab

        private View CreatePatientsArchiveView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label headerLabel = new Label();
            headerLabel.Text = "Архив пациентов";
            headerLabel.FontAttributes = FontAttributes.Bold;
            headerLabel.FontSize = 18;
            layout.Children.Add(headerLabel);

            Frame infoFrame = new Frame();
            infoFrame.BackgroundColor = Color.FromArgb("#FFF3E0");
            infoFrame.Padding = 10;
            infoFrame.CornerRadius = 8;

            Label infoLabel = new Label();
            infoLabel.Text = "В архив перемещаются удаленные пациенты. Их можно восстановить или удалить навсегда.";
            infoFrame.Content = infoLabel;
            layout.Children.Add(infoFrame);

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск в архиве...";
            searchBar.TextChanged += (s, e) => FilterPatientsArchive(e.NewTextValue);
            layout.Children.Add(searchBar);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;
            layout.Children.Add(sortLabel);

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortFioBtn = CreateSortButton("По ФИО", "fio", _patientsArchiveSortField, _patientsArchiveSortAsc);
            Button sortDateBtn = CreateSortButton("По дате архивации", "archivedate", _patientsArchiveSortField, _patientsArchiveSortAsc);

            sortFioBtn.Clicked += (s, e) => { TogglePatientsArchiveSort("fio"); SwitchTab("patients_archive"); };
            sortDateBtn.Clicked += (s, e) => { TogglePatientsArchiveSort("archivedate"); SwitchTab("patients_archive"); };

            sortLayout.Children.Add(sortFioBtn);
            sortLayout.Children.Add(sortDateBtn);
            layout.Children.Add(sortLayout);

            ApplyPatientsArchiveSort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = PatientsArchive;
            collectionView.ItemTemplate = new DataTemplate(() => CreatePatientArchiveItemTemplate());
            layout.Children.Add(collectionView);

            if (PatientsArchive.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "Архив пуст";
                emptyLabel.HorizontalOptions = LayoutOptions.Center;
                emptyLabel.TextColor = Colors.Gray;
                layout.Children.Add(emptyLabel);
            }

            return layout;
        }

        private void TogglePatientsArchiveSort(string field)
        {
            if (_patientsArchiveSortField == field)
            {
                _patientsArchiveSortAsc = !_patientsArchiveSortAsc;
            }
            else
            {
                _patientsArchiveSortField = field;
                _patientsArchiveSortAsc = true;
            }
        }

        private void ApplyPatientsArchiveSort()
        {
            List<Patient> sorted = _allPatientsArchive.ToList();

            if (_patientsArchiveSortField == "fio")
            {
                if (_patientsArchiveSortAsc)
                    sorted = sorted.OrderBy(p => p.Fio).ToList();
                else
                    sorted = sorted.OrderByDescending(p => p.Fio).ToList();
            }
            else if (_patientsArchiveSortField == "archivedate")
            {
                sorted = sorted.OrderBy(p =>
                {
                    DateTime date;
                    if (TryParseDate(p.ArchiveDate, out date)) return date;
                    return DateTime.MaxValue;
                }).ToList();
                if (!_patientsArchiveSortAsc) sorted.Reverse();
            }

            PatientsArchive.Clear();
            foreach (Patient p in sorted)
            {
                PatientsArchive.Add(p);
            }
        }

        private View CreatePatientArchiveItemTemplate()
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Color.FromArgb("#FAFAFA");
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label fioLabel = new Label();
            fioLabel.FontAttributes = FontAttributes.Bold;

            Label infoLabel = new Label();
            infoLabel.FontSize = 12;
            infoLabel.TextColor = Colors.Gray;

            Label archiveDateLabel = new Label();
            archiveDateLabel.FontSize = 12;
            archiveDateLabel.TextColor = Colors.Orange;

            HorizontalStackLayout buttonsStack = new HorizontalStackLayout();
            buttonsStack.Spacing = 5;

            Button restoreBtn = new Button();
            restoreBtn.Text = "Восст.";
            restoreBtn.BackgroundColor = Color.FromArgb("#66BB6A");
            restoreBtn.TextColor = Colors.White;
            restoreBtn.WidthRequest = 70;
            restoreBtn.HeightRequest = 35;
            restoreBtn.Padding = 0;
            restoreBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(restoreBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(fioLabel);
            infoStack.Children.Add(infoLabel);
            infoStack.Children.Add(archiveDateLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                Patient p = frame.BindingContext as Patient;
                if (p != null)
                {
                    fioLabel.Text = p.Fio;
                    infoLabel.Text = "Дата рождения: " + p.Birthday + " | Тел: " + p.Telefon;
                    archiveDateLabel.Text = "Архивирован: " + p.ArchiveDate;

                    restoreBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Восстановить пациента " + p.Fio + "?", "Да", "Нет");
                        if (confirm) RestorePatientFromArchive(p);
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить пациента " + p.Fio + " навсегда?", "Да", "Нет");
                        if (confirm) DeletePatientFromArchive(p);
                    });
                }
            };

            return frame;
        }

        private void FilterPatientsArchive(string query)
        {
            PatientsArchive.Clear();
            List<Patient> filtered;

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allPatientsArchive;
            }
            else
            {
                filtered = new List<Patient>();
                foreach (Patient p in _allPatientsArchive)
                {
                    bool match = p.Fio.ToLower().Contains(query.ToLower()) ||
                                 p.Telefon.ToLower().Contains(query.ToLower()) ||
                                 p.Address.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(p);
                }
            }

            foreach (Patient p in filtered)
            {
                PatientsArchive.Add(p);
            }
        }

        private void RestorePatientFromArchive(Patient patient)
        {
            PatientsArchive.Remove(patient);
            _allPatientsArchive.Remove(patient);
            patient.ArchiveDate = "";
            Patients.Add(patient);
            _allPatients.Add(patient);
            UpdateStatistics();
            SwitchTab("patients_archive");
        }

        private void DeletePatientFromArchive(Patient patient)
        {
            PatientsArchive.Remove(patient);
            _allPatientsArchive.Remove(patient);
            SwitchTab("patients_archive");
        }

        #endregion

        #region Doctors Archive Tab

        private View CreateDoctorsArchiveView()
        {
            VerticalStackLayout layout = new VerticalStackLayout();
            layout.Spacing = 10;

            Label headerLabel = new Label();
            headerLabel.Text = "Архив врачей";
            headerLabel.FontAttributes = FontAttributes.Bold;
            headerLabel.FontSize = 18;
            layout.Children.Add(headerLabel);

            Frame infoFrame = new Frame();
            infoFrame.BackgroundColor = Color.FromArgb("#FFF3E0");
            infoFrame.Padding = 10;
            infoFrame.CornerRadius = 8;

            Label infoLabel = new Label();
            infoLabel.Text = "В архив перемещаются удаленные врачи. Их можно восстановить или удалить навсегда.";
            infoFrame.Content = infoLabel;
            layout.Children.Add(infoFrame);

            SearchBar searchBar = new SearchBar();
            searchBar.Placeholder = "Поиск в архиве...";
            searchBar.TextChanged += (s, e) => FilterDoctorsArchive(e.NewTextValue);
            layout.Children.Add(searchBar);

            // Кнопки сортировки
            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка:";
            sortLabel.FontAttributes = FontAttributes.Bold;
            sortLabel.FontSize = 14;
            layout.Children.Add(sortLabel);

            HorizontalStackLayout sortLayout = new HorizontalStackLayout();
            sortLayout.Spacing = 5;

            Button sortFioBtn = CreateSortButton("По ФИО", "fio", _doctorsArchiveSortField, _doctorsArchiveSortAsc);
            Button sortSpecBtn = CreateSortButton("По специальности", "speciality", _doctorsArchiveSortField, _doctorsArchiveSortAsc);
            Button sortDateBtn = CreateSortButton("По дате архивации", "archivedate", _doctorsArchiveSortField, _doctorsArchiveSortAsc);

            sortFioBtn.Clicked += (s, e) => { ToggleDoctorsArchiveSort("fio"); SwitchTab("doctors_archive"); };
            sortSpecBtn.Clicked += (s, e) => { ToggleDoctorsArchiveSort("speciality"); SwitchTab("doctors_archive"); };
            sortDateBtn.Clicked += (s, e) => { ToggleDoctorsArchiveSort("archivedate"); SwitchTab("doctors_archive"); };

            sortLayout.Children.Add(sortFioBtn);
            sortLayout.Children.Add(sortSpecBtn);
            sortLayout.Children.Add(sortDateBtn);
            layout.Children.Add(sortLayout);

            ApplyDoctorsArchiveSort();

            CollectionView collectionView = new CollectionView();
            collectionView.ItemsSource = DoctorsArchive;
            collectionView.ItemTemplate = new DataTemplate(() => CreateDoctorArchiveItemTemplate());
            layout.Children.Add(collectionView);

            if (DoctorsArchive.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "Архив пуст";
                emptyLabel.HorizontalOptions = LayoutOptions.Center;
                emptyLabel.TextColor = Colors.Gray;
                layout.Children.Add(emptyLabel);
            }

            return layout;
        }

        private void ToggleDoctorsArchiveSort(string field)
        {
            if (_doctorsArchiveSortField == field)
            {
                _doctorsArchiveSortAsc = !_doctorsArchiveSortAsc;
            }
            else
            {
                _doctorsArchiveSortField = field;
                _doctorsArchiveSortAsc = true;
            }
        }

        private void ApplyDoctorsArchiveSort()
        {
            List<Doctor> sorted = _allDoctorsArchive.ToList();

            if (_doctorsArchiveSortField == "fio")
            {
                if (_doctorsArchiveSortAsc)
                    sorted = sorted.OrderBy(d => d.Fio).ToList();
                else
                    sorted = sorted.OrderByDescending(d => d.Fio).ToList();
            }
            else if (_doctorsArchiveSortField == "speciality")
            {
                if (_doctorsArchiveSortAsc)
                    sorted = sorted.OrderBy(d => d.Speciality).ToList();
                else
                    sorted = sorted.OrderByDescending(d => d.Speciality).ToList();
            }
            else if (_doctorsArchiveSortField == "archivedate")
            {
                sorted = sorted.OrderBy(d =>
                {
                    DateTime date;
                    if (TryParseDate(d.ArchiveDate, out date)) return date;
                    return DateTime.MaxValue;
                }).ToList();
                if (!_doctorsArchiveSortAsc) sorted.Reverse();
            }

            DoctorsArchive.Clear();
            foreach (Doctor d in sorted)
            {
                DoctorsArchive.Add(d);
            }
        }

        private View CreateDoctorArchiveItemTemplate()
        {
            Frame frame = new Frame();
            frame.Padding = 10;
            frame.Margin = new Thickness(0, 2);
            frame.BackgroundColor = Color.FromArgb("#FAFAFA");
            frame.CornerRadius = 8;

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            Label fioLabel = new Label();
            fioLabel.FontAttributes = FontAttributes.Bold;

            Label infoLabel = new Label();
            infoLabel.FontSize = 12;
            infoLabel.TextColor = Colors.Gray;

            Label archiveDateLabel = new Label();
            archiveDateLabel.FontSize = 12;
            archiveDateLabel.TextColor = Colors.Orange;

            HorizontalStackLayout buttonsStack = new HorizontalStackLayout();
            buttonsStack.Spacing = 5;

            Button restoreBtn = new Button();
            restoreBtn.Text = "Восст.";
            restoreBtn.BackgroundColor = Color.FromArgb("#66BB6A");
            restoreBtn.TextColor = Colors.White;
            restoreBtn.WidthRequest = 70;
            restoreBtn.HeightRequest = 35;
            restoreBtn.Padding = 0;
            restoreBtn.FontSize = 12;

            Button deleteBtn = new Button();
            deleteBtn.Text = "Удал.";
            deleteBtn.BackgroundColor = Color.FromArgb("#EF5350");
            deleteBtn.TextColor = Colors.White;
            deleteBtn.WidthRequest = 60;
            deleteBtn.HeightRequest = 35;
            deleteBtn.Padding = 0;
            deleteBtn.FontSize = 12;

            buttonsStack.Children.Add(restoreBtn);
            buttonsStack.Children.Add(deleteBtn);

            VerticalStackLayout infoStack = new VerticalStackLayout();
            infoStack.Children.Add(fioLabel);
            infoStack.Children.Add(infoLabel);
            infoStack.Children.Add(archiveDateLabel);

            grid.Add(infoStack, 0, 0);
            grid.Add(buttonsStack, 1, 0);

            frame.Content = grid;

            frame.BindingContextChanged += (s, e) =>
            {
                Doctor d = frame.BindingContext as Doctor;
                if (d != null)
                {
                    fioLabel.Text = d.Fio;
                    infoLabel.Text = "Тел: " + d.Telefon + " | Специальность: " + d.Speciality;
                    archiveDateLabel.Text = "Архивирован: " + d.ArchiveDate;

                    restoreBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Восстановить врача " + d.Fio + "?", "Да", "Нет");
                        if (confirm) RestoreDoctorFromArchive(d);
                    });

                    deleteBtn.Command = new Command(async () =>
                    {
                        bool confirm = await DisplayAlert("Подтверждение", "Удалить врача " + d.Fio + " навсегда?", "Да", "Нет");
                        if (confirm) DeleteDoctorFromArchive(d);
                    });
                }
            };

            return frame;
        }

        private void FilterDoctorsArchive(string query)
        {
            DoctorsArchive.Clear();
            List<Doctor> filtered;

            if (string.IsNullOrWhiteSpace(query))
            {
                filtered = _allDoctorsArchive;
            }
            else
            {
                filtered = new List<Doctor>();
                foreach (Doctor d in _allDoctorsArchive)
                {
                    bool match = d.Fio.ToLower().Contains(query.ToLower()) ||
                                 d.Telefon.ToLower().Contains(query.ToLower()) ||
                                 d.Speciality.ToLower().Contains(query.ToLower());
                    if (match) filtered.Add(d);
                }
            }

            foreach (Doctor d in filtered)
            {
                DoctorsArchive.Add(d);
            }
        }

        private void RestoreDoctorFromArchive(Doctor doctor)
        {
            DoctorsArchive.Remove(doctor);
            _allDoctorsArchive.Remove(doctor);
            doctor.ArchiveDate = "";
            Doctors.Add(doctor);
            _allDoctors.Add(doctor);
            UpdateStatistics();
            SwitchTab("doctors_archive");
        }

        private void DeleteDoctorFromArchive(Doctor doctor)
        {
            DoctorsArchive.Remove(doctor);
            _allDoctorsArchive.Remove(doctor);
            SwitchTab("doctors_archive");
        }

        #endregion

        #region Models

        public class Patient
        {
            public int Id { get; set; }
            public string Fio { get; set; }
            public string Birthday { get; set; }
            public string Telefon { get; set; }
            public string Address { get; set; }
            public string ArchiveDate { get; set; }

            public Patient()
            {
                Id = 0;
                Fio = "";
                Birthday = "";
                Telefon = "";
                Address = "";
                ArchiveDate = "";
            }
        }

        public class Doctor
        {
            public int Id { get; set; }
            public string Fio { get; set; }
            public string Telefon { get; set; }
            public string Speciality { get; set; }
            public string ArchiveDate { get; set; }

            public Doctor()
            {
                Id = 0;
                Fio = "";
                Telefon = "";
                Speciality = "";
                ArchiveDate = "";
            }
        }

        public class Appointment
        {
            public int Id { get; set; }
            public string Date { get; set; }
            public string Time { get; set; }
            public int DoctorId { get; set; }
            public int PatientId { get; set; }

            public Appointment()
            {
                Id = 0;
                Date = "";
                Time = "";
                DoctorId = 0;
                PatientId = 0;
            }
        }

        public class HistoryRecord
        {
            public int Id { get; set; }
            public string Diagnosis { get; set; }
            public string Symptoms { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public int PatientId { get; set; }

            public HistoryRecord()
            {
                Id = 0;
                Diagnosis = "";
                Symptoms = "";
                StartDate = "";
                EndDate = "";
                PatientId = 0;
            }
        }

        #endregion
    }
}