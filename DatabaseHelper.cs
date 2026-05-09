using System;
using System.Data.SQLite;
using System.IO;

namespace NailSalon
{
    public static class DatabaseHelper
    {
        private static string databasePath = "Salon.db";
        private static string connectionString = $"Data Source={databasePath};Version=3;";

        public static void CreateDatabase()
        {
            if (File.Exists(databasePath))
                return;

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createClientsTable = @"
                    CREATE TABLE клиенты (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ФИО TEXT NOT NULL,
                        телефон TEXT NOT NULL,
                        ДатаРождения TEXT,
                        Email TEXT,
                        Адрес TEXT,
                        ДатаПервойЗаписи TEXT,
                        КоличествоПосещений INTEGER DEFAULT 0,
                        Скидка REAL DEFAULT 0,
                        Комментарии TEXT
                    )";

                string createMastersTable = @"
                    CREATE TABLE мастера (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ФИО TEXT NOT NULL,
                        телефон TEXT NOT NULL,
                        Специализация TEXT,
                        Стаж INTEGER DEFAULT 0,
                        ДатаТрудоустройства TEXT,
                        ГрафикРаботы TEXT,
                        Рейтинг REAL DEFAULT 0,
                        Фотография TEXT
                    )";

                string createMaterialsTable = @"
                    CREATE TABLE материалы (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        маркировка TEXT,
                        цена TEXT,
                        годен_до TEXT,
                        цена_за_использование TEXT
                    )";

                string createOrdersTable = @"
                    CREATE TABLE Записи (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        ФИО_клиента TEXT NOT NULL,
                        Телефон TEXT NOT NULL,
                        Услуга TEXT NOT NULL,
                        Дата TEXT NOT NULL,
                        Время TEXT NOT NULL,
                        Мастер TEXT NOT NULL,
                        Адрес_выезда TEXT,
                        Выезд_на_дом INTEGER DEFAULT 0
                    )";

                string createUsersTable = @"
                    CREATE TABLE пользователи (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Логин TEXT NOT NULL UNIQUE,
                        Пароль TEXT NOT NULL,
                        Роль TEXT NOT NULL,
                        СвязанныйID INTEGER
                    )";

                using (var cmd = new SQLiteCommand(createClientsTable, connection))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createMastersTable, connection))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createMaterialsTable, connection))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createOrdersTable, connection))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createUsersTable, connection))
                    cmd.ExecuteNonQuery();

                InsertTestData(connection);
            }
        }

        private static void InsertTestData(SQLiteConnection connection)
        {
            string insertAdmin = @"INSERT INTO пользователи (Логин, Пароль, Роль, СвязанныйID)
                                    VALUES ('admin', '123', 'Администратор', NULL)";
            using (var cmd = new SQLiteCommand(insertAdmin, connection))
                cmd.ExecuteNonQuery();

            string insertMaster = @"INSERT INTO пользователи (Логин, Пароль, Роль, СвязанныйID)
                                    VALUES ('master', '123', 'Мастер', 1)";
            using (var cmd = new SQLiteCommand(insertMaster, connection))
                cmd.ExecuteNonQuery();

            string insertClient1 = @"INSERT INTO клиенты (ФИО, телефон, Email, Адрес, Скидка, Комментарии)
                                    VALUES ('Иванова Анна', '+7 (912) 345-67-89', 'anna@mail.ru', 'г. Иркутск, ул. Ленина 10', 5, 'Постоянный клиент')";
            string insertClient2 = @"INSERT INTO клиенты (ФИО, телефон, Email, Адрес, Комментарии)
                                    VALUES ('Петрова Мария', '+7 (923) 456-78-90', 'maria@mail.ru', 'г. Иркутск, ул. Байкальская 25', 'Новый клиент')";

            using (var cmd = new SQLiteCommand(insertClient1, connection))
                cmd.ExecuteNonQuery();
            using (var cmd = new SQLiteCommand(insertClient2, connection))
                cmd.ExecuteNonQuery();

            string insertMaster1 = @"INSERT INTO мастера (ФИО, телефон, Специализация, Стаж, ГрафикРаботы, Рейтинг)
                                    VALUES ('Анна Смирнова', '+7 (945) 678-90-12', 'Маникюр, педикюр', 5, 'Пн-Сб 10:00-19:00', 4.8)";
            string insertMaster2 = @"INSERT INTO мастера (ФИО, телефон, Специализация, Стаж, ГрафикРаботы, Рейтинг)
                                    VALUES ('Екатерина Кузнецова', '+7 (956) 789-01-23', 'Наращивание, дизайн', 3, 'Вт-Вс 11:00-20:00', 4.9)";

            using (var cmd = new SQLiteCommand(insertMaster1, connection))
                cmd.ExecuteNonQuery();
            using (var cmd = new SQLiteCommand(insertMaster2, connection))
                cmd.ExecuteNonQuery();
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}