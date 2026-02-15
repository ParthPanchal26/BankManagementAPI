# System design for BankManagementAPI

### BankAccount

#### Base class for both saving and current accounts

![alt text](image.png)

---

### ITransaction interface

#### Implemented by both saving and current account classes

![alt text](image-1.png)

---

### AccountDataFormat

#### DB - schema

![alt text](image-2.png)

---

### BankRepository

#### In-memory repository act as DB

![alt text](image-3.png)

---

### SavingAccount

![alt text](image-4.png)

---

### CurrentAccount

![alt text](image-5.png)

---
