using System;
using libCompEmp;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public class Menu
    {
        private readonly Repository _repo;

        public Menu()
        {
            _repo = AppContextInitializer.CreateRepository();
        }

        public void Run()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                switch (choice)
                {
                    case 1: ManageCompanies(); break;
                    case 2: ManageEmployees(); break;
                    case 3: ViewData(); break;
                    case 4: ClearAllData(); break;
                    case 5: return;
                    default: ViewUtils.PrintError("Неверный пункт меню."); Console.ReadKey(); break;
                }
            }
        }

        private void ManageCompanies()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление компаниями");
                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать список компаний");
                Console.WriteLine("3. Обновить компанию");
                Console.WriteLine("4. Удалить компанию");
                Console.WriteLine("5. Назад");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                if (choice == 5) return;

                switch (choice)
                {
                    case 1:
                        var name = ConsoleInput.ReadString("Введите название: ");
                        if (string.IsNullOrWhiteSpace(name)) ViewUtils.PrintError("Название не может быть пустым.");
                        else _repo.AddCompany(name);
                        break;
                    case 2:
                        foreach (var c in _repo.GetCompanies()) ViewUtils.PrintCompanyInfo(c);
                        break;
                    case 3:
                        int id = ConsoleInput.ReadInt("Введите ID компании: ");
                        var comp = _repo.GetCompany(id);
                        if (comp != null) comp.Name = ConsoleInput.ReadString("Новое название: ") ?? comp.Name;
                        else ViewUtils.PrintError("Компания не найдена.");
                        break;
                    case 4:
                        int delId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var delComp = _repo.GetCompany(delId);
                        if (delComp != null && ConsoleInput.Confirm("Подтвердите удаление: у/п"))
                        {
                            _repo.RemoveCompany(delComp);
                        }
                        break;
                }
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        private void ManageEmployees()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление сотрудниками");
                Console.WriteLine("1. Добавить сотрудника");
                Console.WriteLine("2. Показать сотрудников");
                Console.WriteLine("3. Обновить сотрудника");
                Console.WriteLine("4. Удалить сотрудника");
                Console.WriteLine("5. Назад");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                if (choice == 5) return;

                switch (choice)
                {
                    case 1:
                        int compId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var comp = _repo.GetCompany(compId);
                        if (comp == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                        var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
                        if (!string.IsNullOrWhiteSpace(name)) _repo.AddEmployee(name, comp);
                        break;
                    case 2:
                        int viewId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var viewComp = _repo.GetCompany(viewId);
                        if (viewComp != null) ViewUtils.PrintCompanyInfo(viewComp);
                        else ViewUtils.PrintError("Компания не найдена.");
                        break;
                    case 3:
                        int updCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var updComp = _repo.GetCompany(updCompId);
                        if (updComp == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                        int updEmpId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                        var updEmp = _repo.GetEmployee(updEmpId, updCompId);
                        if (updEmp != null) updEmp.Name = ConsoleInput.ReadString("Новое имя: ") ?? updEmp.Name;
                        else ViewUtils.PrintError("Сотрудник не найден.");
                        break;
                    case 4:
                        int delCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                        var delComp = _repo.GetCompany(delCompId);
                        if (delComp == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                        int delEmpId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                        var delEmp = _repo.GetEmployee(delEmpId, delCompId);
                        if (delEmp != null && ConsoleInput.Confirm("Подтвердите удаление: у/п"))
                        {
                            _repo.RemoveEmployee(delEmp, delComp);
                        }
                        break;
                }
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        private void ViewData()
        {
            ViewUtils.PrintHeader("Просмотр данных");
            var comps = _repo.GetCompanies().ToList();
            Console.WriteLine($"Всего компаний: {comps.Count}");
            foreach (var c in comps)
            {
                ViewUtils.PrintCompanyInfo(c);
            }
            Console.ReadKey();
        }

        private void ClearAllData()
        {
            if (ConsoleInput.Confirm("Вы уверены, что хотите удалить все данные? (y/n): "))
            {
                foreach (var c in _repo.GetCompanies().ToList()) _repo.RemoveCompany(c);
                ViewUtils.PrintMessage("Данные очищены.");
            }
            else
            {
                ViewUtils.PrintMessage("Действие отменено.");
            }
            Console.ReadKey();
        }
    }
}