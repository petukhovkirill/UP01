# api.py
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from typing import List, Optional
import psycopg2
from psycopg2.extras import RealDictCursor
from datetime import date, time, datetime

app = FastAPI(
    title="Медклиника API",
    description="REST API для системы учёта медицинской клиники",
    version="1.0.0"
)


# --- Pydantic модели ---

class PatientBase(BaseModel):
    fio: str
    birthday: date
    telefon: str
    address: str

class PatientCreate(PatientBase):
    pass

class Patient(PatientBase):
    idpatients: int
    class Config:
        from_attributes = True

class PatientArchiveBase(BaseModel):
    fio: str
    birthday: date
    telefon: str
    address: str
    archive_date: date

class PatientArchiveCreate(PatientArchiveBase):
    pass

class PatientArchive(PatientArchiveBase):
    idpatients_archive: int
    class Config:
        from_attributes = True

class DoctorBase(BaseModel):
    fio: str
    telephone: str
    speciality: str

class DoctorCreate(DoctorBase):
    pass

class Doctor(DoctorBase):
    iddoctors: int
    class Config:
        from_attributes = True

class DoctorArchiveBase(BaseModel):
    fio: str
    telephone: str
    speciality: str
    archive_date: date

class DoctorArchiveCreate(DoctorArchiveBase):
    pass

class DoctorArchive(DoctorArchiveBase):
    iddoctors_archive: int
    class Config:
        from_attributes = True

class AppointmentBase(BaseModel):
    app_date: date
    app_time: time
    iddoctors: int
    idpatients: int

class AppointmentCreate(AppointmentBase):
    pass

class Appointment(AppointmentBase):
    idappointments: int
    class Config:
        from_attributes = True

class HistoryBase(BaseModel):
    diagnosis: str
    symptoms: str
    start_illness: date
    end_illness: Optional[date] = None
    idpatients: int

class HistoryCreate(HistoryBase):
    pass

class History(HistoryBase):
    idhistory: int
    class Config:
        from_attributes = True


# --- Подключение к БД ---

def get_db_connection():
    return psycopg2.connect(
        host="localhost",
        database="MedAdmin",
        user="postgres",
        password="2002",
        port="5432",
        cursor_factory=RealDictCursor
    )


# --- Вспомогательные функции ---

def fetch_all(query, params=None):
    """Выполняет SELECT и возвращает все строки."""
    conn = get_db_connection()
    cursor = conn.cursor()
    cursor.execute(query, params or ())
    result = cursor.fetchall()
    cursor.close()
    conn.close()
    return result

def fetch_one(query, params=None):
    """Выполняет SELECT и возвращает одну строку."""
    conn = get_db_connection()
    cursor = conn.cursor()
    cursor.execute(query, params or ())
    result = cursor.fetchone()
    cursor.close()
    conn.close()
    return result

def execute_query(query, params=None, returning=False):
    """Выполняет INSERT/UPDATE/DELETE. Если returning=True — возвращает строку."""
    conn = get_db_connection()
    cursor = conn.cursor()
    cursor.execute(query, params or ())
    result = cursor.fetchone() if returning else None
    conn.commit()
    cursor.close()
    conn.close()
    return result


# --- Пациенты ---

@app.get("/patients/", response_model=List[Patient])
def get_patients():
    return fetch_all('SELECT * FROM public."Patients" ORDER BY idpatients')

@app.get("/patients/{patient_id}", response_model=Patient)
def get_patient(patient_id: int):
    patient = fetch_one('SELECT * FROM public."Patients" WHERE idpatients = %s', (patient_id,))
    if not patient:
        raise HTTPException(status_code=404, detail="Пациент не найден")
    return patient

@app.post("/patients/", response_model=Patient)
def create_patient(patient: PatientCreate):
    return execute_query(
        'INSERT INTO public."Patients" (fio, birthday, telefon, address) VALUES (%s, %s, %s, %s) RETURNING *',
        (patient.fio, patient.birthday, patient.telefon, patient.address),
        returning=True
    )

@app.put("/patients/{patient_id}", response_model=Patient)
def update_patient(patient_id: int, patient: PatientCreate):
    result = execute_query(
        'UPDATE public."Patients" SET fio=%s, birthday=%s, telefon=%s, address=%s WHERE idpatients=%s RETURNING *',
        (patient.fio, patient.birthday, patient.telefon, patient.address, patient_id),
        returning=True
    )
    if not result:
        raise HTTPException(status_code=404, detail="Пациент не найден")
    return result

@app.delete("/patients/{patient_id}")
def delete_patient(patient_id: int):
    patient = fetch_one('SELECT * FROM public."Patients" WHERE idpatients = %s', (patient_id,))
    if not patient:
        raise HTTPException(status_code=404, detail="Пациент не найден")
    execute_query(
        'INSERT INTO public."Patients_Archive" (fio, birthday, telefon, address, archive_date) VALUES (%s, %s, %s, %s, %s)',
        (patient['fio'], patient['birthday'], patient['telefon'], patient['address'], datetime.now().date())
    )
    execute_query('DELETE FROM public."Patients" WHERE idpatients = %s', (patient_id,))
    return {"message": "Пациент удален и перемещен в архив"}


# --- Архив пациентов ---

@app.get("/patients_archive/", response_model=List[PatientArchive])
def get_patients_archive():
    return fetch_all('SELECT * FROM public."Patients_Archive" ORDER BY idpatients_archive')

@app.post("/patients_archive/", response_model=PatientArchive)
def create_patient_archive(patient: PatientArchiveCreate):
    return execute_query(
        'INSERT INTO public."Patients_Archive" (fio, birthday, telefon, address, archive_date) VALUES (%s, %s, %s, %s, %s) RETURNING *',
        (patient.fio, patient.birthday, patient.telefon, patient.address, patient.archive_date),
        returning=True
    )

@app.delete("/patients_archive/{archive_patient_id}")
def delete_patient_archive(archive_patient_id: int):
    execute_query('DELETE FROM public."Patients_Archive" WHERE idpatients_archive = %s', (archive_patient_id,))
    return {"message": "Запись пациента из архива удалена"}

@app.delete("/patients_archive/clear")
def clear_patients_archive():
    execute_query('DELETE FROM public."Patients_Archive"')
    return {"message": "Архив пациентов очищен"}


# --- Врачи ---

@app.get("/doctors/", response_model=List[Doctor])
def get_doctors():
    return fetch_all('SELECT * FROM public."Doctors" ORDER BY iddoctors')

@app.get("/doctors/{doctor_id}", response_model=Doctor)
def get_doctor(doctor_id: int):
    doctor = fetch_one('SELECT * FROM public."Doctors" WHERE iddoctors = %s', (doctor_id,))
    if not doctor:
        raise HTTPException(status_code=404, detail="Врач не найден")
    return doctor

@app.post("/doctors/", response_model=Doctor)
def create_doctor(doctor: DoctorCreate):
    return execute_query(
        'INSERT INTO public."Doctors" (fio, telephone, speciality) VALUES (%s, %s, %s) RETURNING *',
        (doctor.fio, doctor.telephone, doctor.speciality),
        returning=True
    )

@app.put("/doctors/{doctor_id}", response_model=Doctor)
def update_doctor(doctor_id: int, doctor: DoctorCreate):
    result = execute_query(
        'UPDATE public."Doctors" SET fio=%s, telephone=%s, speciality=%s WHERE iddoctors=%s RETURNING *',
        (doctor.fio, doctor.telephone, doctor.speciality, doctor_id),
        returning=True
    )
    if not result:
        raise HTTPException(status_code=404, detail="Врач не найден")
    return result

@app.delete("/doctors/{doctor_id}")
def delete_doctor(doctor_id: int):
    doctor = fetch_one('SELECT * FROM public."Doctors" WHERE iddoctors = %s', (doctor_id,))
    if not doctor:
        raise HTTPException(status_code=404, detail="Врач не найден")
    execute_query(
        'INSERT INTO public."Doctors_Archive" (fio, telephone, speciality, archive_date) VALUES (%s, %s, %s, %s)',
        (doctor['fio'], doctor['telephone'], doctor['speciality'], datetime.now().date())
    )
    execute_query('DELETE FROM public."Doctors" WHERE iddoctors = %s', (doctor_id,))
    return {"message": "Врач удален и перемещен в архив"}


# --- Архив врачей ---

@app.get("/doctors_archive/", response_model=List[DoctorArchive])
def get_doctors_archive():
    return fetch_all('SELECT * FROM public."Doctors_Archive" ORDER BY iddoctors_archive')

@app.post("/doctors_archive/", response_model=DoctorArchive)
def create_doctor_archive(doctor: DoctorArchiveCreate):
    return execute_query(
        'INSERT INTO public."Doctors_Archive" (fio, telephone, speciality, archive_date) VALUES (%s, %s, %s, %s) RETURNING *',
        (doctor.fio, doctor.telephone, doctor.speciality, doctor.archive_date),
        returning=True
    )

@app.delete("/doctors_archive/{archive_doctor_id}")
def delete_doctor_archive(archive_doctor_id: int):
    execute_query('DELETE FROM public."Doctors_Archive" WHERE iddoctors_archive = %s', (archive_doctor_id,))
    return {"message": "Запись врача из архива удалена"}

@app.delete("/doctors_archive/clear")
def clear_doctors_archive():
    execute_query('DELETE FROM public."Doctors_Archive"')
    return {"message": "Архив врачей очищен"}


# --- Записи на приём ---

@app.get("/appointments/", response_model=List[Appointment])
def get_appointments():
    return fetch_all('SELECT * FROM public."Appointments" ORDER BY app_date, app_time')

@app.get("/appointments/{appointment_id}", response_model=Appointment)
def get_appointment(appointment_id: int):
    appt = fetch_one('SELECT * FROM public."Appointments" WHERE idappointments = %s', (appointment_id,))
    if not appt:
        raise HTTPException(status_code=404, detail="Запись не найдена")
    return appt

@app.post("/appointments/", response_model=Appointment)
def create_appointment(appointment: AppointmentCreate):
    return execute_query(
        'INSERT INTO public."Appointments" (app_date, app_time, iddoctors, idpatients) VALUES (%s, %s, %s, %s) RETURNING *',
        (appointment.app_date, appointment.app_time, appointment.iddoctors, appointment.idpatients),
        returning=True
    )

@app.put("/appointments/{appointment_id}", response_model=Appointment)
def update_appointment(appointment_id: int, appointment: AppointmentCreate):
    result = execute_query(
        'UPDATE public."Appointments" SET app_date=%s, app_time=%s, iddoctors=%s, idpatients=%s WHERE idappointments=%s RETURNING *',
        (appointment.app_date, appointment.app_time, appointment.iddoctors, appointment.idpatients, appointment_id),
        returning=True
    )
    if not result:
        raise HTTPException(status_code=404, detail="Запись не найдена")
    return result

@app.delete("/appointments/{appointment_id}")
def delete_appointment(appointment_id: int):
    execute_query('DELETE FROM public."Appointments" WHERE idappointments = %s', (appointment_id,))
    return {"message": "Запись удалена"}


# --- История болезни ---

@app.get("/history/", response_model=List[History])
def get_history():
    return fetch_all('SELECT * FROM public."History" ORDER BY start_illness DESC')

@app.get("/history/{history_id}", response_model=History)
def get_history_record(history_id: int):
    record = fetch_one('SELECT * FROM public."History" WHERE idhistory = %s', (history_id,))
    if not record:
        raise HTTPException(status_code=404, detail="Запись в истории не найдена")
    return record

@app.post("/history/", response_model=History)
def create_history(history: HistoryCreate):
    return execute_query(
        'INSERT INTO public."History" (diagnosis, symptoms, start_illness, end_illness, idpatients) VALUES (%s, %s, %s, %s, %s) RETURNING *',
        (history.diagnosis, history.symptoms, history.start_illness, history.end_illness, history.idpatients),
        returning=True
    )

@app.put("/history/{history_id}", response_model=History)
def update_history(history_id: int, history: HistoryCreate):
    result = execute_query(
        'UPDATE public."History" SET diagnosis=%s, symptoms=%s, start_illness=%s, end_illness=%s, idpatients=%s WHERE idhistory=%s RETURNING *',
        (history.diagnosis, history.symptoms, history.start_illness, history.end_illness, history.idpatients, history_id),
        returning=True
    )
    if not result:
        raise HTTPException(status_code=404, detail="Запись в истории не найдена")
    return result

@app.delete("/history/{history_id}")
def delete_history(history_id: int):
    execute_query('DELETE FROM public."History" WHERE idhistory = %s', (history_id,))
    return {"message": "Запись в истории удалена"}


# --- Статистика ---

@app.get("/stats/")
def get_stats():
    patients_count = fetch_one('SELECT COUNT(*) FROM public."Patients"')['count']
    doctors_count  = fetch_one('SELECT COUNT(*) FROM public."Doctors"')['count']
    appointments_today = fetch_one(
        'SELECT COUNT(*) FROM public."Appointments" WHERE app_date = CURRENT_DATE'
    )['count']
    return {
        "patients_count": patients_count,
        "doctors_count": doctors_count,
        "appointments_today": appointments_today
    }


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)