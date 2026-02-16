> ##### __This project follows _C#_.__

---

> # BankManagementAPI

> ## `About :`

> `BankManagementAPI` allows user to

- Open new saving account
- Open new current account
- Transfer Money to other account
- Deposit to account
- Withdraw from account
- View all past transaction
- view account details

> This project demonstrate use of OOP concepts like `Encapsulation`, `Polymorphism`, `Abstraction` and `Inheritance`.

---

> ### How `Encapsulation` is used ?

```csharp
private int _accouontNumber;

public int AccountNumber
{
    get { return _accouontNumber; }
    set { _accouontNumber = value; }
}
```

> `Encapsulation` means hiding the ineernal data and allowing access through properties whcih are controlled.

- In the example we have this field

```csharp
private int _accouontNumber;
```

- This field is private and other classes can not access it.
- As its in c# we have used an underscore as naming convention to denote its private field.

- Then we have this property

```csharp
public int AccountNumber
{
    get { return _accouontNumber; }
    set { _accouontNumber = value; }
}
```

- Other classes can use it to set and retriece its value.

---

> ### How `Polymorphism` is used ?

- The `BankAccount.cs` is abstract base class and declares this method.

```csharp
public abstract int Depostit(int accountNumber, double depositAmount, string referenceNote = "");
```

- It was override by both `SavingAccount.cs` and `CurrentAccount.cs`.

- Both classes implements their own concreate methods and still carries same name and same type of parameters.

> This is an example of runtime `polymophism`.

---

> ### Why the `abstration` is required ?

- In my point of view, abstration is required for the `loosely coupling`.

- Instead of letting `base class` to implement the method we let it only `declare` and force `child class` to `implement` it.

- In future due to any requirement if we need to change method for let's say for only `SavingAccount` we would need to write multiple conditions in base class implementation.

- Therefor if we declare it as `abstract method` in `abstract base class`, child class like `SavingAccount` can have their own implementations, and any future requirements can be implemented without breaking code of the `CurrentAccount` class.
