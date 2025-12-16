using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace AirlineTicketsApp
{
    public partial class MainForm : Form
    {
        private List<PassengerInfo> passengers = new List<PassengerInfo>();

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Авиабилеты - Информация о пассажирах";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl1.TabPages[0].BackColor = Color.LightGray;
            tabControl1.TabPages[1].BackColor = Color.LightGray;
            tabControl1.TabPages[2].BackColor = Color.White;

            btnLoadTxt.BackColor = Color.SteelBlue;
            btnLoadTxt.ForeColor = Color.White;
            btnLoadTxt.Font = new Font("Arial", 10, FontStyle.Bold);

            btnLoadJson.BackColor = Color.DarkGreen;
            btnLoadJson.ForeColor = Color.White;
            btnLoadJson.Font = new Font("Arial", 10, FontStyle.Bold);

            btnClear.BackColor = Color.OrangeRed;
            btnClear.ForeColor = Color.White;
            btnClear.Font = new Font("Arial", 10);

            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;

            lblFilter.Font = new Font("Arial", 10);
            lblStats.Font = new Font("Arial", 10, FontStyle.Bold);

            txtExampleTxt.Font = new Font("Consolas", 9);
            txtExampleJson.Font = new Font("Consolas", 9);
            listBoxPassengers.Font = new Font("Arial", 10);
            txtDetails.Font = new Font("Arial", 9);
            comboFlights.Font = new Font("Arial", 10);

            txtExampleTxt.Text = "Алексей Иванов SU101 01-12-2025 Эконом\r\n" +
                   "Марина Петрова SU102 02-12-2025 Бизнес\r\n" +
                   "Дмитрий Смирнов SU103 03-12-2025 Люкс";

            txtExampleJson.Text = "[\r\n  {\r\n    \"PassengerName\": \"Алексей Иванов\",\r\n    \"FlightNumber\": \"SU101\",\r\n    \"DepartureTime\": \"01-12-2025\",\r\n    \"TicketClass\": \"Эконом\"\r\n  }\r\n]";

            btnLoadTxt.Click += BtnLoadTxt_Click;
            btnLoadJson.Click += BtnLoadJson_Click;
            btnClear.Click += BtnClear_Click;
            comboFlights.SelectedIndexChanged += ComboFlights_SelectedIndexChanged;
            listBoxPassengers.SelectedIndexChanged += ListBoxPassengers_SelectedIndexChanged;
        }

        private void BtnLoadTxt_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.Title = "Выберите TXT файл с данными о пассажирах";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ReadPassengersFromTxt(openFileDialog.FileName);
                        UpdateDisplayTab();
                        ShowMessage("Данные успешно загружены из TXT файла!", "Успех", MessageBoxIcon.Information);
                        lblTxtInfo.Text = $"Файл загружен: {Path.GetFileName(openFileDialog.FileName)}\nЗагружено записей: {passengers.Count}";
                    }
                    catch (Exception ex)
                    {
                        ShowMessage($"Ошибка при чтении TXT файла:\n{ex.Message}", "Ошибка", MessageBoxIcon.Error);
                        lblTxtInfo.Text = "Ошибка при загрузке файла";
                    }
                }
            }
        }

        private void BtnLoadJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                openFileDialog.Title = "Выберите JSON файл с данными о пассажирах";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ReadPassengersFromJson(openFileDialog.FileName);
                        UpdateDisplayTab();
                        ShowMessage("Данные успешно загружены из JSON файла!", "Успех", MessageBoxIcon.Information);
                        lblJsonInfo.Text = $"Файл загружен: {Path.GetFileName(openFileDialog.FileName)}\nЗагружено записей: {passengers.Count}";
                    }
                    catch (Exception ex)
                    {
                        ShowMessage($"Ошибка при чтении JSON файла:\n{ex.Message}", "Ошибка", MessageBoxIcon.Error);
                        lblJsonInfo.Text = "Ошибка при загрузке файла";
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить все данные?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                passengers.Clear();
                UpdateDisplayTab();
                lblTxtInfo.Text = "";
                lblJsonInfo.Text = "";
                ShowMessage("Все данные очищены", "Информация", MessageBoxIcon.Information);
            }
        }

        private void ComboFlights_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboFlights.SelectedItem != null)
            {
                if (comboFlights.SelectedItem.ToString() == "Все рейсы")
                {
                    listBoxPassengers.Items.Clear();
                    foreach (var passenger in passengers)
                    {
                        listBoxPassengers.Items.Add(passenger);
                    }
                }
                else
                {
                    var selectedFlight = comboFlights.SelectedItem.ToString();
                    listBoxPassengers.Items.Clear();
                    foreach (var passenger in passengers)
                    {
                        if (passenger.FlightNumber == selectedFlight)
                        {
                            listBoxPassengers.Items.Add(passenger);
                        }
                    }
                }

                UpdateStats();
            }
        }

        private void ListBoxPassengers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxPassengers.SelectedItem is PassengerInfo passenger)
            {
                var details = $"Пассажир: {passenger.PassengerName}\r\n" +
                             $"Номер рейса: {passenger.FlightNumber}\r\n" +
                             $"Время вылета: {passenger.DepartureTime}\r\n" +
                             $"Класс билета: {passenger.TicketClass}";
                txtDetails.Text = details;
            }
            else
            {
                txtDetails.Text = "";
            }
        }

        private void ReadPassengersFromTxt(string filePath)
        {
            List<PassengerInfo> newPassengers = new List<PassengerInfo>();

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var parts = line.Split(' ');
                    if (parts.Length >= 4)
                    {
                        var passenger = new PassengerInfo
                        {
                            PassengerName = parts[0],
                            FlightNumber = parts[1],
                            DepartureTime = parts[2],
                            TicketClass = parts[3]
                        };
                        newPassengers.Add(passenger);
                    }
                }
            }

            passengers.AddRange(newPassengers);
        }

        private void ReadPassengersFromJson(string filePath)
        {
            var jsonString = File.ReadAllText(filePath);
            var newPassengers = JsonSerializer.Deserialize<List<PassengerInfo>>(jsonString);

            if (newPassengers != null)
            {
                passengers.AddRange(newPassengers);
            }
        }

        private void UpdateDisplayTab()
        {
            UpdateStats();

            listBoxPassengers.Items.Clear();
            foreach (var passenger in passengers)
            {
                listBoxPassengers.Items.Add(passenger);
            }

            comboFlights.Items.Clear();
            comboFlights.Items.Add("Все рейсы");

            var flights = GetUniqueFlights();
            foreach (var flight in flights)
            {
                comboFlights.Items.Add(flight);
            }

            if (comboFlights.Items.Count > 0)
            {
                comboFlights.SelectedIndex = 0;
            }
        }

        private void UpdateStats()
        {
            lblStats.Text = $"Всего пассажиров: {passengers.Count} | Уникальных рейсов: {GetUniqueFlightsCount()} | Отображено: {listBoxPassengers.Items.Count}";
        }

        private List<string> GetUniqueFlights()
        {
            var flights = new List<string>();
            foreach (var passenger in passengers)
            {
                if (!flights.Contains(passenger.FlightNumber))
                {
                    flights.Add(passenger.FlightNumber);
                }
            }
            flights.Sort();
            return flights;
        }

        private int GetUniqueFlightsCount()
        {
            return GetUniqueFlights().Count;
        }

        private void ShowMessage(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
    }
}