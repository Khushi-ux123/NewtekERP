using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NewtekERP.Utils
{
    public static class ValidationHelper
    {
        public static bool IsNotEmpty(string value, string fieldName, out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"{fieldName} is required.";
                return false;
            }
            return true;
        }

        public static bool IsValidEmail(string email, out string errorMessage)
        {
            errorMessage = "";
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email is required.";
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                errorMessage = "Invalid email format.";
                return false;
            }
        }

        public static bool IsNumeric(string value, string fieldName, out string errorMessage)
        {
            errorMessage = "";
            if (!int.TryParse(value, out _))
            {
                errorMessage = $"{fieldName} must be a valid number.";
                return false;
            }
            return true;
        }

        public static bool IsDecimal(string value, string fieldName, out string errorMessage)
        {
            errorMessage = "";
            if (!decimal.TryParse(value, out _))
            {
                errorMessage = $"{fieldName} must be a valid decimal number.";
                return false;
            }
            return true;
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool ConfirmDelete()
        {
            return MessageBox.Show("Are you sure you want to delete this record?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static bool ConfirmSave()
        {
            return MessageBox.Show("Are you sure you want to save this record?",
                "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }

    public static class ExcelExporter
    {
        public static void ExportToCSV(DataGridView dgv, string fileName)
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    ValidationHelper.ShowWarning("No data to export.");
                    return;
                }

                using (var writer = new System.IO.StreamWriter(fileName))
                {
                    for (int col = 0; col < dgv.Columns.Count; col++)
                    {
                        if (col > 0) writer.Write(",");
                        writer.Write($"\"{dgv.Columns[col].HeaderText}\"");
                    }
                    writer.WriteLine();

                    for (int row = 0; row < dgv.Rows.Count; row++)
                    {
                        for (int col = 0; col < dgv.Columns.Count; col++)
                        {
                            if (col > 0) writer.Write(",");
                            var value = dgv.Rows[row].Cells[col].Value ?? "";
                            writer.Write($"\"{value}\"");
                        }
                        writer.WriteLine();
                    }
                }

                ValidationHelper.ShowSuccess($"File exported successfully!");
                System.Diagnostics.Process.Start(fileName);
            }
            catch (Exception ex)
            {
                ValidationHelper.ShowError($"Error exporting: {ex.Message}");
            }
        }
    }

    public static class CalculationHelper
    {
        public static int CalculateQuantity(int points, int set)
        {
            if (points < 0 || set < 0) return 0;
            return points * set;
        }
    }
}