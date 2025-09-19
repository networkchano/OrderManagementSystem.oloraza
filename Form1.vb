Imports System.Management.Instrumentation

Public Class Form1

    Private menuPrices As New Dictionary(Of String, Decimal) From {
        {"Espresso", 120D},
        {"Latte", 150D},
        {"Cappuccino", 160D},
        {"Americano", 130D},
        {"Mocha", 170D}
    }

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate ComboBox with menu items
        ComboBox1.Items.AddRange(menuPrices.Keys.ToArray())
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Please enter the customer's name.")
            Return
        End If

        If ComboBox1.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a menu item.")
            Return
        End If


        Dim customerName As String = TextBox1.Text


        Dim selectedItem As String = ComboBox1.SelectedItem.ToString()
        Dim price As Decimal = menuPrices(selectedItem)


        Dim discountRate As Decimal = 0.1D
        Dim discountAmount As Decimal = price * discountRate
        Dim finalTotal As Decimal = price - discountAmount

        MessageBox.Show("Subtotal: ₱" & price.ToString("F2") & vbCrLf &
                        "Discount Amount: ₱" & discountAmount.ToString("F2") & vbCrLf &
                        "Final Total: ₱" & finalTotal.ToString("F2"))


        MessageBox.Show("Order for " & customerName & " submitted!" & vbCrLf &
                        "Total Amount: ₱" & finalTotal.ToString("F2"))
    End Sub
End Class