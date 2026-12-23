# Практические работы №19 и №20 по C# (Вариант 6)

Репозиторий содержит решения практических работ №19 и №20 по C# (.NET 10), вариант 6, а также оформленные отчёты в форматах `.docx` и `.pdf`.

## Структура репозитория

- `Lab19_Variant6/` — Практическая работа №19 **«Классы. Перегрузка операций»** (класс `Uravnenie`, перегрузка `++`, `--`, `implicit double`, `explicit bool`, `==`, `!=`, класс-коллекция `UravnenieArray`, поиск уравнения с наибольшим по модулю корнем).
- `Lab20_Variant6/` — Практическая работа №20 **«Наследование и виртуальные функции. Интерфейсы»** (иерархия `Place` → `Region`, `City` → `Megapolis`, `Address`):
  - `Part1_Virtual/` — иерархия с виртуальными методами (`virtual`/`override`);
  - `Part1_NonVirtual/` — иерархия без виртуальных методов (`new`);
  - `Part2_RTTI/` — динамическая идентификация типов (`is`, `as`) и 4 запроса;
  - `Part3_Interfaces/` — интерфейсы `IInit`, `IComparable`, `IComparer`, `ICloneable`, бинарный поиск и сравнение глубокого клонирования с поверхностным копированием.

## Запуск

```powershell
dotnet run --project Lab19_Variant6/Lab19_Variant6.csproj
dotnet run --project Lab20_Variant6/Part1_Virtual/Lab20_Part1_Virtual.csproj
dotnet run --project Lab20_Variant6/Part1_NonVirtual/Lab20_Part1_NonVirtual.csproj
dotnet run --project Lab20_Variant6/Part2_RTTI/Lab20_Part2.csproj
dotnet run --project Lab20_Variant6/Part3_Interfaces/Lab20_Part3.csproj
```
