using PractLibrary.DTOs;
using PractLibrary.Services;

namespace Task1
{
    public class UsersMenuActions(
        UserService userService,
        RoleService roleService,
        ConsoleHelper consoleHelper,
        ConsoleNavigation consoleNavigation,
        DataFormater dataFormater
            )
    {
        public async Task UsersViewAsync()
        {
            var pageSize = 3;
            var currentPage = 1;

            var users = await userService.GetUserDtosAsync();
            var pagesCount = (int)Math.Ceiling((decimal)users.Count / pageSize);

            int addWidth = 2;

            string filter = "";
            string sortBy = "";
            bool isDesc = false;

            while (true)
            {
                Console.Clear();

                var filteredUsers = users
                    .Where(u => u.FirstName.Contains(filter)
                        || u.Login.Contains(filter)
                        || u.UserRole.Contains(filter));

                var sortedUsers = sortBy switch
                {
                    "Login" => isDesc
                        ? filteredUsers.OrderByDescending(u => u.Login)
                        : filteredUsers.OrderBy(u => u.Login),
                    "Role" => isDesc
                        ? filteredUsers.OrderByDescending(u => u.UserRole)
                        : filteredUsers.OrderBy(u => u.UserRole),
                    "Name" => isDesc
                        ? filteredUsers.OrderByDescending(u => u.FirstName)
                        : filteredUsers.OrderBy(u => u.FirstName),
                    _ => filteredUsers
                };
                
                var prettyUsers = sortedUsers
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();


                Console.WriteLine("=====Список пользователей=====\n");

                if (users is null)
                    Console.WriteLine("Список пользователей пуст\n");
                else
                {
                    var usersType = users.GetType().GetGenericArguments()[0];
                    var userModel = usersType.GetProperties();

                    List<int> widthColumns = new();

                    foreach (var prop in userModel)
                    {
                        int columnWidth = Math.Max(
                            prop.Name.Length,
                            users.Max(u => prop
                                .GetValue(u)?
                                .ToString()?.Length ?? 0)) + addWidth;
                        widthColumns.Add(columnWidth);
                    }

                    int intersectionCount = widthColumns.Count;
                    var tableWidth = widthColumns.Sum() + intersectionCount;

                    var rowBorder = new string('-', tableWidth);

                    Console.WriteLine(rowBorder);
                    for (int i = 0; i < userModel.Length; i++)
                        Console.Write(dataFormater.DataTableCenter(userModel[i].Name, widthColumns[i]) + "|");
                    Console.WriteLine("\n" + rowBorder);

                    foreach (var user in prettyUsers)
                    {
                        for (int i = 0; i < userModel.Length; i++)
                        {
                            var userPropValue = userModel[i].GetValue(user)?.ToString();
                            Console.Write(dataFormater.DataTableCenter(userPropValue, widthColumns[i]) + "|");
                        }
                        Console.WriteLine();
                    }
                    Console.WriteLine(rowBorder + "\n");

                    string pages = $"[{currentPage} / {pagesCount}]";
                    Console.WriteLine(dataFormater.DataTableCenter(pages, tableWidth) + "\n");
                }

                Console.WriteLine($"Поиск: {filter}\n");

                Console.WriteLine("[<-] - Предыдущая страница");
                Console.WriteLine("[->] - Следующая страница\n");

                Console.WriteLine("[A+Ctrl] - Сортировать по возрастанию");
                Console.WriteLine("[D+Ctrl] - Сортировать по убыванию");
                Console.WriteLine("[1] - По логину");
                Console.WriteLine("[2] - По роли");
                Console.WriteLine("[3] - По имени\n");

                Console.WriteLine("\n[ESC] - Выход в главное меню");

                var key = Console.ReadKey(true);

                switch ((key.Key, key.Modifiers))
                {
                    case (ConsoleKey.LeftArrow, ConsoleModifiers.None):
                        if (currentPage > 1)
                            currentPage--;
                        break;
                    case (ConsoleKey.RightArrow, ConsoleModifiers.None):
                        if (currentPage < pagesCount)
                            currentPage++;
                        break;
                    case (ConsoleKey.Escape, ConsoleModifiers.None):
                        return;
                    case (ConsoleKey.Backspace, ConsoleModifiers.None):
                        if (filter.Length > 0)
                            filter = filter[..^1];
                        break;
                    case (ConsoleKey.A, ConsoleModifiers.Control):
                        isDesc = false;
                        break;
                    case (ConsoleKey.D, ConsoleModifiers.Control):
                        isDesc = true;
                        break;
                    case (ConsoleKey.D1, ConsoleModifiers.None):
                        sortBy = "Login";
                        break;
                    case (ConsoleKey.D2, ConsoleModifiers.None):
                        sortBy = "Role";
                        break;
                    case (ConsoleKey.D3, ConsoleModifiers.None):
                        sortBy = "Name";
                        break;
                    default:
                        if (!char.IsControl(key.KeyChar))
                        {
                            filter += key.KeyChar;
                        }
                        break;
                }
            }
        }

        public async Task UserDetailsViewAsync()
        {
            Console.Clear();

            Console.Write("Введите ID пользователя: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("\nНекорректный ID");
                consoleNavigation.WaitQuit();
                return;
            }

            Console.WriteLine();

            var user = await userService.GetUserDetailsDtoAsync(userId);

            if (user == null)
            {
                Console.WriteLine($"Пользователь {userId} не найден");
                consoleNavigation.WaitQuit();
                return;
            }

            int addWidth = 2;
            var userProps = user.GetType().GetProperties();

            List<string> propsValues = new();
            for (int i = 0; i < userProps.Length; i++)
                propsValues.Add(userProps[i].GetValue(user)?.ToString() ?? "");

            List<int> widthValueColumns = new();

            foreach (var prop in userProps)
            {
                int columnWidth = Math.Max(
                    prop.Name.Length,
                    propsValues.Max(p => prop
                        .GetValue(user)?
                        .ToString()?.Length ?? 0)) + addWidth;
                widthValueColumns.Add(columnWidth);
            }

            int intersectionCount = widthValueColumns.Count;
            var tableWidth = widthValueColumns.Sum() + intersectionCount;

            var rowBorder = new string('-', tableWidth);

            Console.WriteLine($"=====Пользователь {userId}=====");

            Console.WriteLine();

            Console.WriteLine(rowBorder);

            for (int i = 0; i < userProps.Length; i++)
                Console.Write(dataFormater.DataTableCenter(userProps[i].Name, widthValueColumns[i]) + "|");

            Console.WriteLine("\n" + rowBorder);

            for (int i = 0; i < userProps.Length; i++)
                Console.Write(dataFormater.DataTableCenter(propsValues[i], widthValueColumns[i]) + "|");
            Console.WriteLine();

            Console.WriteLine(rowBorder);

            consoleNavigation.WaitQuit();
        }

        public async Task InsertUserViewAsync()
        {
            Console.Clear();

            Console.WriteLine($"=====ДОБАВЛЕНИЕ ДАННЫХ=====");

            var firstName = consoleHelper.WriteUnrequiredString("Имя:");
            var lastName = consoleHelper.WriteUnrequiredString("Фамилия:");

            var login = consoleHelper.WriteRequiredString("Логин: ");
            var email = consoleHelper.WriteRequiredString("Почта: ");
            var phoneNumber = consoleHelper.WriteRequiredString("Номер телефона: ");
            var password = consoleHelper.WriteRequiredString("Пароль: ");

            var roles = await roleService.GetRoleDtosAsync();

            if (roles is null)
            {
                Console.WriteLine("Список ролей пуст");
                consoleNavigation.WaitQuit();
                return;
            }
            ;

            Console.WriteLine("=====Список ролей=====");
            foreach (var role in roles)
                Console.WriteLine($"[{role.Id}] - [{role.Name}]");

            var roleId = consoleHelper.WriteRoleId("Роль: ", roles);

            var createUserDto = new CreateUserDto
            {
                FirstName = firstName,
                LastName = lastName,
                Login = login,
                Email = email,
                PhoneNumber = phoneNumber,
                Password = password,
                RoleId = roleId
            };

            try
            {
                await userService.AddUserAsync(createUserDto);
                Console.WriteLine($"Пользователь успешно добавлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            consoleNavigation.WaitQuit();
        }

        public async Task UpdateUserViewAsync()
        {
            Console.Clear();

            Console.WriteLine($"=====ИЗМЕНЕНИЕ ДАННЫХ=====");

            var userId = consoleHelper.WriteRequiredInt("ID пользователя: ");

            var firstName = consoleHelper.WriteUnrequiredString("Имя:");
            var lastName = consoleHelper.WriteUnrequiredString("Фамилия:");

            var login = consoleHelper.WriteRequiredString("Логин: ");
            var email = consoleHelper.WriteRequiredString("Почта: ");
            var phoneNumber = consoleHelper.WriteRequiredString("Номер телефона: ");

            var roles = await roleService.GetRoleDtosAsync();

            if (roles == null)
            {
                Console.WriteLine("Список ролей пуст. Добавление пользователя невозможно");
                consoleNavigation.WaitQuit();
                return;
            };

            Console.WriteLine("=====Список ролей=====");
            foreach (var role in roles)
                Console.WriteLine($"[{role.Id}] - [{role.Name}]");

            var roleId = consoleHelper.WriteRoleId("Роль: ", roles);

            var password = consoleHelper.WriteRequiredString("Подтвердите изменения паролем: ");

            var updateUserDto = new UpdateUserDto
            {
                FirstName = firstName,
                LastName = lastName,
                Login = login,
                Email = email,
                PhoneNumber = phoneNumber,
                RoleId = roleId
            };

            try
            {
                await userService.UpdateUserAsync(userId, updateUserDto, password);
                Console.WriteLine($"Данные пользователя {userId} успешно обновлены");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            consoleNavigation.WaitQuit();
        }

        public async Task DeleteUserViewAsync()
        {
            Console.Clear();

            Console.WriteLine($"=====УДАЛЕНИЕ ДАННЫХ=====");
            var userId = consoleHelper.WriteRequiredInt("ID пользователя: ");

            Console.WriteLine("Вы уверены, что хотите удалить пользователя? [y/n]");

            if (Console.ReadKey(true).Key != ConsoleKey.Y)
            {
                Console.WriteLine("Удаление отменено");
                consoleNavigation.WaitQuit();
                return;
            }

            try
            {
                await userService.DeleteUserAsync(userId);
                Console.WriteLine($"Пользовать успешно удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            consoleNavigation.WaitQuit();
        }
    }
}
