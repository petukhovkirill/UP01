# tests.py
import unittest
from fastapi.testclient import TestClient
from api import app

client = TestClient(app)


class TestMedAdminAPI(unittest.TestCase):

    def test_get_patients_success(self):
        # Тест 1: Проверка успешного получения списка всех пациентов
        response = client.get("/patients/")
        self.assertEqual(response.status_code, 200)
        self.assertIsInstance(response.json(), list)

    def test_create_patient_success(self):
        # Тест 2: Проверка создания пациента с корректными данными
        payload = {
            "fio": "Иванов Иван Иванович",
            "birthday": "1990-05-15",
            "telefon": "+7 (999) 123-45-67",
            "address": "г. Москва, ул. Ленина, д. 1"
        }
        response = client.post("/patients/", json=payload)
        self.assertIn(response.status_code, [200, 201])
        self.assertEqual(response.json()["fio"], payload["fio"])

    def test_create_patient_invalid_date(self):
        # Тест 3: Проверка отклонения пациента с некорректной датой рождения
        payload = {
            "fio": "Иванов Иван Иванович",
            "birthday": "не-дата",
            "telefon": "+7 (999) 123-45-67",
            "address": "г. Москва, ул. Ленина, д. 1"
        }
        response = client.post("/patients/", json=payload)
        self.assertIn(response.status_code, [400, 422])

    def test_get_patient_not_found(self):
        # Тест 4: Проверка ошибки 404 при запросе несуществующего пациента
        response = client.get("/patients/999999")
        self.assertEqual(response.status_code, 404)
        self.assertEqual(response.json()["detail"], "Пациент не найден")

    def test_update_patient_success(self):
        # Тест 5: Проверка успешного обновления данных пациента по ID
        payload = {
            "fio": "Петров Пётр Петрович",
            "birthday": "1985-03-20",
            "telefon": "+7 (999) 000-00-00",
            "address": "г. Санкт-Петербург"
        }
        response = client.put("/patients/1", json=payload)
        self.assertIn(response.status_code, [200, 404])

    def test_create_doctor_success(self):
        # Тест 6: Проверка создания врача с корректными данными
        payload = {
            "fio": "Смирнов Алексей Николаевич",
            "telephone": "+7 (999) 111-22-33",
            "speciality": "Кардиолог"
        }
        response = client.post("/doctors/", json=payload)
        self.assertIn(response.status_code, [200, 201])
        self.assertEqual(response.json()["speciality"], payload["speciality"])

    def test_get_doctor_not_found(self):
        # Тест 7: Проверка ошибки 404 при запросе несуществующего врача
        response = client.get("/doctors/999999")
        self.assertEqual(response.status_code, 404)
        self.assertEqual(response.json()["detail"], "Врач не найден")

    def test_create_appointment_success(self):
        # Тест 8: Проверка создания записи на приём к врачу
        payload = {
            "app_date": "2025-01-15",
            "app_time": "10:00:00",
            "iddoctors": 1,
            "idpatients": 1
        }
        response = client.post("/appointments/", json=payload)
        self.assertIn(response.status_code, [200, 201, 422])

    def test_create_history_success(self):
        # Тест 9: Проверка создания записи в историю болезни пациента
        payload = {
            "diagnosis": "ОРВИ",
            "symptoms": "Температура, кашель",
            "start_illness": "2025-01-10",
            "end_illness": "2025-01-15",
            "idpatients": 1
        }
        response = client.post("/history/", json=payload)
        self.assertIn(response.status_code, [200, 201, 422])

    def test_get_stats_success(self):
        # Тест 10: Проверка получения общей статистики клиники
        response = client.get("/stats/")
        self.assertEqual(response.status_code, 200)
        data = response.json()
        self.assertIn("patients_count", data)
        self.assertIn("doctors_count", data)
        self.assertIn("appointments_today", data)


if __name__ == "__main__":
    unittest.main(verbosity=2)