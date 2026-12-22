# Отчёт по модульному тестированию (Вариант 3 — C#)

**Проект:** `PartA.Tests` (xUnit) для ядра `Dijkstra` и консольной программы `Program`.
**Среда:** .NET 10.0, xUnit 2.9.2, coverlet.collector.

---

## 1. Цель

Покрыть библиотеку `DijGraph`/`DijkstraCore` и CLI-вывод модульными тестами xUnit, найти и исправить ошибки через отладчик, измерить покрытие кода (не менее 70% строк ядра).

---

## 2. Состав работ

| Артефакт | Путь |
|---|---|
| Проект тестов | `tests/tests.csproj` |
| Тесты алгоритма | `tests/DijkstraTests.cs` |
| Тесты CLI | `tests/CliTests.cs` |
| Тест-дизайн | `docs/tests.md` |
| Журнал отладки | `docs/debug.md` |
| Отчёт о покрытии | `docs/coverage.md` |
| Подсчёт покрытия | `coverage.ps1` |
| Примеры | `examples/01.in`, `examples/01.out` |

---

## 3. Тест-дизайн

Составлена таблица классов эквивалентности и границ (см. `docs/tests.md`). В неё вошли:

- граф из примера ТЗ;
- граница: одна вершина (`n = 1`);
- недостижимая вершина;
- два пути равной длины;
- равный путь найден позже (не перезаписывает `prev`);
- кратные рёбра;
- петля;
- граница: веса `0` и `10^6` на цепочке из 1000 вершин;
- ошибки заголовка, числа в ребре, вершины вне диапазона, отрицательного веса, веса > `10^6`, нехватки рёбер.

Ожидаемые результаты взяты из ТЗ модуля, а не из вывода программы.

---

## 4. Реализованные тесты

**Итого:** 19 тестов (18 `[Fact]` + 1 `[Theory]` с 3 `InlineData`).

### 4.1. Ядро (`DijkstraTests.cs`)

| ID | Тест | Что проверяет |
|---|---|---|
| T01 | `Run_ExampleFromSpec_ReturnsExpectedDistances` | пример ТЗ: `dist = [0,3,1,8,7]`, путь `1 3 2 5` |
| T02 | `Run_SingleVertex_ReturnsZeroPath` | `n = 1`: `dist[0] = 0`, путь длины 1 |
| T03 | `Run_UnreachableVertex_ReturnsInf` | недостижимая вершина: `dist = Inf`, путь 0 |
| T04 | `Run_EqualLengthPaths_ChoosesSmallerIndex` | при равенстве берётся меньший номер |
| T05 | `Run_LaterEqualPath_DoesNotOverwritePrev` | равный путь позже не перезаписывает `prev` |
| T06 | `AddEdge_DuplicateEdges_KeepsMinimum` | кратные рёбра → минимальное |
| T07 | `AddEdge_SelfLoop_Ignored` | петля игнорируется |
| T08 | `Run_ChainMaxWeights_NoOverflow` | цепочка 1000 вершин, вес `10^6`, без переполнения |
| T09 | `Run_BadHeader_ReturnsError` | `ERROR: bad header`, код 1 |
| T10 | `AddEdge_VertexOutOfRange_Throws` | `DijException("vertex out of range")` |
| T11 | `AddEdge_NegativeWeight_Throws` | `DijException("negative weight")` |
| T12 | `AddEdge_WeightTooLarge_Throws` | `DijException("weight out of range")` |
| T13 | `Run_NotEnoughEdges_ReturnsError` | `ERROR: not enough edges`, код 1 |
| T14 | `Run_ZeroWeight_ReturnsZeroDistance` | вес 0 — валидное ребро |
| T15 | `Run_StartEqualsTarget_ReturnsSingleVertexPath` | `s == t` → путь из одной вершины |
| T16 | `Run_VariousWeights_ReturnsWeight` | `[Theory]` с весами 0, 1, `10^6` |

### 4.2. Консоль (`CliTests.cs`)

| Тест | Что проверяет |
|---|---|
| `Run_Example_MatchesOutFile` | вывод `Program.Run` совпадает с `examples/01.out` байт в байт, `\r\n → \n`, код возврата 0 |

Требования к тестам выполнены:
- не меньше 10 методов `[Fact]`/`[Theory]` — 19;
- не меньше 3 на границы — T02, T08, T14, T15, T16;
- не меньше 2 на исключения — T10, T11, T12;
- параметризованный тест — T16 (`[Theory]` + `[InlineData]`);
- исключения: проверяются тип `DijException` и текст `Message` (`Assert.Contains`);
- Arrange / Act / Assert в каждом тесте;
- имена `Метод_Условие_Результат`;
- тесты независимы, без случайных данных (seed не требуется).

---

## 5. Отладка

Найденные и исправленные проблемы:

### 5.1. `Run_LaterEqualPath_DoesNotOverwritePrev`

- **Ожидалось:** `prev[2] = 1` (путь через вершину 2).
- **Получено:** `prev[2] = 0` (прямой путь 1 → 3).
- **Точка останова:** `DijkstraCore.Run`, строка релаксации `if (nd < dist[i])`.
- **Watch:** `dist[2] = 2`, `nd = 1 + 1 = 2` → условие `<` ложно, `prev` не перезаписан.
- **Причина:** ожидание в тесте противоречило правилу ТЗ (обновление только при строгом уменьшении). Ядро работает верно.
- **Исправление:** `Assert.Equal(0, prev[2])`.

### 5.2. `CliTests.Run_Example_MatchesOutFile`

- **Ошибка:** `DirectoryNotFoundException: ...\examples\01.out`.
- **Причина:** папка `examples` лежит в `Project_C#\Project_C#\examples`, а в `tests.csproj` был неверный путь копирования.
- **Исправление:** в `tests.csproj` указан `None Include="..\Project_C#\examples\**\*"` с `Link="examples\..."` и `CopyToOutputDirectory="PreserveNewest"`. Файл `01.out` создан рядом с `01.in`.

Других падений не было: остальные 17 тестов прошли с первого запуска.

---

## 6. Покрытие

Команды:

```powershell
dotnet test --collect:"XPlat Code Coverage"
powershell -ExecutionPolicy Bypass -File coverage.ps1

## 7. Ссылка

https://github.com/ZhirnovArtem/Practicum