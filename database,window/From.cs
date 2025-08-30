using FluentValidation;

using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;


namespace database_window
{
    public partial class Bank_system : Form
    {
        public Bank_system()
        {

            Text = "Bank_system";
            Width = 300;
            Height = 250;

            Label welcome_label = new()
            {
                Text = "Welcome to Khalifa Bank",
                Location = new Point(75, 10),
                AutoSize = true
            };
            Controls.Add(welcome_label);

            Label Time_Date = new()
            {
                Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Location = new Point(90, 40),
                AutoSize = true

            };
            Controls.Add(Time_Date);

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += (sender, e) =>
            {
                Time_Date.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            };
            timer.Start();


            Button Create_Account = new()
            {
                Text = "Create Account",
                Location = new Point(100, 80),
                AutoSize = true
            };
            Create_Account.Click += (sender, e) =>
            {
                Create_Account createAccountWindow = new();
                Load_Content_Create_account(createAccountWindow);

            };
            Controls.Add(Create_Account);

            Button Login_Account = new()
            {
                Text = "Login Account",
                Location = new Point(100, 120),
                AutoSize = true
            };
            Login_Account.Click += (sender, e) =>
            {
                Login_Account LoginAccountWindow = new();
                LoadContent_Login_account(LoginAccountWindow);

            };
            Controls.Add(Login_Account);

            Button Exit = new()
            {
                Text = "Exit",
                Location = new Point(110, 160),
                AutoSize = true

            };
            Exit.Click += (sender, e) =>
            {
                Application.Exit();
            };
            Controls.Add(Exit);

            void Load_Content_Create_account(Create_Account createAccountWindow)
            {
                createAccountWindow.Dock = DockStyle.Fill;
                Controls.Clear();
                Controls.Add(createAccountWindow);

                this.Height = createAccountWindow.Height + 100;
            }

            void LoadContent_Login_account(Login_Account loginAccountWindow)
            {
                loginAccountWindow.Dock = DockStyle.Fill;
                Controls.Clear();
                Controls.Add(loginAccountWindow);
                this.Height = loginAccountWindow.Height + 50;
            }

        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Database_Connection db = new Database_Connection();
    
            if (db.Status.StartsWith("Connected"))
            {
                Application.Run(new Bank_system());
            }
            else
            {
                MessageBox.Show(db.Status, "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }




    class Database_Connection : IDisposable
    {
        private MySqlConnection _connection;
        public string Status { get; private set; }

        // Constructor initializes the connection
        public Database_Connection()
        {
            string connectionString = "server=localhost;database=bank_system;user=root;password=Ali@07224705";
            
            

            try
            {

                Status = "Connected  successfully!";

                _connection = new MySqlConnection(connectionString);
                _connection.Open();
               
            }
            catch (Exception ex)
            {
                Status = "Error connecting to MySQL: " + ex.Message;
                
            }
        }

        // Expose the connection safely
        public MySqlConnection GetConnection()
        {
            return _connection;
        }

        // Dispose pattern to close connection properly
        public void Dispose()
        {
            if (_connection != null)
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                    _connection.Close();

                _connection.Dispose();
                _connection = null;
            }
        }

    }


    class Create_Account : UserControl
    {
        public TextBox name_textbox;
        public TextBox email_textbox;
        public TextBox password_textbox;
        public TextBox Balance_textbox;


        public Create_Account()
        {
            Text = "Create Account";
            Width = 300;
            Height = 350;

            Label Title = new Label
            {
                Text = "Create a new account",
                Location = new Point(75, 10),
                AutoSize = true
            };
            Controls.Add(Title);

            Label name_label = new Label
            {
                Text = "Name:",
                Location = new Point(10, 40),
                AutoSize = true
            };
            Controls.Add(name_label);

            name_textbox = new TextBox
            {
                Location = new Point(100, 40),
                Size = new Size(120, 20)
            };
            Controls.Add(name_textbox);

            Label email_label = new Label
            {
                Text = "Email:",
                Location = new Point(10, 80),
                AutoSize = true
            };
            Controls.Add(email_label);

            email_textbox = new TextBox
            {
                Location = new Point(100, 80),
                Size = new Size(120, 20)
            };
            Controls.Add(email_textbox);

            Label password_label = new Label
            {
                Text = "Password:",
                Location = new Point(10, 120),
                AutoSize = true
            };
            Controls.Add(password_label);

            password_textbox = new TextBox
            {
                Location = new Point(100, 120),
                Size = new Size(120, 20),
                UseSystemPasswordChar = true
            };
            Controls.Add(password_textbox);


            Label Balance = new Label
            {
                Text = "Balance:",
                Location = new Point(10, 160),
                AutoSize = true
            };
            Controls.Add(Balance);

            Balance_textbox = new TextBox
            {
                Location = new Point(100, 160),
                Size = new Size(120, 20)
            };
            Controls.Add(Balance_textbox);


            Button submit_button = new Button();
            submit_button.Text = "Submit";
            submit_button.Location = new Point(130, 200);
            submit_button.AutoSize = true;
            submit_button.Click += (sender, e) =>
            {

                Create_Account_Validator validator = new Create_Account_Validator();
                var result = validator.Validate(this);

                if (result.IsValid)
                {
                    using (var db = new Database_Connection())
                    {

                        if (db.Status.StartsWith("Connected") && decimal.TryParse(Balance_textbox.Text, out decimal Balance) && Balance > 0)
                        {

                            Entering_data(db, name_textbox.Text, email_textbox.Text, password_textbox.Text, Balance);



                        }
                        else
                        {
                            MessageBox.Show("invalid form,enter a valid positive numbers", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }


                    }

                }
                else
                {
                    MessageBox.Show(result.Errors[0].ErrorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            };
            Controls.Add(submit_button);


        }
        void LoadContent_UserProfile_fromCreate(User_profile us)
        {
            us.Dock = DockStyle.Fill;
            Controls.Clear();
            Controls.Add(us);


            var parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Height = us.Height + 120;
            }
        }

        void Entering_data(Database_Connection dbconn, string name, string email, string password, decimal balance)
        {


            try
            {

                string checkEmailQuery = "SELECT COUNT(*) FROM user_informations WHERE email = @Email";
                using (var cmd = new MySqlCommand(checkEmailQuery, dbconn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    long count = (long)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Email already exists. Please use a different email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 2️⃣ Insert new user
                string insertQuery = @"INSERT INTO user_informations (Name, email, password, Balance) 
                                       VALUES (@Name, @Email, @Password, @Balance)";
                using (var cmd = new MySqlCommand(insertQuery, dbconn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Balance", balance);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Open user profile window
                        User_profile userProfileWindow = new User_profile();
                        LoadContent_UserProfile_fromCreate(userProfileWindow);
                        Send_Mail(email);
                        User_Create_history(dbconn, email);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void Send_Mail(string recipientemail)
        {

            try
            {
                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                    message.To.Add(recipientemail);
                    message.Subject = "Account Creation";
                    message.Body = "Hello! Your Account in the Bank was created successfully";
                    message.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                        smtp.EnableSsl = true;
                        smtp.Send(message);
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        static void User_Create_history(Database_Connection dbConn, string email)
        {
            // take the prefix before "@gmail.com"
            string email_database_history = email.Replace("@gmail.com", "");

            string query = $@"
            CREATE TABLE IF NOT EXISTS `{email_database_history}_history_information` (
                ID INT PRIMARY KEY AUTO_INCREMENT,
                OPERATION VARCHAR(255),
                DATE_TIME VARCHAR(255),
                Balance_operated DOUBLE,
                Balance_remained DOUBLE
            );";

            using (MySqlCommand command = new MySqlCommand(query,dbConn.GetConnection()))
            {
                try
                {
                    
                  
                   command.ExecuteNonQuery(); // raw MySQL execution
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error logging user creation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        class Create_Account_Validator : AbstractValidator<Create_Account>
        {

            public Create_Account_Validator()
            {
                RuleFor(x => x.name_textbox.Text)
                    .NotEmpty()
                    .WithMessage("Name is required.");

                RuleFor(x => x.email_textbox.Text)
                    .NotEmpty()
                    .EmailAddress()
                    .WithMessage("Invalid email format. Must be a valid Gmail address ending with @gmail.com.")
                    .Must(email => email.EndsWith("@gmail.com", System.StringComparison.OrdinalIgnoreCase));

                RuleFor(x => x.password_textbox.Text)
                    .NotEmpty()
                    .MinimumLength(8)
                    .WithMessage("Password must be at least 8 characters long or longer.")
                    .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");


            }
        }
    }

    class Login_Account : UserControl
    {

        public TextBox email_textbox;
        public TextBox password_textbox;

        public Login_Account()
        {
            Text = "Login Account";
            Width = 300;
            Height = 300;

            Label Title = new Label
            {
                Text = "Login to your account",
                Location = new Point(75, 10),
                AutoSize = true
            };
            Controls.Add(Title);

            Label email = new Label
            {
                Text = "email",
                Location = new Point(10, 70),
                AutoSize = true

            };
            Controls.Add(email);

            email_textbox = new TextBox
            {
                Location = new Point(100, 70),
                Size = new Size(150, 20)
            };
            Controls.Add(email_textbox);

            Label password_label = new Label
            {
                Text = "Password:",
                Location = new Point(10, 110),
                AutoSize = true
            };
            Controls.Add(password_label);

            password_textbox = new TextBox
            {
                Location = new Point(100, 110),
                Size = new Size(150, 20),
                UseSystemPasswordChar = true
            };
            Controls.Add(password_textbox);

            Button login_button = new Button
            {
                Text = "Login",
                Location = new Point(130, 150),
                AutoSize = true
            };
            login_button.Click += (sender, e) =>
            {

                Database_Connection db3 = new();

                Check_Email(db3, email_textbox.Text, password_textbox.Text);
                Login(db3, email_textbox.Text, password_textbox.Text);



            };
            Controls.Add(login_button);



        }

        static void Send_Mail(string recipientemail)
        {

            try
            {
                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                    message.To.Add(recipientemail);
                    message.Subject = "Login Successfully";
                    message.Body = "Hello! You logged in to your Account in the Bank successfully";
                    message.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                        smtp.EnableSsl = true;
                        smtp.Send(message);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        static void Check_Email(Database_Connection dbConn, string email, string password)
        {
            bool emailExists = false;
            bool passwordExists = false;

            try
            {
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM user_informations WHERE email = @email", dbConn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    emailExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }

                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM user_informations WHERE password = @password", dbConn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@password", password);
                    passwordExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }

                if (!emailExists)
                {
                    MessageBox.Show("Email not found. Please create an account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!passwordExists)
                {
                    MessageBox.Show("Wrong password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking email/password existence: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void LoadContent_UserProfile_fromLogin(User_profile us)
        {
            us.Dock = DockStyle.Fill;
            Controls.Clear();
            Controls.Add(us);


            var parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Height = us.Height + 120;
            }
        }

        void Login(Database_Connection dbConn, string email, string password)
        {
            try
            {

                using (var conn = dbConn.GetConnection())
                {

                    string query = "SELECT Name, email, password, Balance FROM user_informations WHERE email = @Email AND password = @Password LIMIT 1";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // User found, retrieve data
                                string name = reader["Name"].ToString();
                                string userEmail = reader["email"].ToString();
                                string userPassword = reader["password"].ToString();
                                decimal balance = Convert.ToDecimal(reader["Balance"]);

                                // Send email after successful login
                                Send_Mail(userEmail);

                                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Open user profile window
                                User_profile userProfileWindow = new User_profile();
                                userProfileWindow.Get_User_Data(userProfileWindow.name_Text, userProfileWindow.email_Text, userProfileWindow.password_Text, userProfileWindow.Balance_Text, userEmail);
                                LoadContent_UserProfile_fromLogin(userProfileWindow);
                            }
                            else
                            {
                                MessageBox.Show("Login failed. Please check your email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




    } 

   class User_profile : UserControl
    {

        public Label name_Text;
        public Label email_Text;
        public Label password_Text;
        public Label Balance_Text;

        public User_profile()
        {


            Text = "User Profile";
            Width = 300;
            Height = 350;
            Label Title = new Label
            {
                Text = "Profile",
                Location = new Point(120, 10),
                AutoSize = true
            };
            Controls.Add(Title);

            Label name = new Label
            {
                Text = "Name: ",
                Location = new Point(10, 50),
                AutoSize = true
            };
            Controls.Add(name);

            name_Text = new Label
            {
                Location = new Point(70, 50),
                AutoSize = true
            };
            Controls.Add(name_Text);

            Label email = new Label
            {
                Text = "Email: ",
                Location = new Point(10, 80),
                AutoSize = true
            };
            Controls.Add(email);

            email_Text = new Label
            {
                Location = new Point(70, 80),
                AutoSize = true
            };
            Controls.Add(email_Text);

            Label password = new Label
            {
                Text = "Password: ",
                Location = new Point(10, 110),
                AutoSize = true
            };
            Controls.Add(password);

            password_Text = new Label
            {
                Location = new Point(70, 110),
                AutoSize = true
            };
            Controls.Add(password_Text);

            Label Balance = new Label
            {
                Text = "Balance: ",
                Location = new Point(10, 140),
                AutoSize = true
            };
            Controls.Add(Balance);

            Balance_Text = new Label
            {
                Location = new Point(70, 140),
                AutoSize = true
            };
            Controls.Add(Balance_Text);

            Button Add_Balance_window = new Button
            {
                Text = "Add Balance",
                Location = new Point(85, 180),
                Size = new Size(110, 20),
                AutoSize = true
            };
            Controls.Add(Add_Balance_window);

            Add_Balance_window.Click += (sender, e) =>
            {
                Add_Blance addBalanceWindow = new(email_Text.Text); // Pass current user's email
                addBalanceWindow.ShowDialog();
            };

            Button withdraw_balance = new Button
            {
                Text = "Withdraw Balance",
                Location = new Point(85, 220),
                AutoSize = true
            };
            Controls.Add(withdraw_balance);

            withdraw_balance.Click += (sender, e) =>
            {
                Take_Blance takeBalanceWindow = new(email_Text.Text);
                takeBalanceWindow.ShowDialog();
            };

            Button Exchange_Balance = new Button
            {
                Text = "Exchange Balance",
                Location = new Point(85, 260),
                AutoSize = true
            };
            Exchange_Balance.Click += (sender, e) =>
            {
                Exchange_Balance exchangeBalanceWindow = new Exchange_Balance(email_Text.Text);
                exchangeBalanceWindow.ShowDialog();
            };
            Controls.Add(Exchange_Balance);

        }

        class Add_Blance : Form
        {
            public Add_Blance(string userEmail)
            {
                Text = "Add Balance";
                Height = 200;
                Width = 300;

                Label Title = new Label
                {
                    Text = "Add Balance to your account",
                    Location = new Point(75, 10),
                    AutoSize = true
                };
                Controls.Add(Title);

                Label Balance_label = new Label
                {
                    Text = "Balance:",
                    Location = new Point(10, 50),
                    AutoSize = true
                };
                Controls.Add(Balance_label);

                TextBox Balance_textbox = new TextBox
                {
                    Location = new Point(80, 50),
                    Size = new Size(150, 20)
                };
                Controls.Add(Balance_textbox);

                Button submit_button = new Button
                {
                    Text = "Add",
                    Location = new Point(110, 80),
                    AutoSize = true
                };
                Controls.Add(submit_button);

                submit_button.Click += (sender, e) =>
                {

                    if (decimal.TryParse(Balance_textbox.Text, out decimal balance) && balance > 0)
                    {
                        Database_Connection db = new Database_Connection();
                        if (db.Status.StartsWith("Connected"))
                        {

                            Add_Balance(db, userEmail, balance);
                            SendMail(userEmail, balance);

                        }
                        else
                        {
                            MessageBox.Show(db.Status, "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid positive balance.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                Button Cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(110, 120),
                    AutoSize = true
                };
                Cancel.Click += (sender, e) => this.Close();
                Controls.Add(Cancel);

            }


            void Add_Balance(Database_Connection dbConn, string email, decimal balance)
            {

                string query = "UPDATE user_informations SET Balance = Balance + @Balance WHERE email = @email";
                using (MySqlCommand cmd = new MySqlCommand(query, dbConn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@Balance", balance);
                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Database_Connection db = new Database_Connection();
                            MessageBox.Show("Balance added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            add_balance_history(db, balance, email);

                            this.Close(); // Close the form after successful addition



                        }
                        else
                        {
                            MessageBox.Show("No account found with the provided email. (Update failed)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }

            static void SendMail(string user_email, decimal Balance)
            {
                try
                {
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                        message.To.Add(user_email);
                        message.Subject = "Balance Added";
                        message.Body = $"Hello! A balance: {Balance} was Added to your account";
                        message.IsBodyHtml = false;

                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                            smtp.EnableSsl = true;
                            smtp.Send(message);
                        }
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            static void add_balance_history(Database_Connection dbconn, decimal balance_operated, string email)
            {
                double remaining_balance = 0;

                string query_getBalance = "Select Balance from user_informations where email=@email";

                using (MySqlCommand cmd = new MySqlCommand(query_getBalance, dbconn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);

                    try
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // move to the first row
                            {
                                remaining_balance = reader.GetDouble("Balance");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                string operation = "Adding Balance";

                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string email_databse_histroy = email.Substring(0, email.Length - "@gmail.com".Length);

                string query = $@"
                    INSERT INTO {email_databse_histroy}_history_information 
                        (OPERATION, DATE_TIME , Balance_operated, Balance_remained) 
                    VALUES 
                        ('{operation}', '{date}', {balance_operated}, {remaining_balance});";


                using (MySqlCommand cmd = new MySqlCommand(query, dbconn.GetConnection()))
                {
                    try
                    {

                        cmd.Parameters.AddWithValue("@operation", operation);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@balance_operated", balance_operated);
                        cmd.Parameters.AddWithValue("@balance_remained", remaining_balance);

                        cmd.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        class Take_Blance : Form
        {
            public Take_Blance(string user_email)
            {
                Text = "Take Balance";
                Height = 200;
                Width = 300;

                Label Title = new Label
                {
                    Text = "Take Balance from your account",
                    Location = new Point(75, 10),
                    AutoSize = true
                };
                Controls.Add(Title);

                Label Balance_label = new Label
                {
                    Text = "Balance:",
                    Location = new Point(10, 50),
                    AutoSize = true
                };
                Controls.Add(Balance_label);

                TextBox Balance_textbox = new TextBox
                {
                    Location = new Point(80, 50),
                    Size = new Size(150, 20)
                };
                Controls.Add(Balance_textbox);

                Button submit_button = new Button
                {
                    Text = "Add",
                    Location = new Point(110, 80),
                    AutoSize = true
                };
                Controls.Add(submit_button);

                submit_button.Click += (sender, e) =>
                {
                    if (decimal.TryParse(Balance_textbox.Text, out decimal balance) && balance > 0)
                    {
                        Database_Connection db = new Database_Connection();
                        if (db.Status.StartsWith("Connected"))
                        {
                            withdraw_balance(db, user_email, balance);
                            SendMail(user_email, balance);
                        }
                        else
                        {
                            MessageBox.Show(db.Status, "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid positive balance.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                Button Cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(110, 120),
                    AutoSize = true
                };
                Cancel.Click += (sender, e) => this.Close();
                Controls.Add(Cancel);
            }

            static void withdraw_balance(Database_Connection dbConn, string email, decimal balance)
            {

                decimal Balance_inaccount = 0;

                string query_getBalance = "SELECT Balance FROM user_informations WHERE email = @email";
                using (var cmd = new MySqlCommand(query_getBalance, dbConn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull("Balance"))
                        {
                            Balance_inaccount = reader.GetDecimal("Balance");
                        }
                    }
                }

                if (balance <= Balance_inaccount)
                {

                    string query = "UPDATE user_informations SET Balance = Balance - @Balance WHERE email = @email";
                    using (MySqlCommand cmd = new MySqlCommand(query, dbConn.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@Balance", balance);
                        try
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Balance withdraw successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                withdraw_balance_history(dbConn, balance, email);
                            }
                            else
                            {
                                MessageBox.Show("No account found with the provided email. (Update failed)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error withdraw balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Balance not Suffiecent", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


            }

            static void SendMail(string user_email, decimal Balance)
            {
                try
                {
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                        message.To.Add(user_email);
                        message.Subject = "Balance Withdrawed";
                        message.Body = $"Hello! A balance: {Balance} was withdraw from your account";
                        message.IsBodyHtml = false;

                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                            smtp.EnableSsl = true;
                            smtp.Send(message);
                        }
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

            static void withdraw_balance_history(Database_Connection dbconn, decimal balance_operated, string email)
            {
                double remaining_balance = 0;

                string query_getBalance = "Select Balance from user_informations where email=@email";

                using (MySqlCommand cmd = new MySqlCommand(query_getBalance, dbconn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);

                    try
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // move to the first row
                            {
                                remaining_balance = reader.GetDouble("Balance");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                string operation = "withdraw Balance";
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string email_databse_histroy = email.Substring(0, email.Length - "@gmail.com".Length);

                string query = $@"
                    INSERT INTO {email_databse_histroy}_history_information 
                        (OPERATION, DATE_TIME , Balance_operated, Balance_remained) 
                    VALUES 
                        ('{operation}', '{date}', {balance_operated}, {remaining_balance});";




                using (MySqlCommand cmd = new MySqlCommand(query, dbconn.GetConnection()))
                {
                    try
                    {

                        cmd.Parameters.AddWithValue("@operation", operation);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@balance_operated", balance_operated);
                        cmd.Parameters.AddWithValue("@balance_remained", remaining_balance);

                        cmd.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }


            }


        }

        class Exchange_Balance : Form
        {
            public Exchange_Balance(string email)
            {
                Text = "Exchange Balance";
                Height = 220;
                Width = 300;

                Label Title = new Label
                {
                    Text = "Exchange Balance",
                    Location = new Point(100, 10),
                    AutoSize = true
                };
                Controls.Add(Title);

                Label Balance_label = new Label
                {
                    Text = "Balance:",
                    Location = new Point(10, 50)
                };
                Controls.Add(Balance_label);

                TextBox Balance_textbox = new TextBox
                {
                    Location = new Point(120, 50),
                    Size = new Size(150, 20)
                };
                Controls.Add(Balance_textbox);

                Label Email_to_exchange = new Label
                {
                    Text = "Email to exchange:",
                    Location = new Point(10, 80),
                    AutoSize = true

                };
                Controls.Add(Email_to_exchange);

                TextBox Email_textbox = new TextBox
                {
                    Location = new Point(120, 80),
                    Size = new Size(150, 20)
                };
                Controls.Add(Email_textbox);

                Button submit_button = new Button
                {
                    Text = "Exchange",
                    Location = new Point(140, 110),
                    AutoSize = true
                };

                submit_button.Click += (sender, e) =>
                {
                    if (decimal.TryParse(Balance_textbox.Text, out decimal balance) && balance > 0 && !string.IsNullOrEmpty(Email_textbox.Text))
                    {
                        Database_Connection db = new Database_Connection();
                        if (db.Status.StartsWith("Connected"))
                        {
                            Exchange_Balance_user(db, email, balance, Email_textbox.Text);
                            SendMail(email, balance, Email_textbox.Text);
                            exchange_balance_history(db, balance, email, Email_textbox.Text);

                        }
                        else
                        {
                            MessageBox.Show(db.Status, "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid positive balance and exchange email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                Controls.Add(submit_button);

                Button Cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(140, 140),
                    AutoSize = true
                };
                Cancel.Click += (sender, e) => this.Close();
                Controls.Add(Cancel);
            }

            static void Exchange_Balance_user(Database_Connection dbconn, string email, decimal balance, string exchangeEmail)
            {
                try
                {

                    decimal Balance_inaccount = 0;

                    string query_getBalance = "SELECT Balance FROM user_informations WHERE email = @email";
                    using (var cmd = new MySqlCommand(query_getBalance, dbconn.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read() && !reader.IsDBNull("Balance"))
                            {
                                Balance_inaccount = reader.GetDecimal("Balance");
                            }
                        }
                    }


                    string checkEmailQuery = "SELECT COUNT(*) FROM user_informations WHERE email = @exchangeEmail";
                    using (var cmd = new MySqlCommand(checkEmailQuery, dbconn.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@exchangeEmail", exchangeEmail);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("Exchange email does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    if (balance <= Balance_inaccount && balance > 0)
                    {
                        string updateSenderQuery = "UPDATE user_informations SET Balance = Balance - @Balance WHERE email = @email";
                        using (MySqlCommand cmd = new MySqlCommand(updateSenderQuery, dbconn.GetConnection()))
                        {
                            cmd.Parameters.AddWithValue("@email", email);
                            cmd.Parameters.AddWithValue("@Balance", balance);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Balance not Suffiecent", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string updateReceiverQuery = "UPDATE user_informations SET Balance = Balance + @Balance WHERE email = @exchangeEmail";
                    using (MySqlCommand cmd = new MySqlCommand(updateReceiverQuery, dbconn.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@exchangeEmail", exchangeEmail);
                        cmd.Parameters.AddWithValue("@Balance", balance);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Balance exchanged successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during balance exchange: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }
            static void exchange_balance_history(Database_Connection dbconn, decimal balance_operated, string email, string recipient_email)
            {
                try
                {
                    double remaining_balance = 0;

                    // Safer way to get table name
                    string email_database_history = email.Split('@')[0] + "_history_information";

                    // Validate table name to avoid SQL injection
                    if (!System.Text.RegularExpressions.Regex.IsMatch(email_database_history, @"^[a-zA-Z0-9_]+$"))
                    {
                        MessageBox.Show("Invalid email format for history table.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }



                    // 1. Get balance
                    string query_getBalance = "SELECT Balance FROM user_informations WHERE email=@email";

                    using (var cmd = new MySqlCommand(query_getBalance, dbconn.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@email", email);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read() && !reader.IsDBNull("Balance"))
                            {
                                remaining_balance = reader.GetDouble("Balance");
                            }
                        }
                    }



                    string query_insert = $@"
                        INSERT INTO {email_database_history} 
                            (OPERATION, DATE_TIME, Balance_operated, Balance_remained) 
                        VALUES 
                            (@operation, @date, @balance_operated, @balance_remained);";

                    using (var insertCmd = new MySqlCommand(query_insert, dbconn.GetConnection()))
                    {
                        insertCmd.Parameters.AddWithValue("@operation", "Exchange Balance");
                        insertCmd.Parameters.AddWithValue("@date", DateTime.Now);
                        insertCmd.Parameters.AddWithValue("@balance_operated", balance_operated);
                        insertCmd.Parameters.AddWithValue("@balance_remained", remaining_balance);

                        insertCmd.ExecuteNonQuery();
                    }


                    email_exchangedto_history(dbconn, balance_operated, recipient_email);
                    SendMail_toExchangedAccount(recipient_email, email, balance_operated);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error logging exchange balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }

            static void email_exchangedto_history(Database_Connection dbconn, decimal balance, string email)
            {

                double remaining_balance = 0;

                string email_tableName = email.Split('@')[0] + "_history_information";

                string query_insert = $@"
                        INSERT INTO {email_tableName}
                        (OPERATION, DATE_TIME, Balance_operated, Balance_remained) 
                        VALUES (@operation, @date, @balance_operated, @balance_remained);";

                string query_getBalance = "SELECT Balance FROM user_informations WHERE email=@email";

                using (MySqlCommand cmd = new MySqlCommand(query_getBalance, dbconn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);

                    try
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                remaining_balance = reader.GetDouble("Balance");
                            }
                        }

                        using (var command = new MySqlCommand(query_insert, dbconn.GetConnection()))
                        {

                            command.Parameters.AddWithValue("@operation", "Exchange Balance to You");
                            command.Parameters.AddWithValue("@date", DateTime.Now);
                            command.Parameters.AddWithValue("@balance_operated", balance);
                            command.Parameters.AddWithValue("@balance_remained", remaining_balance);

                            command.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            static void SendMail_toExchangedAccount(string recipeint_email, string sender_email, decimal balance)
            {
                try
                {
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                        message.To.Add(recipeint_email);
                        message.Subject = "Balance Exchanged";
                        message.Body = $"Hello! A balance: {balance} was exchanged to your account from {sender_email} account ";
                        message.IsBodyHtml = false;

                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                            smtp.EnableSsl = true;
                            smtp.Send(message);
                        }
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            static void SendMail(string user_email, decimal Balance, string recipeint_email)
            {
                try
                {
                    using (MailMessage message = new MailMessage())
                    {
                        message.From = new MailAddress("alikhalifi113@gmail.com", "khalifa Bank");
                        message.To.Add(user_email);
                        message.Subject = "Balance Exchanged";
                        message.Body = $"Hello! A balance: {Balance} was exchanged from your account to {recipeint_email} account ";
                        message.IsBodyHtml = false;

                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.Credentials = new NetworkCredential("alikhalifi113@gmail.com", "mbsu bzzr vrih ggxv");
                            smtp.EnableSsl = true;
                            smtp.Send(message);
                        }
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        public void Get_User_Data(Label name_Text, Label email_Text, Label password_Text, Label Balance_Text, string email)
        {
            Database_Connection db = new Database_Connection();


            string query = "SELECT name, email, password, Balance FROM user_informations WHERE email = @email";

            using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
            {
                try
                {

                    cmd.Parameters.AddWithValue("@email", email);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            name_Text.Text = reader["name"].ToString();
                            email_Text.Text = reader["email"].ToString();
                            password_Text.Text = reader["password"].ToString();
                            Balance_Text.Text = reader["Balance"].ToString();

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error retrieving user data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }
        }

    }
}