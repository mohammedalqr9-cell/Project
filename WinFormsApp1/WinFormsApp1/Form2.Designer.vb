<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        lblTitle = New Label()
        dtpDate = New DateTimePicker()
        txtConductedBy = New TextBox()
        txtSearch = New TextBox()
        cmbCategory = New ComboBox()
        dgvInventory = New DataGridView()
        Barcode = New DataGridViewTextBoxColumn()
        CostPrice = New DataGridViewTextBoxColumn()
        SystemQty = New DataGridViewTextBoxColumn()
        PhysicalQty = New DataGridViewTextBoxColumn()
        DiscrepancyQty = New DataGridViewTextBoxColumn()
        DiscrepancyValue = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        ProductName = New DataGridViewTextBoxColumn()
        Category = New DataGridViewTextBoxColumn()
        lblTotalItems = New Label()
        lblTotalDiscrepancy = New Label()
        lblShortageValue = New Label()
        btnAutoMatch = New Button()
        btnSave = New Button()
        CType(dgvInventory, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(46, 17)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(263, 20)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Inventory Reconciliation and Matching"
        ' 
        ' dtpDate
        ' 
        dtpDate.Location = New Point(46, 45)
        dtpDate.Name = "dtpDate"
        dtpDate.Size = New Size(263, 27)
        dtpDate.TabIndex = 1
        ' 
        ' txtConductedBy
        ' 
        txtConductedBy.Location = New Point(21, 86)
        txtConductedBy.Name = "txtConductedBy"
        txtConductedBy.Size = New Size(156, 27)
        txtConductedBy.TabIndex = 2
        txtConductedBy.Text = "Inventory Supervisor"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(189, 86)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Search barcode, item..."
        txtSearch.Size = New Size(156, 27)
        txtSearch.TabIndex = 3
        ' 
        ' cmbCategory
        ' 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCategory.FormattingEnabled = True
        cmbCategory.Location = New Point(21, 133)
        cmbCategory.Name = "cmbCategory"
        cmbCategory.Size = New Size(324, 28)
        cmbCategory.TabIndex = 4
        ' 
        ' dgvInventory
        ' 
        dgvInventory.AllowUserToAddRows = False
        dgvInventory.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvInventory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvInventory.Columns.AddRange(New DataGridViewColumn() {Barcode, CostPrice, SystemQty, PhysicalQty, DiscrepancyQty, DiscrepancyValue, Status, ProductName, Category})
        DataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = SystemColors.Window
        DataGridViewCellStyle8.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle8.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = DataGridViewTriState.False
        dgvInventory.DefaultCellStyle = DataGridViewCellStyle8
        dgvInventory.Location = New Point(412, 17)
        dgvInventory.Name = "dgvInventory"
        DataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = SystemColors.Control
        DataGridViewCellStyle9.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle9.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = DataGridViewTriState.True
        dgvInventory.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
        dgvInventory.RowHeadersWidth = 51
        dgvInventory.Size = New Size(1179, 283)
        dgvInventory.TabIndex = 5
        ' 
        ' Barcode
        ' 
        Barcode.HeaderText = "Barcode"
        Barcode.MinimumWidth = 6
        Barcode.Name = "Barcode"
        Barcode.ReadOnly = True
        Barcode.Width = 125
        ' 
        ' CostPrice
        ' 
        DataGridViewCellStyle5.Format = "$#,##0.00;-$#,##0.00;$0.00"
        CostPrice.DefaultCellStyle = DataGridViewCellStyle5
        CostPrice.HeaderText = "Cost price"
        CostPrice.MinimumWidth = 6
        CostPrice.Name = "CostPrice"
        CostPrice.ReadOnly = True
        CostPrice.Width = 125
        ' 
        ' SystemQty
        ' 
        SystemQty.HeaderText = "System balance"
        SystemQty.MinimumWidth = 6
        SystemQty.Name = "SystemQty"
        SystemQty.ReadOnly = True
        SystemQty.Width = 125
        ' 
        ' PhysicalQty
        ' 
        DataGridViewCellStyle6.BackColor = Color.AliceBlue
        PhysicalQty.DefaultCellStyle = DataGridViewCellStyle6
        PhysicalQty.HeaderText = "Physical inventory"
        PhysicalQty.MinimumWidth = 6
        PhysicalQty.Name = "PhysicalQty"
        PhysicalQty.Width = 125
        ' 
        ' DiscrepancyQty
        ' 
        DiscrepancyQty.HeaderText = "Quantity variance"
        DiscrepancyQty.MinimumWidth = 6
        DiscrepancyQty.Name = "DiscrepancyQty"
        DiscrepancyQty.ReadOnly = True
        DiscrepancyQty.Width = 125
        ' 
        ' DiscrepancyValue
        ' 
        DataGridViewCellStyle7.Format = "$#,##0.00;-$#,##0.00;$0.00"
        DiscrepancyValue.DefaultCellStyle = DataGridViewCellStyle7
        DiscrepancyValue.HeaderText = "The value of the difference"
        DiscrepancyValue.MinimumWidth = 6
        DiscrepancyValue.Name = "DiscrepancyValue"
        DiscrepancyValue.ReadOnly = True
        DiscrepancyValue.Width = 125
        ' 
        ' Status
        ' 
        Status.HeaderText = "the condition"
        Status.MinimumWidth = 6
        Status.Name = "Status"
        Status.ReadOnly = True
        Status.Width = 125
        ' 
        ' ProductName
        ' 
        ProductName.HeaderText = "Item Name"
        ProductName.MinimumWidth = 6
        ProductName.Name = "ProductName"
        ProductName.ReadOnly = True
        ProductName.Width = 125
        ' 
        ' Category
        ' 
        Category.HeaderText = "Section"
        Category.MinimumWidth = 6
        Category.Name = "Category"
        Category.ReadOnly = True
        Category.Width = 125
        ' 
        ' lblTotalItems
        ' 
        lblTotalItems.AutoSize = True
        lblTotalItems.Location = New Point(21, 185)
        lblTotalItems.Name = "lblTotalItems"
        lblTotalItems.Size = New Size(136, 20)
        lblTotalItems.TabIndex = 6
        lblTotalItems.Text = "Number of items: 0"
        ' 
        ' lblTotalDiscrepancy
        ' 
        lblTotalDiscrepancy.AutoSize = True
        lblTotalDiscrepancy.Location = New Point(163, 185)
        lblTotalDiscrepancy.Name = "lblTotalDiscrepancy"
        lblTotalDiscrepancy.Size = New Size(106, 20)
        lblTotalDiscrepancy.TabIndex = 7
        lblTotalDiscrepancy.Text = "Net quantity: 0"
        ' 
        ' lblShortageValue
        ' 
        lblShortageValue.AutoSize = True
        lblShortageValue.Location = New Point(292, 185)
        lblShortageValue.Name = "lblShortageValue"
        lblShortageValue.Size = New Size(96, 20)
        lblShortageValue.TabIndex = 8
        lblShortageValue.Text = "Net Value: $0"
        ' 
        ' btnAutoMatch
        ' 
        btnAutoMatch.Location = New Point(46, 236)
        btnAutoMatch.Name = "btnAutoMatch"
        btnAutoMatch.Size = New Size(324, 29)
        btnAutoMatch.TabIndex = 9
        btnAutoMatch.Text = "Automatic matching for all"
        btnAutoMatch.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(12, 271)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(390, 29)
        btnSave.TabIndex = 10
        btnSave.Text = "Inventory Validation and Reconciliation"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1765, 450)
        Controls.Add(btnSave)
        Controls.Add(btnAutoMatch)
        Controls.Add(lblShortageValue)
        Controls.Add(lblTotalDiscrepancy)
        Controls.Add(lblTotalItems)
        Controls.Add(dgvInventory)
        Controls.Add(cmbCategory)
        Controls.Add(txtSearch)
        Controls.Add(txtConductedBy)
        Controls.Add(dtpDate)
        Controls.Add(lblTitle)
        Name = "Form2"
        RightToLeft = RightToLeft.No
        StartPosition = FormStartPosition.CenterScreen
        Text = "Fresh Guard - Inventory Reconciliation"
        CType(dgvInventory, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents txtConductedBy As TextBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents dgvInventory As DataGridView

    Friend WithEvents lblTotalItems As Label
    Friend WithEvents lblTotalDiscrepancy As Label
    Friend WithEvents lblShortageValue As Label
    Friend WithEvents btnAutoMatch As Button
    Friend WithEvents btnSave As Button

    Friend WithEvents Barcode As DataGridViewTextBoxColumn
    Friend WithEvents CostPrice As DataGridViewTextBoxColumn
    Friend WithEvents SystemQty As DataGridViewTextBoxColumn
    Friend WithEvents PhysicalQty As DataGridViewTextBoxColumn
    Friend WithEvents DiscrepancyQty As DataGridViewTextBoxColumn
    Friend WithEvents DiscrepancyValue As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents ProductName As DataGridViewTextBoxColumn
    Friend WithEvents Category As DataGridViewTextBoxColumn
End Class
