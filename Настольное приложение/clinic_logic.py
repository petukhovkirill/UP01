# clinic_logic.py
import os
import requests
from datetime import datetime, timedelta
from collections import Counter
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import tempfile
from PySide6.QtWidgets import QMessageBox
from docxtpl import DocxTemplate, InlineImage
from docx.shared import Inches
from openpyxl import Workbook
from openpyxl.styles import Font, Alignment, PatternFill, Border, Side
from reportlab.lib.pagesizes import A4
from reportlab.platypus import Paragraph, Spacer, Image as ReportLabImage
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import inch
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import BaseDocTemplate, PageTemplate, Frame
from PIL import Image as PILImage


class ClinicAppLogic:

    def __init__(self, api_base_url="http://localhost:8000"):
        self.api_base_url = api_base_url

    # --- API методы ---

    def api_get(self, endpoint):
        try:
            response = requests.get(f"{self.api_base_url}{endpoint}")
            response.raise_for_status()
            return response.json()
        except requests.exceptions.RequestException as e:
            QMessageBox.critical(None, "Ошибка API", f"Ошибка при запросе к API: {e}")
            return None

    def api_post(self, endpoint, data):
        try:
            response = requests.post(f"{self.api_base_url}{endpoint}", json=data)
            response.raise_for_status()
            return response.json()
        except requests.exceptions.RequestException as e:
            QMessageBox.critical(None, "Ошибка API", f"Ошибка при запросе к API: {e}")
            return None

    def api_put(self, endpoint, data):
        try:
            response = requests.put(f"{self.api_base_url}{endpoint}", json=data)
            response.raise_for_status()
            return response.json()
        except requests.exceptions.RequestException as e:
            QMessageBox.critical(None, "Ошибка API", f"Ошибка при запросе к API: {e}")
            return None

    def api_delete(self, endpoint):
        try:
            response = requests.delete(f"{self.api_base_url}{endpoint}")
            response.raise_for_status()
            return response.json()
        except requests.exceptions.RequestException as e:
            QMessageBox.critical(None, "Ошибка API", f"Ошибка при запросе к API: {e}")
            return None

    # --- Статистика ---

    def load_stats_strings(self):
        """Возвращает две строки статистики для отображения в UI."""
        stats = self.api_get("/stats/")
        all_appts = self.api_get("/appointments/") or []
        all_history = self.api_get("/history/") or []
        current_date = datetime.now().date()
        month_start = current_date.replace(day=1)

        appts_today  = sum(1 for a in all_appts  if datetime.strptime(a['app_date'],      "%Y-%m-%d").date() == current_date)
        appts_month  = sum(1 for a in all_appts  if datetime.strptime(a['app_date'],      "%Y-%m-%d").date() >= month_start)
        history_today = sum(1 for h in all_history if datetime.strptime(h['start_illness'], "%Y-%m-%d").date() == current_date)
        history_month = sum(1 for h in all_history if datetime.strptime(h['start_illness'], "%Y-%m-%d").date() >= month_start)

        if not stats:
            return "Не удалось загрузить статистику.", ""

        line1 = (f"Всего пациентов: {stats['patients_count']}  •  "
                 f"Всего врачей: {stats['doctors_count']}  •  "
                 f"Всего записей: {len(all_appts)}  •  "
                 f"Всего историй: {len(all_history)}")
        line2 = (f"Записей сегодня: {appts_today}  •  "
                 f"Записей за месяц: {appts_month}  •  "
                 f"Историй сегодня: {history_today}  •  "
                 f"Историй за месяц: {history_month}")
        return line1, line2

    # --- Excel: общие вспомогательные методы ---

    @staticmethod
    def _make_workbook_with_headers(sheet_title, headers):
        """Создаёт Workbook с листом и стилизованной строкой заголовков."""
        wb = Workbook()
        ws = wb.active
        ws.title = sheet_title
        ws.append(headers)
        fill   = PatternFill(start_color="42A5F5", end_color="42A5F5", fill_type="solid")
        font   = Font(bold=True, color="FFFFFF")
        border = Border(
            left=Side(style='thin'), right=Side(style='thin'),
            top=Side(style='thin'),  bottom=Side(style='thin')
        )
        for col_num in range(1, len(headers) + 1):
            cell = ws.cell(row=1, column=col_num)
            cell.fill = fill
            cell.font = font
            cell.alignment = Alignment(horizontal="center")
            cell.border = border
        return wb, ws

    @staticmethod
    def _apply_data_style_and_autowidth(ws, num_rows, num_cols):
        """Применяет границы к строкам данных и автоширину к колонкам."""
        border = Border(
            left=Side(style='thin'), right=Side(style='thin'),
            top=Side(style='thin'),  bottom=Side(style='thin')
        )
        for row in ws.iter_rows(min_row=2, max_row=num_rows + 1, min_col=1, max_col=num_cols):
            for cell in row:
                cell.border = border
                cell.alignment = Alignment(horizontal="left")
        for column in ws.columns:
            max_len = max((len(str(c.value)) for c in column if c.value), default=0)
            ws.column_dimensions[column[0].column_letter].width = min(max_len + 2, 50)

    @staticmethod
    def _save_workbook(wb, prefix):
        filename = f"{prefix}_{datetime.now().strftime('%Y%m%d_%H%M')}.xlsx"
        wb.save(filename)
        QMessageBox.information(None, "Экспорт завершён", f"Файл сохранён:"
        f"{os.path.abspath(filename)}")

    # --- Экспорт ---

    def export_patients_to_excel(self):
        patients = self.api_get("/patients/")
        if not patients:
            QMessageBox.warning(None, "Экспорт", "Нет данных о пациентах для экспорта.")
            return
        headers = ["ФИО", "Дата рождения", "Телефон", "Адрес"]
        wb, ws = self._make_workbook_with_headers("Пациенты", headers)
        for p in patients:
            ws.append([p['fio'], p['birthday'], p['telefon'], p['address']])
        self._apply_data_style_and_autowidth(ws, len(patients), len(headers))
        self._save_workbook(wb, "Пациенты")

    def export_doctors_to_excel(self):
        doctors = self.api_get("/doctors/")
        if not doctors:
            QMessageBox.warning(None, "Экспорт", "Нет данных о врачах для экспорта.")
            return
        headers = ["ФИО", "Телефон", "Специальность"]
        wb, ws = self._make_workbook_with_headers("Врачи", headers)
        for d in doctors:
            ws.append([d['fio'], d['telephone'], d['speciality']])
        self._apply_data_style_and_autowidth(ws, len(doctors), len(headers))
        self._save_workbook(wb, "Врачи")

    def export_appointments_to_excel(self):
        appointments = self.api_get("/appointments/")
        if not appointments:
            QMessageBox.warning(None, "Экспорт", "Нет данных о записях для экспорта.")
            return
        patient_dict = {p['idpatients']: p['fio'] for p in (self.api_get("/patients/") or [])}
        doctor_dict  = {d['iddoctors']:  d['fio'] for d in (self.api_get("/doctors/")  or [])}
        headers = ["Дата", "Время", "Врач", "Пациент"]
        wb, ws = self._make_workbook_with_headers("Записи", headers)
        for a in appointments:
            ws.append([
                a['app_date'], a['app_time'],
                doctor_dict.get(a['iddoctors'],  f"ID {a['iddoctors']}"),
                patient_dict.get(a['idpatients'], f"ID {a['idpatients']}")
            ])
        self._apply_data_style_and_autowidth(ws, len(appointments), len(headers))
        self._save_workbook(wb, "Записи")

    def export_history_to_excel(self):
        history = self.api_get("/history/")
        if not history:
            QMessageBox.warning(None, "Экспорт", "Нет данных об истории болезней для экспорта.")
            return
        patient_dict = {p['idpatients']: p['fio'] for p in (self.api_get("/patients/") or [])}
        headers = ["Диагноз", "Симптомы", "Начало", "Окончание", "Пациент"]
        wb, ws = self._make_workbook_with_headers("История", headers)
        for h in history:
            ws.append([
                h['diagnosis'], h['symptoms'], h['start_illness'],
                h['end_illness'] or "Не указано",
                patient_dict.get(h['idpatients'], f"ID {h['idpatients']}")
            ])
        self._apply_data_style_and_autowidth(ws, len(history), len(headers))
        self._save_workbook(wb, "История")

    # --- Отчёты ---

    def generate_activity_report(self):
        stats        = self.api_get("/stats/")
        patients     = self.api_get("/patients/")
        doctors      = self.api_get("/doctors/")
        appointments = self.api_get("/appointments/")
        history      = self.api_get("/history/")
        if not all([stats, patients, doctors, appointments, history]):
            QMessageBox.critical(None, "Ошибка", "Не удалось загрузить данные для отчёта из API.")
            return

        today       = datetime.now().date()
        month_start = today.replace(day=1)

        appts_today_count  = sum(1 for a in appointments if datetime.strptime(a['app_date'],      "%Y-%m-%d").date() == today)
        appts_month_count  = sum(1 for a in appointments if datetime.strptime(a['app_date'],      "%Y-%m-%d").date() >= month_start)
        history_today_count = sum(1 for h in history     if datetime.strptime(h['start_illness'], "%Y-%m-%d").date() == today)
        history_month_count = sum(1 for h in history     if datetime.strptime(h['start_illness'], "%Y-%m-%d").date() >= month_start)

        doctor_names    = {d['iddoctors']: d['fio'] for d in doctors}
        top_doctors     = [(doctor_names.get(did, f"ID{did}"), cnt)
                           for did, cnt in Counter(a['iddoctors'] for a in appointments).most_common(5)]
        top_diagnoses   = Counter(h['diagnosis'] for h in history).most_common(5)

        temp_files = []

        fig1, ax1 = plt.subplots(figsize=(6, 4))
        if top_doctors:
            names, counts = zip(*top_doctors)
            ax1.barh(names, counts, color='#2196F3')
            ax1.set_xlabel('Количество записей')
            ax1.set_title('Топ-5 самых загруженных врачей')
            ax1.invert_yaxis()
        else:
            ax1.text(0.5, 0.5, 'Нет данных', ha='center', va='center', transform=ax1.transAxes)
            ax1.axis('off')
        chart1_path = os.path.join(tempfile.gettempdir(), "chart1_activity_report.png")
        plt.tight_layout()
        fig1.savefig(chart1_path, dpi=150)
        plt.close(fig1)
        temp_files.append(chart1_path)

        fig2, ax2 = plt.subplots(figsize=(4, 4))
        if top_diagnoses:
            labels, sizes = zip(*top_diagnoses)
            short_labels = [l[:15] + '...' if len(l) > 15 else l for l in labels]
            ax2.pie(sizes, labels=short_labels, autopct='%1.1f%%', startangle=90)
            ax2.set_title('Топ-5 самых популярных болезней')
        else:
            ax2.text(0.5, 0.5, 'Нет данных', ha='center', va='center', transform=ax2.transAxes)
            ax2.axis('off')
        chart2_path = os.path.join(tempfile.gettempdir(), "chart2_activity_report.png")
        plt.tight_layout()
        fig2.savefig(chart2_path, dpi=150)
        plt.close(fig2)
        temp_files.append(chart2_path)

        template_path = "activity_report_template.docx"
        if not os.path.exists(template_path):
            QMessageBox.critical(None, "Ошибка", f"Шаблон Word не найден:\n{os.path.abspath(template_path)}")
            for f in temp_files:
                if os.path.exists(f): os.remove(f)
            return

        try:
            doc = DocxTemplate(template_path)
            context = {
                "report_date":             today.strftime("%d.%m.%Y"),
                "total_patients":          stats['patients_count'],
                "total_doctors":           stats['doctors_count'],
                "appointments_today":      appts_today_count,
                "appointments_this_month": appts_month_count,
                "new_patients_this_month": len(patients),
                "history_today":           history_today_count,
                "history_this_month":      history_month_count,
                "total_appointments":      len(appointments),
                "total_history":           len(history),
                "top_doctors":             top_doctors,
                "top_diagnoses":           top_diagnoses,
                "chart1": InlineImage(doc, os.path.abspath(chart1_path), width=Inches(5)),
                "chart2": InlineImage(doc, os.path.abspath(chart2_path), width=Inches(3)),
            }
            doc.render(context)
            output_path = "Аналитический_отчёт_о_деятельности.docx"
            doc.save(output_path)
            QMessageBox.information(None, "Успех", f"Отчёт Word создан:\n{os.path.abspath(output_path)}")
        except Exception as e:
            QMessageBox.critical(None, "Ошибка", f"Ошибка генерации отчёта Word:\n{str(e)}")
        finally:
            for f in temp_files:
                if os.path.exists(f): os.remove(f)

    def generate_medical_certificate_pdf(self, patient_id):
        font_path = "DejaVuSans.ttf"
        if os.path.exists(font_path):
            pdfmetrics.registerFont(TTFont('DejaVu', font_path))
        else:
            try:
                pdfmetrics.registerFont(TTFont('DejaVu', 'DejaVuSans'))
            except Exception:
                QMessageBox.critical(None, "Ошибка", "Не удалось загрузить шрифт для кириллицы.")
                return

        if patient_id is None:
            QMessageBox.warning(None, "Ошибка", "Нет ID пациента!")
            return

        patient = self.api_get(f"/patients/{patient_id}")
        history = self.api_get("/history/")
        if not patient or history is None:
            QMessageBox.critical(None, "Ошибка", "Не удалось загрузить данные.")
            return

        patient_history = sorted(
            [h for h in history if h['idpatients'] == patient_id],
            key=lambda x: x['start_illness']
        )
        if not patient_history:
            QMessageBox.warning(None, "Ошибка", "У пациента нет записей в истории болезни.")
            return

        filename = f"Справка_{patient['fio'].replace(' ', '_')}_{datetime.now().strftime('%Y%m%d_%H%M')}.pdf"

        def add_stamp_and_signature(canvas, doc):
            stamp_path = "stamp.png"
            if not os.path.exists(stamp_path):
                return
            try:
                sig_x, sig_y = doc.pagesize[0] - 3 * inch, 2.5 * inch
                canvas.setFont('DejaVu', 10)
                canvas.drawString(sig_x, sig_y,      "_______________________")
                canvas.drawString(sig_x, sig_y - 12, "Подпись врача")
                pil_img = PILImage.open(stamp_path)
                aspect = pil_img.size[1] / float(pil_img.size[0])
                w = 1.2 * inch
                stamp_img = ReportLabImage(stamp_path, width=w, height=w * aspect)
                stamp_img.drawOn(canvas, sig_x + 0.5 * inch, sig_y - 0.5 * inch)
            except Exception as e:
                print(f"Ошибка при добавлении печати: {e}")

        normal_style = ParagraphStyle('Custom',      fontName='DejaVu', fontSize=12, leading=16)
        title_style  = ParagraphStyle('CustomTitle', parent=normal_style, fontSize=16, alignment=1, spaceAfter=24)

        doc = BaseDocTemplate(filename)
        doc.addPageTemplates([PageTemplate(
            id='main',
            frames=[Frame(0, 0, A4[0], A4[1])],
            onPage=add_stamp_and_signature,
            pagesize=A4
        )])

        elements = [Paragraph("СПРАВКА", title_style)]
        elements.append(Paragraph(
            f"Настоящая справка выдана {patient['fio']}, дата рождения: {patient['birthday']}, "
            f"телефон: {patient['telefon']}, адрес: {patient['address']}, "
            f"и действительна для предъявления по месту требования.",
            normal_style
        ))
        elements.append(Spacer(1, 12))
        elements.append(Paragraph(
            "На основании медицинской документации установлено, что пациент страдает следующими заболеваниями:",
            normal_style
        ))
        elements.append(Spacer(1, 6))
        for record in patient_history:
            end = record['end_illness'] or "настоящее время"
            elements.append(Paragraph(
                f"• С {record['start_illness']} по {end}: {record['diagnosis']}. Симптомы: {record['symptoms']}.",
                normal_style
            ))
        elements.append(Spacer(1, 1.5 * inch))
        doc.build(elements)
        QMessageBox.information(None, "Успех", f"Справка сохранена:\n{os.path.abspath(filename)}")

    # --- CRUD: Пациенты ---

    def save_patient(self, patient_data):
        if not patient_data.get("fio") or not patient_data.get("birthday"):
            QMessageBox.warning(None, "Ошибка", "ФИО и дата рождения обязательны.")
            return False
        if self.api_post("/patients/", patient_data):
            QMessageBox.information(None, "Успех", "Пациент успешно добавлен!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось добавить пациента.")
        return False

    def edit_patient(self, patient_id, patient_data):
        if not patient_data.get("fio") or not patient_data.get("birthday"):
            QMessageBox.warning(None, "Ошибка", "ФИО и дата рождения обязательны.")
            return False
        if self.api_put(f"/patients/{patient_id}", patient_data):
            QMessageBox.information(None, "Успех", "Пациент успешно изменён!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось изменить пациента.")
        return False

    def delete_patient(self, patient_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить пациента и переместить его в архив?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/patients/{patient_id}"):
                QMessageBox.information(None, "Успех", "Пациент удален и перемещен в архив!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить пациента.")
        return False

    def delete_patient_from_archive(self, patient_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить пациента из архива навсегда?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/patients_archive/{patient_id}"):
                QMessageBox.information(None, "Успех", "Пациент удалён из архива!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить пациента из архива.")
        return False

    # --- CRUD: Врачи ---

    def save_doctor(self, doctor_data):
        if not doctor_data.get("fio") or not doctor_data.get("speciality"):
            QMessageBox.warning(None, "Ошибка", "ФИО и специальность обязательны.")
            return False
        if self.api_post("/doctors/", doctor_data):
            QMessageBox.information(None, "Успех", "Врач успешно добавлен!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось добавить врача.")
        return False

    def edit_doctor(self, doctor_id, doctor_data):
        if not doctor_data.get("fio") or not doctor_data.get("speciality"):
            QMessageBox.warning(None, "Ошибка", "ФИО и специальность обязательны.")
            return False
        if self.api_put(f"/doctors/{doctor_id}", doctor_data):
            QMessageBox.information(None, "Успех", "Врач успешно изменён!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось изменить врача.")
        return False

    def delete_doctor(self, doctor_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить врача и переместить его в архив?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/doctors/{doctor_id}"):
                QMessageBox.information(None, "Успех", "Врач удален и перемещен в архив!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить врача.")
        return False

    def delete_doctor_from_archive(self, doctor_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить врача из архива навсегда?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/doctors_archive/{doctor_id}"):
                QMessageBox.information(None, "Успех", "Врач удалён из архива!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить врача из архива.")
        return False

    # --- CRUD: Записи на приём ---

    def book_appointment(self, appointment_data):
        if appointment_data["idpatients"] is None or appointment_data["iddoctors"] is None:
            QMessageBox.warning(None, "Ошибка", "Пациент и врач обязательны.")
            return False
        if self.api_post("/appointments/", appointment_data):
            QMessageBox.information(None, "Успех", "Запись на приём выполнена!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось создать запись на приём.")
        return False

    def edit_appointment(self, appointment_id, appointment_data):
        if appointment_data["idpatients"] is None or appointment_data["iddoctors"] is None:
            QMessageBox.warning(None, "Ошибка", "Пациент и врач обязательны.")
            return False
        if self.api_put(f"/appointments/{appointment_id}", appointment_data):
            QMessageBox.information(None, "Успех", "Запись успешно изменена!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось изменить запись.")
        return False

    def delete_appointment(self, appointment_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить запись?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/appointments/{appointment_id}"):
                QMessageBox.information(None, "Успех", "Запись успешно удалена!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить запись.")
        return False

    def delete_old_appointments(self):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить записи, старше одного месяца?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply != QMessageBox.StandardButton.Yes:
            return
        cutoff = datetime.now().date() - timedelta(days=30)
        old = [a for a in (self.api_get("/appointments/") or [])
               if datetime.strptime(a['app_date'], "%Y-%m-%d").date() < cutoff]
        for a in old:
            self.api_delete(f"/appointments/{a['idappointments']}")
        msg = f"Удалено {len(old)} записей старше одного месяца." if old else "Нет записей старше одного месяца."
        QMessageBox.information(None, "Удаление старых записей", msg)

    # --- CRUD: История болезни ---

    def _validate_history_dates(self, history_data):
        start = datetime.strptime(history_data["start_illness"], "%Y-%m-%d").date()
        end_str = history_data.get("end_illness")
        if end_str:
            if datetime.strptime(end_str, "%Y-%m-%d").date() < start:
                QMessageBox.warning(None, "Ошибка", "Дата окончания не может быть раньше даты начала болезни.")
                return False
        return True

    def add_history(self, history_data):
        if not history_data.get("diagnosis") or not history_data.get("symptoms"):
            QMessageBox.warning(None, "Ошибка", "Диагноз и симптомы обязательны.")
            return False
        if not self._validate_history_dates(history_data):
            return False
        if self.api_post("/history/", history_data):
            QMessageBox.information(None, "Успех", "Запись в историю добавлена!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось добавить запись в историю.")
        return False

    def edit_history(self, history_id, history_data):
        if not history_data.get("diagnosis") or not history_data.get("symptoms"):
            QMessageBox.warning(None, "Ошибка", "Диагноз и симптомы обязательны.")
            return False
        if not self._validate_history_dates(history_data):
            return False
        if self.api_put(f"/history/{history_id}", history_data):
            QMessageBox.information(None, "Успех", "Запись в истории успешно изменена!")
            return True
        QMessageBox.warning(None, "Ошибка", "Не удалось изменить запись в истории.")
        return False

    def delete_history(self, history_id):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить запись из истории?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply == QMessageBox.StandardButton.Yes:
            if self.api_delete(f"/history/{history_id}"):
                QMessageBox.information(None, "Успех", "Запись из истории успешно удалена!")
                return True
            QMessageBox.warning(None, "Ошибка", "Не удалось удалить запись из истории.")
        return False

    def delete_old_history(self):
        reply = QMessageBox.question(None, "Подтверждение",
            "Вы действительно хотите удалить истории, старше одного года?",
            QMessageBox.StandardButton.Yes | QMessageBox.StandardButton.No)
        if reply != QMessageBox.StandardButton.Yes:
            return
        cutoff = datetime.now().date() - timedelta(days=365)
        old = [h for h in (self.api_get("/history/") or [])
               if datetime.strptime(h['start_illness'], "%Y-%m-%d").date() < cutoff]
        for h in old:
            self.api_delete(f"/history/{h['idhistory']}")
        msg = f"Удалено {len(old)} историй старше одного года." if old else "Нет историй старше одного года."
        QMessageBox.information(None, "Удаление старых историй", msg)