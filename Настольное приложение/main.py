# main.py
import sys
from PySide6.QtWidgets import QApplication
from clinic_ui import ClinicAppUi


def main():
    """Точка входа в приложение."""
    app = QApplication(sys.argv)
    app.setStyle("Fusion")
    window = ClinicAppUi()
    window.show()
    sys.exit(app.exec())


if __name__ == "__main__":
    main()