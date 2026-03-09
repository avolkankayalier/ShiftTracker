# ⛽ ShiftTracker

ShiftTracker is a native Android application developed using C# and .NET MAUI. It is specifically designed to help gas station attendants quickly, accurately, and securely manage end-of-shift financial reconciliations—including cash counting, POS (credit card) operations, credit sales (tabs), and daily shift expenses—in a fast-paced work environment.

## 🚀 Key Features

* **Fully Offline (Local Storage):** The application requires zero internet connectivity. All financial data and records are securely stored locally on the device using an SQLite database.
* **Smart Cash Entry System:** Features an intelligent input mechanism where typing `+750` dynamically adds the amount to the current cash pool, while typing `750` directly sets the exact cash amount in the drawer. Includes quick-add buttons for standard currency notes.
* **Dynamic Customer Credit Ledger:** Stores frequently used credit accounts in the local database for quick selection via a dropdown list. New accounts can be created and saved on the fly.
* **Real-time Shift Reconciliation:** A sticky footer dynamically calculates the cash difference (shortage/overage) down to the decimal by automatically computing: *Actual Cash + Total POS + Total Credit + Expenses vs. System Sales*.
* **Biometric Security:** Enforces fingerprint authentication or device PIN upon startup to protect sensitive financial data and prevent unauthorized access.
* **Adaptive System Theme:** Fully integrates with the device's native system theme settings, providing seamless transitions between Light and Dark modes for optimal visibility during day and night shifts.

## 🛠️ Technology Stack

* **Language:** C#
* **Framework:** .NET MAUI (Multi-platform App UI)
* **Database:** SQLite (Local)