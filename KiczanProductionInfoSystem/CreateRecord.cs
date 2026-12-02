using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KiczanProductionInfoSystem
{
    internal partial class CreateRecord : Form
    {
        //Create new DAO object for query.
        private DAO newDAO = new DAO();

        //Create new DataValidation Object for input validation.
        private DataValidation newDV = new DataValidation();

        //List to hold operator names returned from function.
        private List<Operators> operators;

        //List to hold customer names returned from function.
        private List<Customers> customers;
        internal CreateRecord()
        {
            InitializeComponent();

            this.Text = "Kiczan: Create Record";
            this.WindowState = FormWindowState.Normal;
            this.ClientSize = new Size(900, 550);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        //eventhandler for checkboxlist
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //eventhandler for create record button
        private async void button1_Click(object sender, EventArgs e)
        {
            //Get part number value
            string partNumber = textBoxPartNumber.Text;

            //Get quantity value from textBox1
            string quantity = textBoxQuantity.Text;

            // Get Date Received value
            string dateReceived = textBoxDateReceived.Text;

            // Get Due Date value from textboxDueDate
            string dateDue = textboxDueDate.Text;

            // Get purchase order number value from textBoxPO
            string poNumber = textBoxPO.Text;

            //Get OPERATOR_ID from operatorComboBox
            int opID = Convert.ToInt32(operatorComboBox.SelectedValue);

            //Get the CUSTOMER_ID from customerComboBox
            int custID = Convert.ToInt32(customerComboBox.SelectedValue);

            //validation flag
            bool isValid = true;

            string errorType = "";

            // Clear all error labels first
            labelPartNumberError.Text = "";
            labelQuantityError.Text = "";
            labelOperationsError.Text = "";
            labelPOError.Text = "";
            labelOperatorError.Text = "";
            labelCustomerError.Text = "";
            labelDateReceivedError.Text = "";
            labelDueDateError.Text = "";
            string checkedOperations = "";
            errorProviderPartNumber.Clear();
            errorProviderOperator.Clear();
            errorProviderCustomer.Clear();
            errorProviderDateReceived.Clear();
            errorProvider1.Clear();
            errorProvider2.Clear();
            errorProvider3.Clear();

            //Customer validation.
            string customerError = newDV.validateCustomerSelection(custID);
            if (!string.IsNullOrEmpty(customerError))
            {
                labelCustomerError.Text = customerError;
                errorProviderCustomer.SetError(customerComboBox, customerError);
                isValid = false;
            }

            //Operator validation.
            string operatorError = newDV.validateOperatorSelection(opID);
            if (!string.IsNullOrEmpty(operatorError))
            {
                labelOperatorError.Text = operatorError;
                errorProviderOperator.SetError(operatorComboBox, operatorError);
                isValid = false;
            }

            //part number validation
            if (!newDV.validatePartNumber(partNumber, out errorType))
            {
                if (errorType == "EMPTY_ERROR")
                {
                    string msg = "Part Number cannot be empty.\nPlease enter a part number.";
                    labelPartNumberError.Text = msg;
                    errorProviderPartNumber.SetError(textBoxPartNumber, msg);
                    isValid = false;
                }
                else if (errorType == "WHITESPACE_ERROR")
                {
                    string msg = "Part Number cannot contain spaces.";
                    labelPartNumberError.Text = msg;
                    errorProviderPartNumber.SetError(textBoxPartNumber, msg);
                    isValid = false;
                }
                else if (errorType == "SYMBOL_ERROR" || errorType == "INVALID_CHAR_ERROR")
                {
                    string msg = "Part Number can contain only letters,\nnumbers, and hyphens (-).";
                    labelPartNumberError.Text = msg;
                    errorProviderPartNumber.SetError(textBoxPartNumber, msg);
                    isValid = false;
                }
            }

            //quantity validation
            string quantityError = newDV.validateQuantity(quantity);
            if (!string.IsNullOrEmpty(quantityError))
            {
                labelQuantityError.Text = quantityError;
                errorProvider1.SetError(textBoxQuantity, quantityError);
                isValid = false;
            }

            //operations validation
            if (checkedListBox1.CheckedItems.Count == 0)
            {
                string message = "Record not Complete!\nPlease select at least one operation.";
                labelOperationsError.Text = message;
                errorProvider2.SetError(checkedListBox1, message);
                isValid = false;
            }
            else
            {
                // At least one item is checked, proceed
                List<string> checkedItems = new List<string>();

                foreach (var item in checkedListBox1.CheckedItems)
                {
                    checkedItems.Add(item.ToString());
                    //save formated checklist options to pass as a paramater into insert statement
                    checkedOperations = string.Join(", ", checkedItems);
                }
            }

            //purchase order number validation
            string poError = newDV.validatePurchaseOrderNumber(poNumber);
            if (!string.IsNullOrEmpty(poError))
            {
                labelPOError.Text = poError;
                errorProvider3.SetError(textBoxPO, poError);
                isValid = false;
            }

            // date received validation
            string dateReceivedError = newDV.validateDateReceived(dateReceived);
            if (!string.IsNullOrEmpty(dateReceivedError))
            {
                labelDateReceivedError.Text = dateReceivedError;
                errorProviderDateReceived.SetError(textBoxDateReceived, dateReceivedError);
                isValid = false;
            }

            // due date validation
            string dateDueError = newDV.validateDueDate(dateDue);

            if (!string.IsNullOrEmpty(dateDueError))
            {
                labelDueDateError.Text = dateDueError;
                errorProvider3.SetError(textboxDueDate, dateDueError);
                isValid = false;
            }

            //final check before to comfirm
            if (isValid)
            {
                DateTime parsedDateReceived = DateTime.ParseExact(dateReceived, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime parsedDueDate = DateTime.ParseExact(dateDue, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                try
                {
                    await newDAO.CreateRecord(custID, opID, partNumber, parsedDueDate, poNumber, quantity, checkedOperations, parsedDateReceived, 0);

                    labelRecordStatus.Text = "Record Status: Record Successfully Created!";
                }
                catch (DatabaseQueryException dbEx)
                {
                    HandleDataBaseException(dbEx);
                }
            }
            else
            {
                labelRecordStatus.Text = "Record Status: Record Creation Error!";
            }
        }

        //Event handler for Clear button.
        private void button2_Click(object sender, EventArgs e)
        {
            ResetUIToEmptyState();
        }
        //Event handle for Back to Menu button.
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Helper function to clear Failure/Reset Update UI state.
        private void ResetUIToEmptyState()
        {
            operatorComboBox.SelectedIndex = -1;
            customerComboBox.SelectedIndex = -1;
            errorProviderOperator.Clear();
            errorProviderCustomer.Clear();
            textBoxPartNumber.Clear();
            textBoxQuantity.Clear();
            textBoxPO.Clear();
            textBoxDateReceived.Clear();
            textboxDueDate.Clear();
            errorProviderDateReceived.Clear();
            errorProvider1.Clear();
            errorProvider2.Clear();
            errorProviderPartNumber.Clear();
            errorProvider3.Clear();
            labelPartNumberError.Text = "";
            labelPOError.Text = "";
            labelQuantityError.Text = "";
            labelOperationsError.Text = "";
            labelOperatorError.Text = "";
            labelCustomerError.Text = "";
            labelRecordStatus.Text = "";
            labelDateReceivedError.Text = "";
            labelDueDateError.Text = "";
            checkedListBox1.ClearSelected();
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        // Helper function to populate form selector boxes during intial empty state.

        private async void CreateRecord_Load(object sender, EventArgs e)
        {
            try
            {
                operatorComboBox.Enabled = false;
                customerComboBox.Enabled = false;

                //Set the operators List object to be populated with the list returned by GetOperators().
                operators = await newDAO.GetOperators();

                //Set the customers List object to be populated with the list returned by GetCustomers().
                customers = await newDAO.GetCustomers();

                //Bind operatorComboBox datasource to the operators list.
                operatorComboBox.DataSource = operators;

                //Bind customerComboBox datasource to the customers list.
                customerComboBox.DataSource = customers;

                //Set the display values for operatorComboBox.
                operatorComboBox.DisplayMember = "OPERATOR_NAME";

                //Set the stored values for operatorComboBox.
                operatorComboBox.ValueMember = "OPERATOR_ID";

                //Set the display values for customerComboBox.
                customerComboBox.DisplayMember = "CUSTOMER_NAME";

                //Set the stored values for customerComboBox.
                customerComboBox.ValueMember = "CUSTOMER_ID";

                //Set the initial value of operatorComboBox to empty.
                operatorComboBox.SelectedIndex = -1;

                //Set the initial value of customerComboBox to empty.
                customerComboBox.SelectedIndex = -1;
            }
            catch (DatabaseQueryException dbEx)
            {
                HandleDataBaseException(dbEx);
            }
            finally
            {
                operatorComboBox.Enabled = true;
                customerComboBox.Enabled = true;
            }
        }

        //Helper function to set status label during system error.
        private void SetStatusLabel(string text, Color color)
        {
            labelRecordStatus.Text = text;
            labelRecordStatus.ForeColor = color;
        }

        //Helper function to handle DB Exceptions.
        private void HandleDataBaseException(DatabaseQueryException dbEx)
        {
            MessageBox.Show($"{dbEx.Message}\nDetails: {dbEx.InnerException?.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatusLabel("SYSTEM ERROR", Color.Red);
        }
    }
}
