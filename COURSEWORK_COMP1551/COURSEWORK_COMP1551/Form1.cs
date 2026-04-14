using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace COURSEWORK_COMP1551
{
    public partial class Form1 : Form
    {
        // Data Structure to store all persons
        private List<Person> people = new List<Person>();

        public Form1()
        {
            InitializeComponent();
            SetupMenu();
            // Initialize combo box to default "Teacher" index 0
            cmbRole.SelectedIndex = 0;
        }

        // Method to setup the menu strip dynamically
        private void SetupMenu()
        {
            var menuStrip = new MenuStrip();
            var menuFile = new ToolStripMenuItem("Operations");

            var menuAdd = new ToolStripMenuItem("Add", null, btnAdd_Click);
            var menuEdit = new ToolStripMenuItem("Edit", null, btnEdit_Click);
            var menuDelete = new ToolStripMenuItem("Delete", null, btnDelete_Click);
            var menuViewAll = new ToolStripMenuItem("View All", null, btnViewAll_Click);
            var menuViewRole = new ToolStripMenuItem("View by Role", null, btnViewRole_Click);

            menuFile.DropDownItems.Add(menuAdd);
            menuFile.DropDownItems.Add(menuEdit);
            menuFile.DropDownItems.Add(menuDelete);
            menuFile.DropDownItems.Add(new ToolStripSeparator());
            menuFile.DropDownItems.Add(menuViewAll);
            menuFile.DropDownItems.Add(menuViewRole);

            menuStrip.Items.Add(menuFile);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        // Method to adjust input fields depending on which Role is selected
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the currently selected role from UI combobox
            string role = cmbRole.SelectedItem.ToString();

            // Adjust visibility and labels for Teacher
            if (role == "Teacher")
            {
                lblSpecific1.Text = "Salary:";
                txtSpecific1.Visible = true;
                lblSpecific2.Text = "Subject 1:";
                lblSpecific2.Visible = true;
                txtSpecific2.Visible = true;
                lblSpecific3.Text = "Subject 2:";
                lblSpecific3.Visible = true;
                txtSpecific3.Visible = true;
            }
            // Adjust visibility and labels for Admin
            else if (role == "Admin")
            {
                lblSpecific1.Text = "Salary:";
                txtSpecific1.Visible = true;
                lblSpecific2.Text = "Type (Full/Part):";
                lblSpecific2.Visible = true;
                txtSpecific2.Visible = true;
                lblSpecific3.Text = "Working Hours:";
                lblSpecific3.Visible = true;
                txtSpecific3.Visible = true;
            }
            // Adjust visibility and labels for Student
            else if (role == "Student")
            {
                lblSpecific1.Text = "Subject 1:";
                txtSpecific1.Visible = true;
                lblSpecific2.Text = "Subject 2:";
                lblSpecific2.Visible = true;
                txtSpecific2.Visible = true;
                lblSpecific3.Text = "Subject 3:";
                lblSpecific3.Visible = true;
                txtSpecific3.Visible = true;
            }
        }

        // Click event to Add a new Person
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve basic details from the textboxes
                string name = txtName.Text;
                string phone = txtPhone.Text;
                string email = txtEmail.Text;
                string role = cmbRole.SelectedItem.ToString();

                // Basic validation: Check if required field Name is not empty or whitespace
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Stop execution if validation fails
                }

                // Logic to handle specific Teacher attributes
                if (role == "Teacher")
                {
                    // Validation using decimal.TryParse for salary to prevent application crashes on bad input
                    if (!decimal.TryParse(txtSpecific1.Text, out decimal salary))
                    {
                        MessageBox.Show("Salary must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string subject1 = txtSpecific2.Text;
                    string subject2 = txtSpecific3.Text;

                    // Instantiate Teacher object and add to the List data structure
                    people.Add(new Teacher(name, phone, email, salary, subject1, subject2));
                }
                // Logic to handle specific Admin attributes
                else if (role == "Admin")
                {
                    if (!decimal.TryParse(txtSpecific1.Text, out decimal salary))
                    {
                        MessageBox.Show("Salary must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string type = txtSpecific2.Text;
                    // Validation using int.TryParse for working hours to avoid exceptions
                    if (!int.TryParse(txtSpecific3.Text, out int hours))
                    {
                        MessageBox.Show("Working hours must be a valid integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    // Instantiate Admin object and add it to the list
                    people.Add(new Admin(name, phone, email, salary, type, hours));
                }
                // Logic to handle specific Student attributes
                else if (role == "Student")
                {
                    string subj1 = txtSpecific1.Text;
                    string subj2 = txtSpecific2.Text;
                    string subj3 = txtSpecific3.Text;
                    // Instantiate Student object and add it to the list
                    people.Add(new Student(name, phone, email, subj1, subj2, subj3));
                }

                // After successful addition, clear the UI textboxes
                ClearInputs();

                // Refresh the display list to show the newly added person
                RefreshList(people);
            }
            catch (Exception ex)
            {
                // Catch any unexpected exceptions and notify user
                MessageBox.Show("Error adding person: " + ex.Message);
            }
        }

        // Click event to update existing person in the list
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Check if user has actually selected a record to edit
            if (lstPersons.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a person from the list to edit.");
                return;
            }

            // Extract Name from ListBox to locate person in our main data structure 
            string selectedString = lstPersons.SelectedItem.ToString();
            if (selectedString.StartsWith("---")) return;

            string namePart = selectedString.Split(',')[0].Replace("Name: ", "").Trim();
            Person selectedPerson = people.FirstOrDefault(x => x.Name == namePart);

            if (selectedPerson == null)
            {
                MessageBox.Show("Could not locate person to edit.");
                return;
            }

            // Update common Person attributes based on textbox content
            selectedPerson.Name = txtName.Text;
            selectedPerson.Telephone = txtPhone.Text;
            selectedPerson.Email = txtEmail.Text;

            // Check if object is Teacher using pattern matching and update specific properties
            if (selectedPerson is Teacher teacher)
            {
                // Use TryParse for safer numeric updates
                if (decimal.TryParse(txtSpecific1.Text, out decimal salary)) teacher.Salary = salary;
                teacher.Subject1 = txtSpecific2.Text;
                teacher.Subject2 = txtSpecific3.Text;
            }
            // Check if object is Admin
            else if (selectedPerson is Admin admin)
            {
                if (decimal.TryParse(txtSpecific1.Text, out decimal salary)) admin.Salary = salary;
                admin.EmploymentType = txtSpecific2.Text;
                if (int.TryParse(txtSpecific3.Text, out int hours)) admin.WorkingHours = hours;
            }
            // Check if object is Student
            else if (selectedPerson is Student student)
            {
                student.Subject1 = txtSpecific1.Text;
                student.Subject2 = txtSpecific2.Text;
                student.Subject3 = txtSpecific3.Text;
            }

            // Refresh UI to display new list
            RefreshList(people);
            // Clear inputs for neatness
            ClearInputs();
        }

        // Click event to remove a Person from the data structure
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Validate that user indeed selected an item to delete
            if (lstPersons.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a person from the list to delete.");
                return;
            }

            string selectedString = lstPersons.SelectedItem.ToString();
            if (selectedString.StartsWith("---")) return;

            string namePart = selectedString.Split(',')[0].Replace("Name: ", "").Trim();
            Person selectedPerson = people.FirstOrDefault(x => x.Name == namePart);

            if (selectedPerson != null)
            {
                // Remove the actual object reference from the List collection
                people.Remove(selectedPerson);
            }

            // Reload ListBox 
            RefreshList(people);
            // Delete operation is done, start fresh input UI
            ClearInputs();
        }

        // Click event to display all items without filter
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            // Pass the entire List<Person> without filtering
            RefreshList(people);
        }

        // Click event to show list filtered based on Combobox role choice
        private void btnViewRole_Click(object sender, EventArgs e)
        {
            // Get currently displayed role
            string role = cmbRole.SelectedItem.ToString();

            // Use LINQ to query instances having the matching Role property
            var filtered = people.Where(p => p.Role == role).ToList();

            // Reload UI with merely the filtered elements
            RefreshList(filtered);
        }

        // Triggered whenever the user highlights a row in the ListBox
        private void lstPersons_SelectedIndexChanged(object sender, EventArgs e)
        {
            // If the item exists / something was genuinely clicked
            if (lstPersons.SelectedIndex != -1)
            {
                // Retrieve the raw text shown in the ListBox
                string selectedString = lstPersons.SelectedItem.ToString();

                // Check if the user selected the separator line
                if (selectedString.StartsWith("---"))
                {
                    lstPersons.ClearSelected();
                    return;
                }

                // As the output is in 'Name: value, ...' format, parse string to just extract the name itself
                string namePart = selectedString.Split(',')[0].Replace("Name: ", "").Trim();

                // Retrieve the correct person object from List using the extracted name 
                Person p = people.FirstOrDefault(x => x.Name == namePart);

                // Fill the textboxes with the corresponding entity values
                if (p != null)
                {
                    txtName.Text = p.Name;
                    txtPhone.Text = p.Telephone;
                    txtEmail.Text = p.Email;

                    // Automatically changes selected combo box which controls specific variable UI display 
                    cmbRole.SelectedItem = p.Role;

                    // Depending on instantiated subtype, fill specific textboxes 
                    if (p is Teacher teacher)
                    {
                        txtSpecific1.Text = teacher.Salary.ToString();
                        txtSpecific2.Text = teacher.Subject1;
                        txtSpecific3.Text = teacher.Subject2;
                    }
                    else if (p is Admin admin)
                    {
                        txtSpecific1.Text = admin.Salary.ToString();
                        txtSpecific2.Text = admin.EmploymentType;
                        txtSpecific3.Text = admin.WorkingHours.ToString();
                    }
                    else if (p is Student student)
                    {
                        txtSpecific1.Text = student.Subject1;
                        txtSpecific2.Text = student.Subject2;
                        txtSpecific3.Text = student.Subject3;
                    }
                }
            }
        }

        // Generic function to wipe all Text box values cleanly
        private void ClearInputs()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSpecific1.Clear();
            txtSpecific2.Clear();
            txtSpecific3.Clear();
            // Deselect any highlighted ListBox list item 
            lstPersons.ClearSelected();
        }

        // Displays items via polymorphic abstract DisplayDetails call  
        private void RefreshList(List<Person> listToDisplay)
        {
            // Remove previous strings first
            lstPersons.Items.Clear();

            int maxWidth = 0;

            // Loop through each element in parameter list
            using (System.Drawing.Graphics g = lstPersons.CreateGraphics())
            {
                foreach (var p in listToDisplay)
                {
                    
                    string details = p.DisplayDetails();
                    lstPersons.Items.Add(details);

                    int width = (int)g.MeasureString(details, lstPersons.Font).Width;
                    if (width > maxWidth)
                    {
                        maxWidth = width;
                    }

                    string separator = "---------------------------------------------------------------";
                    lstPersons.Items.Add(separator);

                    int sepWidth = (int)g.MeasureString(separator, lstPersons.Font).Width;
                    if (sepWidth > maxWidth)
                    {
                        maxWidth = sepWidth;
                    }
                }
            }

            // Update HorizontalExtent to allow scrolling for long text
            lstPersons.HorizontalExtent = maxWidth + 20;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    

    // Abstract Base Class: Person using Encapsulation
    public abstract class Person
    {
        private string name;
        private string telephone;
        private string email;
        private string role;

        public string Name { get => name; set => name = value; }
        public string Telephone { get => telephone; set => telephone = value; }
        public string Email { get => email; set => email = value; }
        public string Role { get => role; set => role = value; }

        public Person(string name, string telephone, string email, string role)
        {
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        public abstract string DisplayDetails();
    }

    public class Teacher : Person
    {
        private decimal salary;
        private string subject1;
        private string subject2;

        public decimal Salary { get => salary; set => salary = value; }
        public string Subject1 { get => subject1; set => subject1 = value; }
        public string Subject2 { get => subject2; set => subject2 = value; }

        public Teacher(string name, string telephone, string email, decimal salary, string subject1, string subject2) 
            : base(name, telephone, email, "Teacher")
        {
            Salary = salary;
            Subject1 = subject1;
            Subject2 = subject2;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Phone: {Telephone}, Email: {Email}, Role: {Role}, Salary: {Salary}, Subjects: {Subject1}, {Subject2}";
        }
    }

    public class Admin : Person
    {
        private decimal salary;
        private string employmentType;
        private int workingHours;

        public decimal Salary { get => salary; set => salary = value; }
        public string EmploymentType { get => employmentType; set => employmentType = value; }
        public int WorkingHours { get => workingHours; set => workingHours = value; }

        public Admin(string name, string telephone, string email, decimal salary, string employmentType, int workingHours) 
            : base(name, telephone, email, "Admin")
        {
            Salary = salary;
            EmploymentType = employmentType;
            WorkingHours = workingHours;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Phone: {Telephone}, Email: {Email}, Role: {Role}, Salary: {Salary}, Type: {EmploymentType}, Hours: {WorkingHours}";
        }
    }

    public class Student : Person
    {
        private string subject1;
        private string subject2;
        private string subject3;

        public string Subject1 { get => subject1; set => subject1 = value; }
        public string Subject2 { get => subject2; set => subject2 = value; }
        public string Subject3 { get => subject3; set => subject3 = value; }

        public Student(string name, string telephone, string email, string subject1, string subject2, string subject3) 
            : base(name, telephone, email, "Student")
        {
            Subject1 = subject1;
            Subject2 = subject2;
            Subject3 = subject3;
        }

        public override string DisplayDetails()
        {
            return $"Name: {Name}, Phone: {Telephone}, Email: {Email}, Role: {Role}, Subjects: {Subject1}, {Subject2}, {Subject3}";
        }
    }
}
