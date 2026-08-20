# clinic_ui.py
import sys
import os
from datetime import datetime
from PySide6.QtWidgets import (
    QApplication, QMainWindow, QWidget, QVBoxLayout,
    QHBoxLayout, QTabWidget, QPushButton, QLabel,
    QLineEdit, QDateEdit, QTimeEdit, QComboBox,
    QTableWidget, QTableWidgetItem, QFrame,
    QMessageBox, QFormLayout, QGroupBox, QDialog, QHeaderView
)
from PySide6.QtCore import QDate, QTime, Qt
from PySide6.QtGui import QPixmap
from clinic_logic import ClinicAppLogic


# --- Константы стилей ---

_BTN_STYLE_BLUE = """
    QPushButton { background-color: #29B6F6; color: white; border: none;
                  padding: 8px 15px; border-radius: 5px; font-weight: bold; }
    QPushButton:hover { background-color: #0288D1; }
"""
_BTN_STYLE_GREEN = """
    QPushButton { background-color: #66BB6A; color: white; border: none;
                  padding: 8px 15px; border-radius: 5px; font-weight: bold; }
    QPushButton:hover { background-color: #388E3C; }
"""
_BTN_STYLE_RED_DARK = """
    QPushButton { background-color: #FF5722; color: white; border: none;
                  padding: 8px 15px; border-radius: 5px; font-weight: bold; }
    QPushButton:hover { background-color: #E64A19; }
"""
_BTN_STYLE_EDIT = """
    QPushButton { background-color: #FFD54F; color: black; border: none;
                  padding: 5px 10px; border-radius: 3px; }
    QPushButton:hover { background-color: #FFC107; }
"""
_BTN_STYLE_DELETE = """
    QPushButton { background-color: #EF5350; color: white; border: none;
                  padding: 5px 10px; border-radius: 3px; }
    QPushButton:hover { background-color: #F44336; }
"""
_BTN_STYLE_PURPLE = """
    QPushButton { background-color: #9C27B0; color: white; border: none;
                  padding: 5px 10px; border-radius: 3px; }
    QPushButton:hover { background-color: #7B1FA2; }
"""
_GROUPBOX_STYLE = """
    QGroupBox { font-weight: bold; border: 2px solid #42A5F5;
                border-radius: 5px; margin-top: 10px; padding-top: 10px; }
"""


def _make_btn(label, style):
    btn = QPushButton(label)
    btn.setStyleSheet(style)
    return btn

def _make_actions_widget(*buttons):
    """Создаёт QWidget с горизонтальным layout из переданных кнопок."""
    widget = QWidget()
    layout = QHBoxLayout(widget)
    layout.setContentsMargins(5, 2, 5, 2)
    layout.setSpacing(5)
    for btn in buttons:
        layout.addWidget(btn)
    layout.addStretch()
    return widget


class ClinicAppUi(QMainWindow):

    def __init__(self):
        super().__init__()
        self.setWindowTitle("MedAdmin")
        self.setGeometry(100, 100, 1200, 800)
        self.setMinimumSize(1000, 600)
        self.logic = ClinicAppLogic(api_base_url="http://localhost:8000")
        # Единственное хранилище данных — только здесь
        self.all_patients          = []
        self.all_doctors           = []
        self.all_appointments      = []
        self.all_history           = []
        self.all_patients_archive  = []
        self.all_doctors_archive   = []
        self.setup_ui()
        self.load_initial_data()

    # --- Построение UI ---

    def setup_ui(self):
        central_widget = QWidget()
        self.setCentralWidget(central_widget)
        main_layout = QVBoxLayout(central_widget)
        main_layout.setContentsMargins(10, 10, 10, 10)

        # Шапка
        header_layout = QHBoxLayout()
        logo_frame = QFrame()
        logo_frame.setFrameStyle(QFrame.Shape.NoFrame)
        logo_layout = QHBoxLayout(logo_frame)
        logo_layout.setAlignment(Qt.AlignmentFlag.AlignLeft)
        logo_label = QLabel()
        if os.path.exists("logo.png"):
            pixmap = QPixmap("logo.png")
            logo_label.setPixmap(pixmap.scaled(400, 125,
                Qt.AspectRatioMode.KeepAspectRatio,
                Qt.TransformationMode.SmoothTransformation))
        else:
            logo_label.setText("ЛОГОТИП")
            logo_label.setStyleSheet("font-size: 24px; color: #0D47A1; font-weight: bold;")
        logo_layout.addWidget(logo_label)
        header_layout.addWidget(logo_frame)

        stats_layout = QVBoxLayout()
        stats_layout.setAlignment(Qt.AlignmentFlag.AlignRight)
        stat_label_style = "font-size: 14px; font-weight: bold; color: #0D47A1;"
        self.stats_label_line1 = QLabel("Загрузка статистики...")
        self.stats_label_line1.setStyleSheet(stat_label_style)
        self.stats_label_line2 = QLabel("Загрузка статистики...")
        self.stats_label_line2.setStyleSheet(stat_label_style)
        stats_layout.addWidget(self.stats_label_line1, alignment=Qt.AlignmentFlag.AlignRight)
        stats_layout.addWidget(self.stats_label_line2, alignment=Qt.AlignmentFlag.AlignRight)

        report_btn = _make_btn("Отчёт о деятельности в Word", """
            QPushButton { background-color: #2196F3; color: white; border: none;
                          padding: 4px 8px; border-radius: 4px; font-weight: bold; font-size: 12px; }
            QPushButton:hover { background-color: #1976D2; }
        """)
        report_btn.setFixedWidth(220)
        report_btn.clicked.connect(self.logic.generate_activity_report)
        stats_layout.addWidget(report_btn, alignment=Qt.AlignmentFlag.AlignRight)
        header_layout.addLayout(stats_layout)
        main_layout.addLayout(header_layout)

        # Вкладки
        self.tabs = QTabWidget()
        self.tabs.setStyleSheet("""
            QTabWidget::pane { border: 1px solid #BDBDBD; top: 1px; padding-top: 15px; }
            QTabBar::tab { background: #E0E0E0; border: 1px solid #BDBDBD;
                           padding: 8px 16px; margin-right: 10px; border-radius: 8px; min-width: 100px; }
            QTabBar::tab:hover { background: #BDBFBF; }
            QTabBar::tab:selected { background: #F5F5F5; border-bottom-color: #F5F5F5; }
        """)
        self.patients_widget          = QWidget()
        self.doctors_widget           = QWidget()
        self.appointments_widget      = QWidget()
        self.history_widget           = QWidget()
        self.patients_archive_widget  = QWidget()
        self.doctors_archive_widget   = QWidget()

        self.tabs.addTab(self.patients_widget,         "Пациенты")
        self.tabs.addTab(self.doctors_widget,          "Врачи")
        self.tabs.addTab(self.appointments_widget,     "Записи")
        self.tabs.addTab(self.history_widget,          "История")
        self.tabs.addTab(self.patients_archive_widget, "Архив пациентов")
        self.tabs.addTab(self.doctors_archive_widget,  "Архив врачей")
        main_layout.addWidget(self.tabs)

        self.init_patients_tab()
        self.init_doctors_tab()
        self.init_appointments_tab()
        self.init_history_tab()
        self.init_patients_archive_tab()
        self.init_doctors_archive_tab()

    # --- Вспомогательные методы UI ---

    def _make_table(self, columns):
        """Создаёт настроенный QTableWidget по списку (заголовок, режим ресайза)."""
        table = QTableWidget()
        table.setColumnCount(len(columns))
        table.setHorizontalHeaderLabels([c[0] for c in columns])
        table.setEditTriggers(QTableWidget.EditTrigger.NoEditTriggers)
        table.setSortingEnabled(True)
        header = table.horizontalHeader()
        for i, (_, mode) in enumerate(columns):
            header.setSectionResizeMode(i, mode)
        return table

    def _make_search_frame(self, placeholder, slot, extra_buttons=None):
        """Создаёт панель поиска с опциональными кнопками."""
        frame = QFrame()
        frame.setFrameStyle(QFrame.Shape.StyledPanel)
        frame.setStyleSheet("QFrame { border-radius: 5px; }")
        layout = QHBoxLayout(frame)
        layout.setContentsMargins(10, 10, 10, 10)
        search = QLineEdit()
        search.setPlaceholderText(placeholder)
        search.textChanged.connect(slot)
        layout.addWidget(QLabel("Поиск:"))
        layout.addWidget(search)
        if extra_buttons:
            for btn in extra_buttons:
                layout.addWidget(btn)
        layout.addStretch()
        return frame, search

    def _make_groupbox(self, title):
        gb = QGroupBox(title)
        gb.setStyleSheet(_GROUPBOX_STYLE)
        return gb

    def _refresh_stats(self):
        line1, line2 = self.logic.load_stats_strings()
        self.stats_label_line1.setText(line1)
        self.stats_label_line2.setText(line2)

    # --- Загрузка начальных данных ---

    def load_initial_data(self):
        self._refresh_stats()

    # --- Инициализация вкладок ---

    def init_patients_tab(self):
        layout = QVBoxLayout(self.patients_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("Управление пациентами",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))

        gb = self._make_groupbox("Новый пациент")
        form = QFormLayout(gb)
        self.patient_fio_edit      = QLineEdit()
        self.patient_birthday_edit = QDateEdit(QDate(2000, 1, 1))
        self.patient_birthday_edit.setCalendarPopup(True)
        self.patient_telefon_edit  = QLineEdit("+7 () - -")
        self.patient_address_edit  = QLineEdit()
        form.addRow("ФИО:",            self.patient_fio_edit)
        form.addRow("Дата рождения:",  self.patient_birthday_edit)
        form.addRow("Телефон:",        self.patient_telefon_edit)
        form.addRow("Адрес:",          self.patient_address_edit)
        save_btn = _make_btn("Добавить пациента", _BTN_STYLE_BLUE)
        save_btn.clicked.connect(self.save_patient)
        form.addRow(save_btn)
        layout.addWidget(gb)

        export_btn = _make_btn("Экспорт в Excel", _BTN_STYLE_GREEN)
        export_btn.clicked.connect(self.logic.export_patients_to_excel)
        frame, self.search_patient = self._make_search_frame(
            "Поиск пациентов...", self.search_patients, [export_btn])
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.patients_table = self._make_table([
            ("ФИО",           R.Stretch),
            ("Дата рождения", R.ResizeToContents),
            ("Телефон",       R.ResizeToContents),
            ("Адрес",         R.Stretch),
            ("Действия",      R.ResizeToContents),
        ])
        layout.addWidget(self.patients_table)
        self.load_patients_table()

    def init_doctors_tab(self):
        layout = QVBoxLayout(self.doctors_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("Управление врачами",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))

        gb = self._make_groupbox("Новый врач")
        form = QFormLayout(gb)
        self.doctor_fio_edit       = QLineEdit()
        self.doctor_telephone_edit = QLineEdit("+7 () - -")
        self.doctor_speciality_edit = QLineEdit()
        form.addRow("ФИО:",           self.doctor_fio_edit)
        form.addRow("Телефон:",       self.doctor_telephone_edit)
        form.addRow("Специальность:", self.doctor_speciality_edit)
        save_btn = _make_btn("Добавить врача", _BTN_STYLE_BLUE)
        save_btn.clicked.connect(self.save_doctor)
        form.addRow(save_btn)
        layout.addWidget(gb)

        export_btn = _make_btn("Экспорт в Excel", _BTN_STYLE_GREEN)
        export_btn.clicked.connect(self.logic.export_doctors_to_excel)
        frame, self.search_doctor = self._make_search_frame(
            "Поиск врачей...", self.search_doctors, [export_btn])
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.doctors_table = self._make_table([
            ("ФИО",           R.Stretch),
            ("Телефон",       R.ResizeToContents),
            ("Специальность", R.Stretch),
            ("Действия",      R.ResizeToContents),
        ])
        layout.addWidget(self.doctors_table)
        self.load_doctors_table()

    def init_appointments_tab(self):
        layout = QVBoxLayout(self.appointments_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("Записи на приём",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))

        gb = self._make_groupbox("Новая запись на приём")
        form = QFormLayout(gb)
        self.patient_combo = QComboBox()
        self.doctor_combo  = QComboBox()
        self.app_date      = QDateEdit(QDate.currentDate())
        self.app_time      = QTimeEdit(QTime(9, 0))
        form.addRow("Пациент:", self.patient_combo)
        form.addRow("Врач:",    self.doctor_combo)
        form.addRow("Дата:",    self.app_date)
        form.addRow("Время:",   self.app_time)
        book_btn = _make_btn("Записать на приём", _BTN_STYLE_BLUE)
        book_btn.clicked.connect(self.book_appointment)
        form.addRow(book_btn)
        layout.addWidget(gb)

        del_old_btn = _make_btn("Удалить старые записи", _BTN_STYLE_RED_DARK)
        del_old_btn.clicked.connect(self._delete_old_appointments)
        export_btn = _make_btn("Экспорт в Excel", _BTN_STYLE_GREEN)
        export_btn.clicked.connect(self.logic.export_appointments_to_excel)
        frame, self.search_appointment = self._make_search_frame(
            "Поиск записей...", self.search_appointments, [del_old_btn, export_btn])
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.appointments_table = self._make_table([
            ("Дата",     R.ResizeToContents),
            ("Время",    R.ResizeToContents),
            ("Врач",     R.Stretch),
            ("Пациент",  R.Stretch),
            ("Действия", R.ResizeToContents),
        ])
        layout.addWidget(self.appointments_table)
        self.load_appointments_table()
        self.load_combobox_data()

    def init_history_tab(self):
        layout = QVBoxLayout(self.history_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("История болезней",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))

        gb = self._make_groupbox("Новая запись в историю болезней")
        form = QFormLayout(gb)
        self.history_patient_combo = QComboBox()
        self.diagnosis_edit        = QLineEdit()
        self.symptoms_edit         = QLineEdit()
        self.start_illness_edit    = QDateEdit(QDate.currentDate())
        self.end_illness_edit      = QDateEdit(QDate.currentDate())
        form.addRow("Пациент:",           self.history_patient_combo)
        form.addRow("Диагноз:",           self.diagnosis_edit)
        form.addRow("Симптомы:",          self.symptoms_edit)
        form.addRow("Начало болезни:",    self.start_illness_edit)
        form.addRow("Окончание болезни:", self.end_illness_edit)
        add_btn = _make_btn("Добавить в историю", _BTN_STYLE_BLUE)
        add_btn.clicked.connect(self.add_history)
        form.addRow(add_btn)
        layout.addWidget(gb)

        del_old_btn = _make_btn("Удалить старые истории", _BTN_STYLE_RED_DARK)
        del_old_btn.clicked.connect(self._delete_old_history)
        export_btn = _make_btn("Экспорт в Excel", _BTN_STYLE_GREEN)
        export_btn.clicked.connect(self.logic.export_history_to_excel)
        frame, self.search_history = self._make_search_frame(
            "Поиск в истории...", self.search_history_records, [del_old_btn, export_btn])
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.history_table = self._make_table([
            ("Диагноз",  R.ResizeToContents),
            ("Симптомы", R.Stretch),
            ("Начало",   R.ResizeToContents),
            ("Окончание",R.ResizeToContents),
            ("Пациент",  R.ResizeToContents),
            ("Действия", R.ResizeToContents),
        ])
        layout.addWidget(self.history_table)
        self.load_history_table()
        self.load_history_combobox_data()

    def init_patients_archive_tab(self):
        layout = QVBoxLayout(self.patients_archive_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("Архив пациентов",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))
        frame, self.search_patient_archive = self._make_search_frame(
            "Поиск в архиве пациентов...", self.search_patients_archive)
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.patients_archive_table = self._make_table([
            ("ФИО",            R.Stretch),
            ("Дата рождения",  R.ResizeToContents),
            ("Телефон",        R.ResizeToContents),
            ("Адрес",          R.Stretch),
            ("Дата архивации", R.ResizeToContents),
            ("Действия",       R.ResizeToContents),
        ])
        layout.addWidget(self.patients_archive_table)
        self.load_patients_archive_table()

    def init_doctors_archive_tab(self):
        layout = QVBoxLayout(self.doctors_archive_widget)
        layout.setContentsMargins(10, 10, 10, 10)
        layout.addWidget(QLabel("Архив врачей",
            styleSheet="font-size: 18px; font-weight: bold; margin-bottom: 10px;"))
        frame, self.search_doctor_archive = self._make_search_frame(
            "Поиск в архиве врачей...", self.search_doctors_archive)
        layout.addWidget(frame)

        R = QHeaderView.ResizeMode
        self.doctors_archive_table = self._make_table([
            ("ФИО",            R.Stretch),
            ("Телефон",        R.ResizeToContents),
            ("Специальность",  R.Stretch),
            ("Дата архивации", R.ResizeToContents),
            ("Действия",       R.ResizeToContents),
        ])
        layout.addWidget(self.doctors_archive_table)
        self.load_doctors_archive_table()

    # --- Загрузка данных в таблицы ---

    def load_patients_table(self):
        self.all_patients = self.logic.api_get("/patients/") or []
        self.display_patients(self.all_patients)
        self._refresh_stats()

    def load_doctors_table(self):
        self.all_doctors = self.logic.api_get("/doctors/") or []
        self.display_doctors(self.all_doctors)
        self._refresh_stats()

    def load_appointments_table(self):
        self.all_appointments = self.logic.api_get("/appointments/") or []
        self.display_appointments(self.all_appointments)
        self._refresh_stats()

    def load_history_table(self):
        self.all_history = self.logic.api_get("/history/") or []
        self.display_history(self.all_history)
        self._refresh_stats()

    def load_patients_archive_table(self):
        self.all_patients_archive = self.logic.api_get("/patients_archive/") or []
        self.display_patients_archive(self.all_patients_archive)

    def load_doctors_archive_table(self):
        self.all_doctors_archive = self.logic.api_get("/doctors_archive/") or []
        self.display_doctors_archive(self.all_doctors_archive)

    def load_combobox_data(self):
        self.patient_combo.clear()
        self.doctor_combo.clear()
        self.all_patients = self.logic.api_get("/patients/") or []
        self.all_doctors  = self.logic.api_get("/doctors/")  or []
        for p in self.all_patients:
            self.patient_combo.addItem(p['fio'], p['idpatients'])
        for d in self.all_doctors:
            self.doctor_combo.addItem(d['fio'], d['iddoctors'])

    def load_history_combobox_data(self):
        self.history_patient_combo.clear()
        self.all_patients = self.logic.api_get("/patients/") or []
        for p in self.all_patients:
            self.history_patient_combo.addItem(p['fio'], p['idpatients'])

    # --- Отображение в таблицах ---

    def display_patients(self, patients):
        table = self.patients_table
        table.setSortingEnabled(False)
        table.setRowCount(len(patients))
        for row, p in enumerate(patients):
            table.setItem(row, 0, QTableWidgetItem(p['fio']))
            table.setItem(row, 1, QTableWidgetItem(str(p['birthday'])))
            table.setItem(row, 2, QTableWidgetItem(p['telefon']))
            table.setItem(row, 3, QTableWidgetItem(p['address']))
            edit_btn   = _make_btn("Изменить", _BTN_STYLE_EDIT)
            delete_btn = _make_btn("Удалить",  _BTN_STYLE_DELETE)
            edit_btn.clicked.connect(lambda _, x=p: self.edit_patient_dialog(x))
            delete_btn.clicked.connect(lambda _, pid=p['idpatients']: self.delete_patient(pid))
            table.setCellWidget(row, 4, _make_actions_widget(edit_btn, delete_btn))
        table.setSortingEnabled(True)

    def display_doctors(self, doctors):
        table = self.doctors_table
        table.setSortingEnabled(False)
        table.setRowCount(len(doctors))
        for row, d in enumerate(doctors):
            table.setItem(row, 0, QTableWidgetItem(d['fio']))
            table.setItem(row, 1, QTableWidgetItem(d['telephone']))
            table.setItem(row, 2, QTableWidgetItem(d['speciality']))
            edit_btn   = _make_btn("Изменить", _BTN_STYLE_EDIT)
            delete_btn = _make_btn("Удалить",  _BTN_STYLE_DELETE)
            edit_btn.clicked.connect(lambda _, x=d: self.edit_doctor_dialog(x))
            delete_btn.clicked.connect(lambda _, did=d['iddoctors']: self.delete_doctor(did))
            table.setCellWidget(row, 3, _make_actions_widget(edit_btn, delete_btn))
        table.setSortingEnabled(True)

    def display_appointments(self, appointments):
        table = self.appointments_table
        table.setSortingEnabled(False)
        table.setRowCount(len(appointments))
        patient_dict = {p['idpatients']: p['fio'] for p in self.all_patients}
        doctor_dict  = {d['iddoctors']:  d['fio'] for d in self.all_doctors}
        for row, a in enumerate(appointments):
            table.setItem(row, 0, QTableWidgetItem(str(a['app_date'])))
            table.setItem(row, 1, QTableWidgetItem(str(a['app_time'])))
            table.setItem(row, 2, QTableWidgetItem(doctor_dict.get(a['iddoctors'],  str(a['iddoctors']))))
            table.setItem(row, 3, QTableWidgetItem(patient_dict.get(a['idpatients'], str(a['idpatients']))))
            edit_btn   = _make_btn("Изменить", _BTN_STYLE_EDIT)
            delete_btn = _make_btn("Удалить",  _BTN_STYLE_DELETE)
            edit_btn.clicked.connect(lambda _, x=a: self.edit_appointment_dialog(x))
            delete_btn.clicked.connect(lambda _, aid=a['idappointments']: self.delete_appointment(aid))
            table.setCellWidget(row, 4, _make_actions_widget(edit_btn, delete_btn))
        table.setSortingEnabled(True)

    def display_history(self, history):
        table = self.history_table
        table.setSortingEnabled(False)
        table.setRowCount(len(history))
        patient_dict = {p['idpatients']: p['fio'] for p in self.all_patients}
        for row, h in enumerate(history):
            table.setItem(row, 0, QTableWidgetItem(h['diagnosis']))
            table.setItem(row, 1, QTableWidgetItem(h['symptoms']))
            table.setItem(row, 2, QTableWidgetItem(str(h['start_illness'])))
            table.setItem(row, 3, QTableWidgetItem(str(h['end_illness']) if h['end_illness'] else "Не указано"))
            table.setItem(row, 4, QTableWidgetItem(patient_dict.get(h['idpatients'], str(h['idpatients']))))
            edit_btn   = _make_btn("Изменить",   _BTN_STYLE_EDIT)
            delete_btn = _make_btn("Удалить",    _BTN_STYLE_DELETE)
            cert_btn   = _make_btn("Справка PDF", _BTN_STYLE_PURPLE)
            edit_btn.clicked.connect(lambda _, x=h: self.edit_history_dialog(x))
            delete_btn.clicked.connect(lambda _, hid=h['idhistory']: self.delete_history(hid))
            cert_btn.clicked.connect(lambda _, pid=h['idpatients']: self.logic.generate_medical_certificate_pdf(pid))
            table.setCellWidget(row, 5, _make_actions_widget(edit_btn, delete_btn, cert_btn))
        table.setSortingEnabled(True)

    def display_patients_archive(self, patients_archive):
        table = self.patients_archive_table
        table.setSortingEnabled(False)
        table.setRowCount(len(patients_archive))
        for row, p in enumerate(patients_archive):
            table.setItem(row, 0, QTableWidgetItem(p['fio']))
            table.setItem(row, 1, QTableWidgetItem(str(p['birthday'])))
            table.setItem(row, 2, QTableWidgetItem(p['telefon']))
            table.setItem(row, 3, QTableWidgetItem(p['address']))
            table.setItem(row, 4, QTableWidgetItem(str(p['archive_date'])))
            delete_btn = _make_btn("Удалить", _BTN_STYLE_DELETE)
            delete_btn.clicked.connect(lambda _, pid=p.get('idpatients_archive'): self.delete_patient_from_archive(pid))
            table.setCellWidget(row, 5, _make_actions_widget(delete_btn))
        table.setSortingEnabled(True)

    def display_doctors_archive(self, doctors_archive):
        table = self.doctors_archive_table
        table.setSortingEnabled(False)
        table.setRowCount(len(doctors_archive))
        for row, d in enumerate(doctors_archive):
            table.setItem(row, 0, QTableWidgetItem(d['fio']))
            table.setItem(row, 1, QTableWidgetItem(d['telephone']))
            table.setItem(row, 2, QTableWidgetItem(d['speciality']))
            table.setItem(row, 3, QTableWidgetItem(str(d['archive_date'])))
            delete_btn = _make_btn("Удалить", _BTN_STYLE_DELETE)
            delete_btn.clicked.connect(lambda _, did=d.get('iddoctors_archive'): self.delete_doctor_from_archive(did))
            table.setCellWidget(row, 4, _make_actions_widget(delete_btn))
        table.setSortingEnabled(True)

    # --- Поиск ---

    def search_patients(self):
        text = self.search_patient.text().lower()
        filtered = [p for p in self.all_patients
                    if text in p['fio'].lower() or text in p['telefon'].lower() or text in p['address'].lower()]
        self.display_patients(filtered if text else self.all_patients)

    def search_doctors(self):
        text = self.search_doctor.text().lower()
        filtered = [d for d in self.all_doctors
                    if text in d['fio'].lower() or text in d['telephone'].lower() or text in d['speciality'].lower()]
        self.display_doctors(filtered if text else self.all_doctors)

    def search_appointments(self):
        text = self.search_appointment.text().lower()
        if not text:
            self.display_appointments(self.all_appointments)
            return
        p_dict = {p['idpatients']: p['fio'] for p in self.all_patients}
        d_dict = {d['iddoctors']:  d['fio'] for d in self.all_doctors}
        filtered = [a for a in self.all_appointments
                    if text in a['app_date'].lower() or text in a['app_time'].lower()
                    or text in d_dict.get(a['iddoctors'], '').lower()
                    or text in p_dict.get(a['idpatients'], '').lower()]
        self.display_appointments(filtered)

    def search_history_records(self):
        text = self.search_history.text().lower()
        if not text:
            self.display_history(self.all_history)
            return
        p_dict = {p['idpatients']: p['fio'] for p in self.all_patients}
        filtered = [h for h in self.all_history
                    if text in h['diagnosis'].lower() or text in h['symptoms'].lower()
                    or text in h['start_illness'].lower()
                    or text in p_dict.get(h['idpatients'], '').lower()]
        self.display_history(filtered)

    def search_patients_archive(self):
        text = self.search_patient_archive.text().lower()
        filtered = [p for p in self.all_patients_archive
                    if text in p['fio'].lower() or text in p['telefon'].lower() or text in p['address'].lower()]
        self.display_patients_archive(filtered if text else self.all_patients_archive)

    def search_doctors_archive(self):
        text = self.search_doctor_archive.text().lower()
        filtered = [d for d in self.all_doctors_archive
                    if text in d['fio'].lower() or text in d['telephone'].lower() or text in d['speciality'].lower()]
        self.display_doctors_archive(filtered if text else self.all_doctors_archive)

    # --- Действия: пациенты ---

    def save_patient(self):
        data = {
            "fio":      self.patient_fio_edit.text(),
            "birthday": self.patient_birthday_edit.date().toString("yyyy-MM-dd"),
            "telefon":  self.patient_telefon_edit.text(),
            "address":  self.patient_address_edit.text()
        }
        if self.logic.save_patient(data):
            self.load_patients_table()
            self.load_combobox_data()
            self.load_history_combobox_data()
            self.patient_fio_edit.clear()
            self.patient_birthday_edit.setDate(QDate(2000, 1, 1))
            self.patient_telefon_edit.setText("+7 () - -")
            self.patient_address_edit.clear()

    def delete_patient(self, patient_id):
        if self.logic.delete_patient(patient_id):
            self.load_patients_table()
            self.load_combobox_data()
            self.load_history_combobox_data()
            self.load_patients_archive_table()

    def delete_patient_from_archive(self, patient_id):
        if self.logic.delete_patient_from_archive(patient_id):
            self.load_patients_archive_table()

    def edit_patient_dialog(self, patient):
        dialog, form = self._make_edit_dialog("Редактировать пациента", 400, 250)
        fio_edit      = QLineEdit(patient['fio'])
        birthday_edit = QDateEdit(QDate.fromString(patient['birthday'], "yyyy-MM-dd"))
        birthday_edit.setCalendarPopup(True)
        telefon_edit  = QLineEdit(patient['telefon'])
        address_edit  = QLineEdit(patient['address'])
        form.addRow("ФИО:",           fio_edit)
        form.addRow("Дата рождения:", birthday_edit)
        form.addRow("Телефон:",       telefon_edit)
        form.addRow("Адрес:",         address_edit)

        def accept():
            data = {"fio": fio_edit.text(), "birthday": birthday_edit.date().toString("yyyy-MM-dd"),
                    "telefon": telefon_edit.text(), "address": address_edit.text()}
            if self.logic.edit_patient(patient['idpatients'], data):
                self.load_patients_table()
                dialog.accept()

        self._finish_dialog(dialog, form, accept)

    # --- Действия: врачи ---

    def save_doctor(self):
        data = {
            "fio":       self.doctor_fio_edit.text(),
            "telephone": self.doctor_telephone_edit.text(),
            "speciality":self.doctor_speciality_edit.text()
        }
        if self.logic.save_doctor(data):
            self.load_doctors_table()
            self.load_combobox_data()
            self.doctor_fio_edit.clear()
            self.doctor_telephone_edit.setText("+7 () - -")
            self.doctor_speciality_edit.clear()

    def delete_doctor(self, doctor_id):
        if self.logic.delete_doctor(doctor_id):
            self.load_doctors_table()
            self.load_combobox_data()
            self.load_doctors_archive_table()

    def delete_doctor_from_archive(self, doctor_id):
        if self.logic.delete_doctor_from_archive(doctor_id):
            self.load_doctors_archive_table()

    def edit_doctor_dialog(self, doctor):
        dialog, form = self._make_edit_dialog("Редактировать врача", 400, 200)
        fio_edit       = QLineEdit(doctor['fio'])
        telefon_edit   = QLineEdit(doctor['telephone'])
        speciality_edit = QLineEdit(doctor['speciality'])
        form.addRow("ФИО:",           fio_edit)
        form.addRow("Телефон:",       telefon_edit)
        form.addRow("Специальность:", speciality_edit)

        def accept():
            data = {"fio": fio_edit.text(), "telephone": telefon_edit.text(), "speciality": speciality_edit.text()}
            if self.logic.edit_doctor(doctor['iddoctors'], data):
                self.load_doctors_table()
                dialog.accept()

        self._finish_dialog(dialog, form, accept)

    # --- Действия: записи ---

    def book_appointment(self):
        if self.patient_combo.currentData() is None or self.doctor_combo.currentData() is None:
            QMessageBox.warning(self, "Ошибка", "Выберите пациента и врача!")
            return
        data = {
            "app_date":   self.app_date.date().toString("yyyy-MM-dd"),
            "app_time":   self.app_time.time().toString("hh:mm:ss"),
            "iddoctors":  self.doctor_combo.currentData(),
            "idpatients": self.patient_combo.currentData()
        }
        if self.logic.book_appointment(data):
            self.load_appointments_table()

    def delete_appointment(self, appointment_id):
        if self.logic.delete_appointment(appointment_id):
            self.load_appointments_table()

    def _delete_old_appointments(self):
        self.logic.delete_old_appointments()
        self.load_appointments_table()

    def edit_appointment_dialog(self, appointment):
        dialog, form = self._make_edit_dialog("Редактировать запись", 400, 250)
        patients = self.logic.api_get("/patients/") or []
        doctors  = self.logic.api_get("/doctors/")  or []
        patient_combo = QComboBox()
        doctor_combo  = QComboBox()
        for p in patients:
            patient_combo.addItem(p['fio'], p['idpatients'])
            if p['idpatients'] == appointment['idpatients']:
                patient_combo.setCurrentIndex(patient_combo.count() - 1)
        for d in doctors:
            doctor_combo.addItem(d['fio'], d['iddoctors'])
            if d['iddoctors'] == appointment['iddoctors']:
                doctor_combo.setCurrentIndex(doctor_combo.count() - 1)
        app_date = QDateEdit(QDate.fromString(appointment['app_date'], "yyyy-MM-dd"))
        app_time = QTimeEdit(QTime.fromString(appointment['app_time'], "HH:mm:ss"))
        form.addRow("Пациент:", patient_combo)
        form.addRow("Врач:",    doctor_combo)
        form.addRow("Дата:",    app_date)
        form.addRow("Время:",   app_time)

        def accept():
            data = {"app_date": app_date.date().toString("yyyy-MM-dd"),
                    "app_time": app_time.time().toString("hh:mm:ss"),
                    "iddoctors": doctor_combo.currentData(),
                    "idpatients": patient_combo.currentData()}
            if self.logic.edit_appointment(appointment['idappointments'], data):
                self.load_appointments_table()
                dialog.accept()

        self._finish_dialog(dialog, form, accept)

    # --- Действия: история ---

    def add_history(self):
        if self.history_patient_combo.currentData() is None:
            QMessageBox.warning(self, "Ошибка", "Выберите пациента!")
            return
        data = {
            "diagnosis":    self.diagnosis_edit.text(),
            "symptoms":     self.symptoms_edit.text(),
            "start_illness":self.start_illness_edit.date().toString("yyyy-MM-dd"),
            "end_illness":  self.end_illness_edit.date().toString("yyyy-MM-dd"),
            "idpatients":   self.history_patient_combo.currentData()
        }
        if self.logic.add_history(data):
            self.load_history_table()
            self.diagnosis_edit.clear()
            self.symptoms_edit.clear()
            self.start_illness_edit.setDate(QDate.currentDate())
            self.end_illness_edit.setDate(QDate.currentDate())

    def delete_history(self, history_id):
        if self.logic.delete_history(history_id):
            self.load_history_table()

    def _delete_old_history(self):
        self.logic.delete_old_history()
        self.load_history_table()

    def edit_history_dialog(self, record):
        dialog, form = self._make_edit_dialog("Редактировать историю", 400, 300)
        patients = self.logic.api_get("/patients/") or []
        patient_combo = QComboBox()
        for p in patients:
            patient_combo.addItem(p['fio'], p['idpatients'])
            if p['idpatients'] == record['idpatients']:
                patient_combo.setCurrentIndex(patient_combo.count() - 1)
        diagnosis_edit     = QLineEdit(record['diagnosis'])
        symptoms_edit      = QLineEdit(record['symptoms'])
        start_illness_edit = QDateEdit(QDate.fromString(record['start_illness'], "yyyy-MM-dd"))
        end_illness_edit   = QDateEdit(
            QDate.fromString(record['end_illness'], "yyyy-MM-dd") if record['end_illness'] else QDate.currentDate()
        )
        form.addRow("Пациент:",           patient_combo)
        form.addRow("Диагноз:",           diagnosis_edit)
        form.addRow("Симптомы:",          symptoms_edit)
        form.addRow("Начало болезни:",    start_illness_edit)
        form.addRow("Окончание болезни:", end_illness_edit)

        def accept():
            data = {"diagnosis": diagnosis_edit.text(), "symptoms": symptoms_edit.text(),
                    "start_illness": start_illness_edit.date().toString("yyyy-MM-dd"),
                    "end_illness":   end_illness_edit.date().toString("yyyy-MM-dd"),
                    "idpatients":    patient_combo.currentData()}
            if self.logic.edit_history(record['idhistory'], data):
                self.load_history_table()
                dialog.accept()

        self._finish_dialog(dialog, form, accept)

    # --- Вспомогательные методы для диалогов ---

    def _make_edit_dialog(self, title, width, height):
        """Создаёт диалоговое окно и возвращает (dialog, form_layout)."""
        dialog = QDialog(self)
        dialog.setWindowTitle(title)
        dialog.setFixedSize(width, height)
        layout = QVBoxLayout(dialog)
        form   = QFormLayout()
        layout.addLayout(form)
        dialog._main_layout = layout  # сохраняем для _finish_dialog
        return dialog, form

    def _finish_dialog(self, dialog, form, accept_callback):
        """Добавляет кнопки OK/Отмена в диалог и подключает обработчики."""
        layout = dialog._main_layout
        btn_layout = QHBoxLayout()
        ok_btn     = QPushButton("OK")
        cancel_btn = QPushButton("Отмена")
        btn_layout.addWidget(ok_btn)
        btn_layout.addWidget(cancel_btn)
        layout.addLayout(btn_layout)
        ok_btn.clicked.connect(accept_callback)
        cancel_btn.clicked.connect(dialog.reject)
        dialog.exec()