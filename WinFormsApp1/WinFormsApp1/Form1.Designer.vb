<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtName = New TextBox()
        txtQuantity = New TextBox()
        txtPrice = New TextBox()
        btnAdd = New Button()
        btnSale = New Button()
        btnPurchase = New Button()
        dgvStock = New DataGridView()
        colName = New DataGridViewTextBoxColumn()
        colQty = New DataGridViewTextBoxColumn()
        colPrice = New DataGridViewTextBoxColumn()
        colTotal = New DataGridViewTextBoxColumn()
        lblTotal = New Label()
        CType(dgvStock, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(12, 48)
        txtName.Name = "txtName"
        txtName.Size = New Size(198, 27)
        txtName.TabIndex = 0
        txtName.Text = "Item name"
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Location = New Point(12, 92)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(198, 27)
        txtQuantity.TabIndex = 1
        txtQuantity.Text = "Quantity"
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(12, 134)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(198, 27)
        txtPrice.TabIndex = 2
        txtPrice.Text = "Price per item"
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(12, 180)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(198, 29)
        btnAdd.TabIndex = 3
        btnAdd.Text = "Add item"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnSale
        ' 
        btnSale.Location = New Point(12, 225)
        btnSale.Name = "btnSale"
        btnSale.Size = New Size(198, 29)
        btnSale.TabIndex = 4
        btnSale.Text = "Sale"
        btnSale.UseVisualStyleBackColor = True
        ' 
        ' btnPurchase
        ' 
        btnPurchase.Location = New Point(12, 272)
        btnPurchase.Name = "btnPurchase"
        btnPurchase.Size = New Size(198, 29)
        btnPurchase.TabIndex = 5
        btnPurchase.Text = "Supply"
        btnPurchase.UseVisualStyleBackColor = True
        ' 
        ' dgvStock
        ' 
        dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStock.Columns.AddRange(New DataGridViewColumn() {colName, colQty, colPrice, colTotal})
        dgvStock.Location = New Point(369, 48)
        dgvStock.Name = "dgvStock"
        dgvStock.RowHeadersWidth = 51
        dgvStock.Size = New Size(553, 253)
        dgvStock.TabIndex = 6
        ' 
        ' colName
        ' 
        colName.HeaderText = "Item Name"
        colName.MinimumWidth = 6
        colName.Name = "colName"
        colName.Width = 125
        ' 
        ' colQty
        ' 
        colQty.HeaderText = "Available quantity"
        colQty.MinimumWidth = 6
        colQty.Name = "colQty"
        colQty.Width = 125
        ' 
        ' colPrice
        ' 
        colPrice.HeaderText = "Price per item"
        colPrice.MinimumWidth = 6
        colPrice.Name = "colPrice"
        colPrice.Width = 125
        ' 
        ' colTotal
        ' 
        colTotal.HeaderText = "Total Value"
        colTotal.MinimumWidth = 6
        colTotal.Name = "colTotal"
        colTotal.Width = 125
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(39, 325)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(146, 20)
        lblTotal.TabIndex = 7
        lblTotal.Text = "Total inventory value"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(1108, 450)
        Controls.Add(lblTotal)
        Controls.Add(dgvStock)
        Controls.Add(btnPurchase)
        Controls.Add(btnSale)
        Controls.Add(btnAdd)
        Controls.Add(txtPrice)
        Controls.Add(txtQuantity)
        Controls.Add(txtName)
        Name = "Form1"
        Text = "Food factory"
        CType(dgvStock, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtName As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnSale As Button
    Friend WithEvents btnPurchase As Button
    Friend WithEvents dgvStock As DataGridView
    Friend WithEvents lblTotal As Label

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' 1. التحقق من أن المستخدم لم يترك الخانات فارغة
        If txtName.Text = "" Or txtQuantity.Text = "" Or txtPrice.Text = "" Then
            MessageBox.Show("يرجى ملء جميع الحقول أولاً!")
            Exit Sub
        End If

        ' 2. تعريف المتغيرات وقراءة القيم
        Dim name As String = txtName.Text
        Dim qty As Integer = CInt(txtQuantity.Text)
        Dim price As Double = CDbl(txtPrice.Text)
        Dim total As Double = qty * price ' حساب إجمالي قيمة رصيد هذا الصنف

        ' 3. إضافة البيانات كصف جديد في الجدول DataGridView
        dgvStock.Rows.Add(name, qty, price, total)

        ' 4. تفريغ خانات الإدخال
        txtName.Clear()
        txtQuantity.Clear()
        txtPrice.Clear()

        ' 5. تحديث الإجمالي وفحص الرصيد
        UpdateTotal()
        CheckLowStock()
    End Sub

    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        ' التأكد من تحديد صف داخل الجدول
        If dgvStock.CurrentRow IsNot Nothing Then
            Dim currentQty As Integer = CInt(dgvStock.CurrentRow.Cells(1).Value)
            Dim price As Double = CDbl(dgvStock.CurrentRow.Cells(2).Value)

            ' التأكد من وجود رصيد كافٍ
            If currentQty > 0 Then
                currentQty = currentQty - 1 ' إنقاص الرصيد
                Dim newTotal As Double = currentQty * price

                ' تعديل القيم في الجدول مباشرة
                dgvStock.CurrentRow.Cells(1).Value = currentQty
                dgvStock.CurrentRow.Cells(3).Value = newTotal

                UpdateTotal()
                CheckLowStock()
            Else
                MessageBox.Show("الرصيد نفد بالفعل! لا يمكن البيع.")
            End If
        Else
            MessageBox.Show("يرجى تحديد صنف من الجدول أولاً!")
        End If
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        If dgvStock.CurrentRow IsNot Nothing Then
            Dim currentQty As Integer = CInt(dgvStock.CurrentRow.Cells(1).Value)
            Dim price As Double = CDbl(dgvStock.CurrentRow.Cells(2).Value)

            currentQty = currentQty + 5 ' زيادة الرصيد
            Dim newTotal As Double = currentQty * price

            dgvStock.CurrentRow.Cells(1).Value = currentQty
            dgvStock.CurrentRow.Cells(3).Value = newTotal

            UpdateTotal()
            CheckLowStock()
        Else
            MessageBox.Show("يرجى تحديد صنف من الجدول أولاً!")
        End If
    End Sub

    ' دالة لحساب إجمالي قيمة البضاعة في المخزن وعرضها في Label
    Sub UpdateTotal()
        Dim grandTotal As Double = 0

        For i As Integer = 0 To dgvStock.Rows.Count - 1
            If dgvStock.Rows(i).Cells(3).Value IsNot Nothing Then
                grandTotal = grandTotal + CDbl(dgvStock.Rows(i).Cells(3).Value)
            End If
        Next

        lblTotal.Text = "إجمالي قيمة البضاعة في المخزن: " & grandTotal & " دولار"
    End Sub

    ' دالة لفحص الرصيد وتلوين الصفوف (أحمر إذا نفد، وأصفر إذا كان قليلاً)
    Sub CheckLowStock()
        For i As Integer = 0 To dgvStock.Rows.Count - 1
            If dgvStock.Rows(i).Cells(1).Value IsNot Nothing Then
                Dim qty As Integer = CInt(dgvStock.Rows(i).Cells(1).Value)

                If qty = 0 Then
                    dgvStock.Rows(i).DefaultCellStyle.BackColor = Color.Red
                    dgvStock.Rows(i).DefaultCellStyle.ForeColor = Color.White
                ElseIf qty <= 3 Then
                    dgvStock.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                    dgvStock.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                Else
                    dgvStock.Rows(i).DefaultCellStyle.BackColor = Color.White
                    dgvStock.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                End If
            End If
        Next
    End Sub

    Friend WithEvents colName As DataGridViewTextBoxColumn
    Friend WithEvents colQty As DataGridViewTextBoxColumn
    Friend WithEvents colPrice As DataGridViewTextBoxColumn
    Friend WithEvents colTotal As DataGridViewTextBoxColumn

End Class
