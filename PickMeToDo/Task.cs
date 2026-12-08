using MySql.Data;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PickMeToDo
{
    // В этом файле находятся классы предметной области и методы работы с MySQL.
    // User описывает пользователя и его задачи, Task описывает отдельную задачу.
    // Текущая демонстрационная авторизация из LoginWindow пока не обращается к этим методам.
    public class User
    {
        //аттрибуты класса
        public int Id {  get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Name {  get; set; }
        public int Role {  get; set; }
        
        public List<Task> Tasks { get; set; } //лист с задачами

        public MySqlConnection Conn { get; set; } //связь с БД

        //конструктор класса - один пустой, другой с автоматическим заполнением переменных

        public User() { Tasks = new List<Task>(); }
        public User(string login, string password, string name, int role, MySqlConnection conn) 
        {   
            Login = login;
            Password = password;
            Name = name;
            Role = role;
            Conn = conn;
            Tasks = new List<Task>();
        }

        public User(string login, MySqlConnection conn)
        {
            Login = login;
            Conn = conn;
            Tasks = new List<Task>();
        }

        public bool CheckPassword(string password)
        {
            
                    if (!(password == Password))
                    {
                        MessageBox.Show("Пароль неверный.");
                        return false;
                    }
                    else
                    {
                        return true;
                    }
               

        }

        public void AddUser() //добавление нового пользователя в БД
        {
            try
            {
                Conn.Open();
                string command = $"insert into user (login,password,name,role) values ('{Login}', '{Password}', '{Name}', {Role})";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally
            {
                Conn.Close();
            }
        }

        public void LoadUserFromDb() //загружаем данные пользователя из БД по логину
        {
            //загружаем данные пользователя

            try
            {
                Conn.Open();
                string command = $"select iduser, password, name, role from user where login like '{Login}';";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    if (!rd.HasRows)
                    {
                        MessageBox.Show("Неправильный логин");
                        return;
                    }
                    //подставляем значения в данные
                    Id = Convert.ToInt32(rd[0]);
                    Password = rd[1].ToString();
                    Name = rd[2].ToString();
                    Role = Convert.ToInt32(rd[3]);
                }
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally { Conn.Close(); }

            LoadTasks();
        }

        public void LoadTasks() //загружаем лист задач по id
        {
            //очищаем лист задач
            Tasks.Clear();
            //загружаем из БД записи
            try
            {
                Conn.Open();
                string command = $"select idtask, task_name, task_text, status, category from task where user like {Id};";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Task task = new Task(rd[1].ToString(), rd[2].ToString(), Convert.ToInt32(rd[3]), Convert.ToInt32(rd[4]), Conn, Id);
                    task.Id = Convert.ToInt32(rd[0]);
                    Tasks.Add(task);
                }
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally { Conn.Close(); }
        }

    }
    public class Task
    {
        //аттрибуты класса
        public int Id { set; get; }
        public string Name { set; get; }
        public string Text { set; get; }
        public int Status { set; get; }
        public int Category { set; get; }
        public int UserId { set; get; }

        MySqlConnection Conn { get; set; } //связь с БД


        //конструктор класса - один пустой, другой с автоматическим заполнением переменных

        public Task() { }

        public Task(string name, string text, int status, int category, MySqlConnection conn, int userId)
        {
            Name = name;
            Text = text;
            Status = status;
            Conn = conn;
            Category = category;
            UserId = userId;
        }

        public void AddToDB() //добавление задачи в базу данных
        {
            try
            {
                Conn.Open();
                string command = $"insert into task (user,task_name,task_text,category, status) values ({UserId},'{Name}', '{Text}', '{Category}', {Status})";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally
            {
                Conn.Close();
            }
        }

        public void ChangeTask() //изменение задачи в базе данных
        {
            try
            {
                Conn.Open();
                string command = $"update task set user = {UserId}, task_name = '{Name}', task_text = '{Text}', category = '{Category}', status = {Status} where idtask like {Id}";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally
            {
                Conn.Close();
            }
        }
        public void DeleteTask() //удаление задачи в базе данных
        {
            try
            {
                Conn.Open();
                string command = $"delete from task where idtask = {Id}";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally
            {
                Conn.Close();
            }
        }

        public void CompleteTask(bool Checked)
        {
            Status = Convert.ToInt32(Checked);
            try
            {
                Conn.Open();
                string command = $"update task set status = {Status} where idtask like {Id}";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally
            {
                Conn.Close();
            }
        }

        //метод чтобы взять id категории

        public void GetIdCategory(string name)
        {
            try
            {
                Conn.Open();
                string command = $"select idcategory from category where category_name = '{name}';";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Category = Convert.ToInt32(rd[0]);
                    return;
                }
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally { Conn.Close(); }
            
        }

        public string GetNameCategory()
        {
            try
            {
                Conn.Open();
                string command = $"select category_name from category where idcategory = '{Category}';";
                MySqlCommand cmd = new MySqlCommand(command, Conn);
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    
                    return rd[0].ToString();
                }
            }
            catch (MySqlException ex) { MessageBox.Show("Ошибка - " + ex.ToString()); }
            finally { Conn.Close(); }
            return "";

        }
    }
}
