using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace TaskMaker
{
    public partial class Form1 : Form
    {
        List<TaskItem> tasks = new List<TaskItem>();

        string filePath = "tasks.json";

        public Form1()
        {
            InitializeComponent();

            dtDeadline.Format = DateTimePickerFormat.Custom;
            dtDeadline.CustomFormat = "dd/MM/yyyy hh:mm tt";

            LoadTasks();
        }

        // ADD TASK
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Enter task title");
                return;
            }

            if (cmbPriority.Text == "")
            {
                MessageBox.Show("Select priority");
                return;
            }

            TaskItem t = new TaskItem();

            t.Title = txtTitle.Text;
            t.Category = txtCategory.Text;
            t.Priority = cmbPriority.Text;
            t.Deadline = dtDeadline.Value;
            t.Status = "Pending";

            if (t.Deadline < DateTime.Now)
            {
                t.Status = "Overdue";
            }

            tasks.Add(t);

            RefreshListView();

            SaveTasks();

            ClearFields();

            MessageBox.Show("Task added successfully");
        }

        // EDIT TASK
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a task");
                return;
            }

            int index = listViewTasks.SelectedItems[0].Index;

            tasks[index].Title = txtTitle.Text;
            tasks[index].Category = txtCategory.Text;
            tasks[index].Priority = cmbPriority.Text;
            tasks[index].Deadline = dtDeadline.Value;

            if (tasks[index].Deadline < DateTime.Now)
            {
                tasks[index].Status = "Overdue";
            }
            else
            {
                tasks[index].Status = "Pending";
            }

            RefreshListView();

            SaveTasks();

            ClearFields();

            MessageBox.Show("Task updated successfully");
        }

        // DELETE TASK
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a task");
                return;
            }

            int index = listViewTasks.SelectedItems[0].Index;

            tasks.RemoveAt(index);

            RefreshListView();

            SaveTasks();

            ClearFields();

            MessageBox.Show("Task deleted successfully");
        }

        // SELECT TASK
        private void listViewTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedItems.Count == 0)
            {
                return;
            }

            int index = listViewTasks.SelectedItems[0].Index;

            txtTitle.Text = tasks[index].Title;
            txtCategory.Text = tasks[index].Category;
            cmbPriority.Text = tasks[index].Priority;
            dtDeadline.Value = tasks[index].Deadline;
        }

        // REFRESH LISTVIEW
        private void RefreshListView()
        {
            listViewTasks.Items.Clear();

            foreach (var t in tasks)
            {
                if (t.Deadline < DateTime.Now)
                {
                    t.Status = "Overdue";
                }

                ListViewItem item = new ListViewItem(t.Title);

                item.SubItems.Add(t.Category);
                item.SubItems.Add(t.Priority);
                item.SubItems.Add(t.Deadline.ToString("dd/MM/yyyy hh:mm tt"));
                item.SubItems.Add(t.Status);

                // Color overdue tasks
                if (t.Status == "Overdue")
                {
                    item.BackColor = System.Drawing.Color.LightCoral;
                }

                // Color high priority tasks
                if (t.Priority == "High")
                {
                    item.ForeColor = System.Drawing.Color.Red;
                }

                listViewTasks.Items.Add(item);
            }
        }

        // SAVE TASKS
        private void SaveTasks()
        {
            string json = JsonConvert.SerializeObject(tasks);

            File.WriteAllText(filePath, json);
        }

        // LOAD TASKS
        private void LoadTasks()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);

                tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json);

                RefreshListView();
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            txtTitle.Clear();
            txtCategory.Clear();
            cmbPriority.SelectedIndex = -1;
        }

        // PRIORITY EVENT
        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // REMINDER TIMER
        private void timerReminder_Tick(object sender, EventArgs e)
        {
            foreach (var t in tasks)
            {
                if (t.Status == "Pending")
                {
                    TimeSpan remaining = t.Deadline - DateTime.Now;

                    if (remaining.TotalMinutes <= 60 &&
                        remaining.TotalMinutes > 0)
                    {
                        MessageBox.Show(
                            "Reminder: " + t.Title +
                            " is due within 1 hour!"
                        );
                    }
                }
            }
        }
    }
}