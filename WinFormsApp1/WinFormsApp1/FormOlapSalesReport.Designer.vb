<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormOlapSalesReport
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblRowBy = New Label()
        cmbRowBy = New ComboBox()
        lblColumnBy = New Label()
        cmbColumnBy = New ComboBox()
        lblMeasure = New Label()
        cmbMeasure = New ComboBox()
        lblFilterYear = New Label()
        cmbFilterYear = New ComboBox()
        lblFilterRegion = New Label()
        cmbFilterRegion = New ComboBox()
        lblFilterCategory = New Label()
        cmbFilterCategory = New ComboBox()
        txtSearch = New TextBox()
        lblTotalSales = New Label()
        lblTotalProfit = New Label()
        lblTotalUnits = New Label()
        lblRecordCount = New Label()
        btnShowReport = New Button()
        btnReset = New Button()
        btnExport = New Button()
        dgvReport = New DataGridView()
        CType(dgvReport, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(110, 17)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(135, 20)
        lblTitle.TabIndex = 0
        lblTitle.Text = "OLAP Sales Report"
        ' 
        ' lblRowBy
        ' 
        lblRowBy.AutoSize = True
        lblRowBy.Location = New Point(21, 52)
        lblRowBy.Name = "lblRowBy"
        lblRowBy.Size = New Size(65, 20)
        lblRowBy.TabIndex = 1
        lblRowBy.Text = "Row By:"
        ' 
        ' cmbRowBy
        ' 
        cmbRowBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRowBy.FormattingEnabled = True
        cmbRowBy.Location = New Point(115, 49)
        cmbRowBy.Name = "cmbRowBy"
        cmbRowBy.Size = New Size(245, 28)
        cmbRowBy.TabIndex = 2
        ' 
        ' lblColumnBy
        ' 
        lblColumnBy.AutoSize = True
        lblColumnBy.Location = New Point(21, 88)
        lblColumnBy.Name = "lblColumnBy"
        lblColumnBy.Size = New Size(86, 20)
        lblColumnBy.TabIndex = 3
        lblColumnBy.Text = "Column By:"
        ' 
        ' cmbColumnBy
        ' 
        cmbColumnBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbColumnBy.FormattingEnabled = True
        cmbColumnBy.Location = New Point(115, 85)
        cmbColumnBy.Name = "cmbColumnBy"
        cmbColumnBy.Size = New Size(245, 28)
        cmbColumnBy.TabIndex = 4
        ' 
        ' lblMeasure
        ' 
        lblMeasure.AutoSize = True
        lblMeasure.Location = New Point(21, 124)
        lblMeasure.Name = "lblMeasure"
        lblMeasure.Size = New Size(68, 20)
        lblMeasure.TabIndex = 5
        lblMeasure.Text = "Measure:"
        ' 
        ' cmbMeasure
        ' 
        cmbMeasure.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMeasure.FormattingEnabled = True
        cmbMeasure.Location = New Point(115, 121)
        cmbMeasure.Name = "cmbMeasure"
        cmbMeasure.Size = New Size(245, 28)
        cmbMeasure.TabIndex = 6
        ' 
        ' lblFilterYear
        ' 
        lblFilterYear.AutoSize = True
        lblFilterYear.Location = New Point(21, 168)
        lblFilterYear.Name = "lblFilterYear"
        lblFilterYear.Size = New Size(42, 20)
        lblFilterYear.TabIndex = 7
        lblFilterYear.Text = "Year:"
        ' 
        ' cmbFilterYear
        ' 
        cmbFilterYear.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterYear.FormattingEnabled = True
        cmbFilterYear.Location = New Point(115, 165)
        cmbFilterYear.Name = "cmbFilterYear"
        cmbFilterYear.Size = New Size(115, 28)
        cmbFilterYear.TabIndex = 8
        ' 
        ' lblFilterRegion
        ' 
        lblFilterRegion.AutoSize = True
        lblFilterRegion.Location = New Point(21, 204)
        lblFilterRegion.Name = "lblFilterRegion"
        lblFilterRegion.Size = New Size(58, 20)
        lblFilterRegion.TabIndex = 9
        lblFilterRegion.Text = "Region:"
        ' 
        ' cmbFilterRegion
        ' 
        cmbFilterRegion.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterRegion.FormattingEnabled = True
        cmbFilterRegion.Location = New Point(115, 201)
        cmbFilterRegion.Name = "cmbFilterRegion"
        cmbFilterRegion.Size = New Size(245, 28)
        cmbFilterRegion.TabIndex = 10
        ' 
        ' lblFilterCategory
        ' 
        lblFilterCategory.AutoSize = True
        lblFilterCategory.Location = New Point(21, 240)
        lblFilterCategory.Name = "lblFilterCategory"
        lblFilterCategory.Size = New Size(61, 20)
        lblFilterCategory.TabIndex = 11
        lblFilterCategory.Text = "Section:"
        ' 
        ' cmbFilterCategory
        ' 
        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterCategory.FormattingEnabled = True
        cmbFilterCategory.Location = New Point(115, 237)
        cmbFilterCategory.Name = "cmbFilterCategory"
        cmbFilterCategory.Size = New Size(245, 28)
        cmbFilterCategory.TabIndex = 12
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(21, 276)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Search item, region, section..."
        txtSearch.Size = New Size(339, 27)
        txtSearch.TabIndex = 13
        ' 
        ' lblTotalSales
        ' 
        lblTotalSales.AutoSize = True
        lblTotalSales.Location = New Point(21, 316)
        lblTotalSales.Name = "lblTotalSales"
        lblTotalSales.Size = New Size(131, 20)
        lblTotalSales.TabIndex = 14
        lblTotalSales.Text = "Total Sales: $0.00"
        ' 
        ' lblTotalProfit
        ' 
        lblTotalProfit.AutoSize = True
        lblTotalProfit.Location = New Point(200, 316)
        lblTotalProfit.Name = "lblTotalProfit"
        lblTotalProfit.Size = New Size(132, 20)
        lblTotalProfit.TabIndex = 15
        lblTotalProfit.Text = "Total Profit: $0.00"
        ' 
        ' lblTotalUnits
        ' 
        lblTotalUnits.AutoSize = True
        lblTotalUnits.Location = New Point(21, 342)
        lblTotalUnits.Name = "lblTotalUnits"
        lblTotalUnits.Size = New Size(98, 20)
        lblTotalUnits.TabIndex = 16
        lblTotalUnits.Text = "Total Units: 0"
        ' 
        ' lblRecordCount
        ' 
        lblRecordCount.AutoSize = True
        lblRecordCount.Location = New Point(200, 342)
        lblRecordCount.Name = "lblRecordCount"
        lblRecordCount.Size = New Size(81, 20)
        lblRecordCount.TabIndex = 17
        lblRecordCount.Text = "Records: 0"
        ' 
        ' btnShowReport
        ' 
        btnShowReport.Location = New Point(21, 376)
        btnShowReport.Name = "btnShowReport"
        btnShowReport.Size = New Size(339, 29)
        btnShowReport.TabIndex = 18
        btnShowReport.Text = "Show OLAP Report"
        btnShowReport.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(21, 412)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(164, 29)
        btnReset.TabIndex = 19
        btnReset.Text = "Reset Filters"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnExport
        ' 
        btnExport.Location = New Point(196, 412)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(164, 29)
        btnExport.TabIndex = 20
        btnExport.Text = "Export CSV"
        btnExport.UseVisualStyleBackColor = True
        ' 
        ' dgvReport
        ' 
        dgvReport.AllowUserToAddRows = False
        dgvReport.AllowUserToDeleteRows = False
        dgvReport.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReport.Location = New Point(386, 17)
        dgvReport.Name = "dgvReport"
        dgvReport.ReadOnly = True
        dgvReport.RowHeadersWidth = 51
        dgvReport.Size = New Size(772, 424)
        dgvReport.TabIndex = 21
        ' 
        ' FormOlapSalesReport
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1180, 462)
        Controls.Add(dgvReport)
        Controls.Add(btnExport)
        Controls.Add(btnReset)
        Controls.Add(btnShowReport)
        Controls.Add(lblRecordCount)
        Controls.Add(lblTotalUnits)
        Controls.Add(lblTotalProfit)
        Controls.Add(lblTotalSales)
        Controls.Add(txtSearch)
        Controls.Add(cmbFilterCategory)
        Controls.Add(lblFilterCategory)
        Controls.Add(cmbFilterRegion)
        Controls.Add(lblFilterRegion)
        Controls.Add(cmbFilterYear)
        Controls.Add(lblFilterYear)
        Controls.Add(cmbMeasure)
        Controls.Add(lblMeasure)
        Controls.Add(cmbColumnBy)
        Controls.Add(lblColumnBy)
        Controls.Add(cmbRowBy)
        Controls.Add(lblRowBy)
        Controls.Add(lblTitle)
        Name = "FormOlapSalesReport"
        RightToLeft = RightToLeft.No
        StartPosition = FormStartPosition.CenterScreen
        Text = "Fresh Guard - OLAP Sales Report"
        CType(dgvReport, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblRowBy As Label
    Friend WithEvents cmbRowBy As ComboBox
    Friend WithEvents lblColumnBy As Label
    Friend WithEvents cmbColumnBy As ComboBox
    Friend WithEvents lblMeasure As Label
    Friend WithEvents cmbMeasure As ComboBox
    Friend WithEvents lblFilterYear As Label
    Friend WithEvents cmbFilterYear As ComboBox
    Friend WithEvents lblFilterRegion As Label
    Friend WithEvents cmbFilterRegion As ComboBox
    Friend WithEvents lblFilterCategory As Label
    Friend WithEvents cmbFilterCategory As ComboBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblTotalSales As Label
    Friend WithEvents lblTotalProfit As Label
    Friend WithEvents lblTotalUnits As Label
    Friend WithEvents lblRecordCount As Label
    Friend WithEvents btnShowReport As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents dgvReport As DataGridView
End Class
