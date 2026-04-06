using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeBonusApp
{
    public class MainForm : Form
    {
        private List<Employee> _employees = new List<Employee>();

        private TextBox _txtEmpId;
        private TextBox _txtFirstName;
        private TextBox _txtLastName;
        private ComboBox _cmbEmpType;
        private TextBox _txtWage;
        private Button _btnAdd;
        
        private DataGridView _dgvEmployees;
        private Label _lblSummary;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ระบบคำนวนรายได้พิเศษพนักงาน";
            this.Size = new Size(800, 600);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.StartPosition = FormStartPosition.CenterScreen;

            var panelTop = new Panel { Dock = DockStyle.Top, Height = 250, Padding = new Padding(10) };
            
            int yPos = 20;
            int labelWidth = 150;
            int inputWidth = 250;
            
            // Employee ID
            panelTop.Controls.Add(new Label { Text = "รหัสพนักงาน:", Left = 20, Top = yPos, Width = labelWidth });
            _txtEmpId = new TextBox { Left = 20 + labelWidth, Top = yPos, Width = inputWidth };
            panelTop.Controls.Add(_txtEmpId);
            yPos += 35;

            // First Name
            panelTop.Controls.Add(new Label { Text = "ชื่อ:", Left = 20, Top = yPos, Width = labelWidth });
            _txtFirstName = new TextBox { Left = 20 + labelWidth, Top = yPos, Width = inputWidth };
            panelTop.Controls.Add(_txtFirstName);
            yPos += 35;

            // Last Name
            panelTop.Controls.Add(new Label { Text = "นามสกุล:", Left = 20, Top = yPos, Width = labelWidth });
            _txtLastName = new TextBox { Left = 20 + labelWidth, Top = yPos, Width = inputWidth };
            panelTop.Controls.Add(_txtLastName);
            yPos += 35;

            // Employee Type
            panelTop.Controls.Add(new Label { Text = "ประเภทการจ้างงาน:", Left = 20, Top = yPos, Width = labelWidth });
            _cmbEmpType = new ComboBox { Left = 20 + labelWidth, Top = yPos, Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbEmpType.Items.Add("พนักงานประจำ");
            _cmbEmpType.Items.Add("พนักงานพาร์ทไทม์");
            _cmbEmpType.SelectedIndex = 0;
            panelTop.Controls.Add(_cmbEmpType);
            yPos += 35;

            // Wage / Salary
            panelTop.Controls.Add(new Label { Text = "ค่าจ้าง/เงินเดือน:", Left = 20, Top = yPos, Width = labelWidth });
            _txtWage = new TextBox { Left = 20 + labelWidth, Top = yPos, Width = inputWidth };
            panelTop.Controls.Add(_txtWage);
            yPos += 35;

            // Add Button
            _btnAdd = new Button { Text = "บันทึกข้อมูล", Left = 20 + labelWidth, Top = yPos, Width = 150, Height = 30, BackColor = Color.LightSkyBlue };
            _btnAdd.Click += BtnAdd_Click;
            panelTop.Controls.Add(_btnAdd);

            this.Controls.Add(panelTop);

            // DataGridView for Summary
            _dgvEmployees = new DataGridView 
            { 
                Dock = DockStyle.Fill, 
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };

            // Setup columns
            _dgvEmployees.Columns.Add("EmpId", "รหัสพนักงาน");
            _dgvEmployees.Columns.Add("Name", "ชื่อ-สกุล");
            _dgvEmployees.Columns.Add("Type", "ประเภท");
            _dgvEmployees.Columns.Add("Wage", "เงินเดือน/ค่าจ้าง");
            _dgvEmployees.Columns.Add("Bonus", "รายได้พิเศษ");

            var panelMiddle = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            panelMiddle.Controls.Add(_dgvEmployees);
            panelMiddle.BringToFront();

            this.Controls.Add(panelMiddle);

            // Bottom Panel for Total Summary
            var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(10), BackColor = Color.WhiteSmoke };
            _lblSummary = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, Text = "รายได้พิเศษรวมทั้งหมด: 0.00 บาท" };
            panelBottom.Controls.Add(_lblSummary);
            
            this.Controls.Add(panelBottom);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtEmpId.Text) || 
                string.IsNullOrWhiteSpace(_txtFirstName.Text) || 
                string.IsNullOrWhiteSpace(_txtLastName.Text) || 
                string.IsNullOrWhiteSpace(_txtWage.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal wage;
            if (!decimal.TryParse(_txtWage.Text, out wage) || wage < 0)
            {
                MessageBox.Show("กรุณากรอกจำนวนเงินให้ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee emp;
            if (_cmbEmpType.SelectedIndex == 0) // พนักงานประจำ
            {
                emp = new FullTimeEmployee(_txtEmpId.Text.Trim(), _txtFirstName.Text.Trim(), _txtLastName.Text.Trim(), wage);
            }
            else // พนักงานพาร์ทไทม์
            {
                emp = new PartTimeEmployee(_txtEmpId.Text.Trim(), _txtFirstName.Text.Trim(), _txtLastName.Text.Trim(), wage);
            }

            _employees.Add(emp);
            UpdateDisplay();
            ClearForm();
        }

        private void UpdateDisplay()
        {
            _dgvEmployees.Rows.Clear();
            decimal totalBonus = 0;

            foreach (var emp in _employees)
            {
                decimal bonus = emp.CalculateBonus();
                totalBonus += bonus;

                _dgvEmployees.Rows.Add(
                    emp.EmpId,
                    string.Format("{0} {1}", emp.FirstName, emp.LastName),
                    emp.GetEmployeeType(),
                    emp.Wage.ToString("N2"),
                    bonus.ToString("N2")
                );
            }

            _lblSummary.Text = string.Format("รายได้พิเศษรวมทั้งหมด: {0} บาท", totalBonus.ToString("N2"));
        }

        private void ClearForm()
        {
            _txtEmpId.Clear();
            _txtFirstName.Clear();
            _txtLastName.Clear();
            _txtWage.Clear();
            _txtEmpId.Focus();
        }
    }
}
