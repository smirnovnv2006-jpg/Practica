# Practica — производственная практика (NORBIT)
Студент: Смирнов Никита Валентинович, группа ИВТб-2302-06-00
Место: ООО «НОРБИТ», обособленное подразделение в г. Кирове

Полный отчёт: [Othet.md](Othet.md)
Финальный проект: https://github.com/smirnovnv2006-jpg/training-api

## Оглавление
1. [Типы данных](#1-типы-данных)
2. [ООП](#2-ооп)
3. [Коллекции](#3-коллекции)
4. [Делегаты](#4-делегаты)
5. [LINQ — StoreAnalytics](#5-linq--storeanalytics)
6. [UNIT — BookingSystem](#6-unit--bookingsystem)
7. [SQL — реляционная БД](#7-sql--реляционная-бд)
8. [ADO.NET + EF Core](#8-adonet--ef-core)
9. [HTTP — Postman](#9-http--postman)
10. [Финальное — TrainingApi](#10-финальное--trainingapi)

## 1. Типы данных
Папки: `TypesDataTask1`, `TypesDataTask2`
Суть: базовые типы C#, форматирование, циклы.
Сделано: функция сложных процентов по годам (вывод строкой, `:F2`); функция ромба из `X` с пустым центром и диагональю `N`.

## 2. ООП
Папка: `OOPTask`
Суть: продемонстрировать принципы ООП на классе фигуры.
Сделано: `Rectangle` — закрытые поля, свойства с валидацией (`Width`/`Height` бросают `ArgumentException`), вычисляемые `Perimeter`/`Area`, конструктор, демо защиты от некорректного состояния.
Ограничение: наследование, полиморфизм и абстракция в этом задании не реализовывались (один класс).

## 3. Коллекции
Папка: `Collections`
Суть: коллекции .NET и собственная структура данных.
Сделано: `SmartStack<T>` на массиве (конструкторы, `Push` с удвоением, `PushRange`, `Pop`/`Peek`/`Contains`, `Count`/`Capacity`, `IEnumerable<T>` вершина→основание, индексатор по глубине).

## 4. Делегаты
Папка: `Delegate`
Суть: делегаты, события, лямбды.
Сделано: `OrderProcessor`, делегат `ItemTotalCalculator`, `Predicate`/`Func`/`Action`, событие `OrderProcessed` + `OnOrderProcessed`, валидация внутри `Process`.

## 5. LINQ — StoreAnalytics
Папка: `LINQ`
Суть: аналитика магазина на LINQ.
Сделано: `BuildReport` — динамическая фильтрация, левое соединение, проекция, `OrderBy`/`ThenBy` + `Skip`/`Take`, `GroupBy`, `SelectMany`, `Distinct`, агрегаты; `Any`/`All`/`First`/`Single` и отложенное выполнение в `Program`.

## 6. UNIT — BookingSystem
Папка: `BookingSystem`
Суть: изолированные unit-тесты (MSTest).
Сделано: `BookingService` через 5 интерфейсов; fake-классы, `[TestInitialize]`, `[DataTestMethod]`/`[DataRow]`, `Assert.ThrowsException`; сценарии успеха, отказа оплаты, исключения, валидации, доступности, расчёта суммы.

## 7. SQL — реляционная БД
Файлы: `queries.sql`, `edustats_dump.sql`
Суть: проектирование БД, связи, индекс, дамп, запросы.
Сделано: БД EduStats (PostgreSQL), 6 таблиц (groups, students, teachers, subjects, submissions, analysis_results); типы integer/varchar/numeric/boolean/timestamp/uuid; связи 1:N и N:N (students↔subjects через submissions); уникальный индекс `ix_students_email`; дамп `pg_dump`; запросы: фильтр/сортировка, UPDATE, DELETE, GROUP BY, INNER/LEFT/RIGHT JOIN, INTERSECT, агрегаты.
Ограничение: выполнено в PostgreSQL/pgAdmin, не в SSMS.

## 8. ADO.NET + EF Core
Папка: `DbCrud`
Суть: CRUD двумя способами, строка подключения из `appsettings.json`.
Сделано: `ConfigurationBuilder` + `appsettings.json`; ADO.NET — `NpgsqlConnection` + `AdoStudentRepository` (GetAll/UpdateIsActive/Delete/Create); EF Core — `EduStatsDbContext`, маппинг `[Table]`/`[Column]`, Fluent API (HasKey, HasIndex unique); CRUD через `Add`/`Remove`/`SaveChanges` и LINQ.

## 9. HTTP — Postman
Папка: `HTTP`
Суть: методы HTTP, коды состояния, структура запроса/ответа.
Сделано (4 скриншота): GET ЦБ РФ (XML); GET dummy employees (200); POST jsonplaceholder/users (201); GET jsonplaceholder/users (200).

## 10. Финальное — TrainingApi
Репозиторий: https://github.com/smirnovnv2006-jpg/training-api
Суть: веб-приложение учёта тренировок (ASP.NET Core Web API + PostgreSQL + Vue).
Сделано: 3 контроллера; правила 1440 мин/день, только активные упражнения, замок поля «Упражнение»; итоги дня со стикерами и итоги месяца; Vue локально; Swagger + XML-комментарии. Скриншоты — папка «Скриншоты».

## Технологии
C# / .NET, ASP.NET Core Web API, EF Core, ADO.NET (Npgsql), PostgreSQL,
Vue 3, Swagger, Postman, MSTest, git.
