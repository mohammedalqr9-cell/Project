Imports System.IO

Public Class FormOlapSalesReport

    ' Simple structure to represent one sales record
    Private Class SalesRecord
        Public Year As String
        Public Quarter As String
        Public Region As String
        Public Category As String
        Public ProductName As String
        Public Units As Integer
        Public Sales As Decimal
        Public Profit As Decimal
    End Class

    Private salesList As New List(Of SalesRecord)()
    Private isInitializing As Boolean = False

    Private Sub FormOlapSalesReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isInitializing = True

        LoadSampleData()
        FillComboBoxes()

        isInitializing = False
        BuildOlapReport()
    End Sub

    ' Add sample sales data (matching the same sections and items from Form2)
    Private Sub LoadSampleData()
        salesList.Clear()

        AddSale("2025", "Q1", "Central", "Dairy", "Fresh Milk 1L", 120, 420D, 110D)
        AddSale("2025", "Q1", "North", "Dairy", "Greek Yogurt 500g", 80, 360D, 105D)
        AddSale("2025", "Q1", "East", "Bakery", "White Bread Loaf", 200, 440D, 150D)
        AddSale("2025", "Q1", "West", "Beverages", "Orange Juice 1L", 95, 370D, 120D)
        AddSale("2025", "Q1", "Central", "Grains", "Basmati Rice 5kg", 40, 460D, 125D)
        AddSale("2025", "Q1", "North", "Frozen", "Frozen Vegetables 1kg", 75, 315D, 95D)

        AddSale("2025", "Q2", "Central", "Dairy", "Cheddar Cheese 250g", 65, 403D, 130D)
        AddSale("2025", "Q2", "North", "Bakery", "Croissant Pack", 90, 468D, 180D)
        AddSale("2025", "Q2", "East", "Beverages", "Bottled Water 1.5L", 350, 455D, 195D)
        AddSale("2025", "Q2", "West", "Grains", "Basmati Rice 5kg", 50, 575D, 155D)
        AddSale("2025", "Q2", "East", "Frozen", "Frozen Vegetables 1kg", 88, 370D, 115D)
        AddSale("2025", "Q2", "West", "Dairy", "Fresh Milk 1L", 140, 490D, 135D)

        AddSale("2025", "Q3", "North", "Dairy", "Fresh Milk 1L", 150, 525D, 145D)
        AddSale("2025", "Q3", "Central", "Bakery", "White Bread Loaf", 220, 484D, 165D)
        AddSale("2025", "Q3", "East", "Beverages", "Orange Juice 1L", 130, 507D, 170D)
        AddSale("2025", "Q3", "West", "Frozen", "Frozen Vegetables 1kg", 105, 441D, 140D)
        AddSale("2025", "Q3", "Central", "Grains", "Basmati Rice 5kg", 48, 552D, 150D)

        AddSale("2025", "Q4", "Central", "Dairy", "Greek Yogurt 500g", 110, 495D, 148D)
        AddSale("2025", "Q4", "North", "Bakery", "Croissant Pack", 115, 598D, 230D)
        AddSale("2025", "Q4", "East", "Beverages", "Bottled Water 1.5L", 400, 520D, 225D)
        AddSale("2025", "Q4", "West", "Grains", "Basmati Rice 5kg", 60, 690D, 190D)
        AddSale("2025", "Q4", "Central", "Frozen", "Frozen Vegetables 1kg", 120, 504D, 160D)

        AddSale("2026", "Q1", "Central", "Dairy", "Fresh Milk 1L", 160, 560D, 155D)
        AddSale("2026", "Q1", "North", "Dairy", "Cheddar Cheese 250g", 75, 465D, 152D)
        AddSale("2026", "Q1", "East", "Bakery", "White Bread Loaf", 235, 517D, 180D)
        AddSale("2026", "Q1", "West", "Beverages", "Orange Juice 1L", 115, 448D, 150D)
        AddSale("2026", "Q1", "North", "Grains", "Basmati Rice 5kg", 55, 632D, 175D)
        AddSale("2026", "Q1", "East", "Frozen", "Frozen Vegetables 1kg", 98, 412D, 130D)

        AddSale("2026", "Q2", "Central", "Bakery", "Croissant Pack", 125, 650D, 250D)
        AddSale("2026", "Q2", "North", "Beverages", "Bottled Water 1.5L", 420, 546D, 240D)
        AddSale("2026", "Q2", "East", "Dairy", "Greek Yogurt 500g", 105, 472D, 140D)
        AddSale("2026", "Q2", "West", "Grains", "Basmati Rice 5kg", 62, 713D, 198D)
        AddSale("2026", "Q2", "West", "Frozen", "Frozen Vegetables 1kg", 112, 470D, 148D)
    End Sub

    Private Sub AddSale(yearValue As String,
                        quarterValue As String,
                        regionValue As String,
                        categoryValue As String,
                        productValue As String,
                        unitsValue As Integer,
                        salesValue As Decimal,
                        profitValue As Decimal)
        Dim item As New SalesRecord()
        item.Year = yearValue
        item.Quarter = quarterValue
        item.Region = regionValue
        item.Category = categoryValue
        item.ProductName = productValue
        item.Units = unitsValue
        item.Sales = salesValue
        item.Profit = profitValue
        salesList.Add(item)
    End Sub

    ' Fill dropdown lists
    Private Sub FillComboBoxes()
        cmbRowBy.Items.Clear()
        cmbRowBy.Items.Add("Category")
        cmbRowBy.Items.Add("Region")
        cmbRowBy.Items.Add("Year")
        cmbRowBy.Items.Add("Quarter")
        cmbRowBy.Items.Add("Product")
        cmbRowBy.SelectedItem = "Category"

        cmbColumnBy.Items.Clear()
        cmbColumnBy.Items.Add("Quarter")
        cmbColumnBy.Items.Add("Year")
        cmbColumnBy.Items.Add("Region")
        cmbColumnBy.Items.Add("Category")
        cmbColumnBy.Items.Add("None")
        cmbColumnBy.SelectedItem = "Quarter"

        cmbMeasure.Items.Clear()
        cmbMeasure.Items.Add("Sales ($)")
        cmbMeasure.Items.Add("Profit ($)")
        cmbMeasure.Items.Add("Units Sold")
        cmbMeasure.SelectedItem = "Sales ($)"

        cmbFilterYear.Items.Clear()
        cmbFilterYear.Items.Add("All Years")
        cmbFilterYear.Items.Add("2025")
        cmbFilterYear.Items.Add("2026")
        cmbFilterYear.SelectedIndex = 0

        cmbFilterRegion.Items.Clear()
        cmbFilterRegion.Items.Add("All Regions")
        cmbFilterRegion.Items.Add("Central")
        cmbFilterRegion.Items.Add("North")
        cmbFilterRegion.Items.Add("East")
        cmbFilterRegion.Items.Add("West")
        cmbFilterRegion.SelectedIndex = 0

        cmbFilterCategory.Items.Clear()
        cmbFilterCategory.Items.Add("All Sections")
        cmbFilterCategory.Items.Add("Dairy")
        cmbFilterCategory.Items.Add("Bakery")
        cmbFilterCategory.Items.Add("Beverages")
        cmbFilterCategory.Items.Add("Grains")
        cmbFilterCategory.Items.Add("Frozen")
        cmbFilterCategory.SelectedIndex = 0
    End Sub

    ' Check if a record matches the selected filters
    Private Function MatchesFilters(item As SalesRecord) As Boolean
        Dim selectedYear As String = cmbFilterYear.SelectedItem.ToString()
        Dim selectedRegion As String = cmbFilterRegion.SelectedItem.ToString()
        Dim selectedCategory As String = cmbFilterCategory.SelectedItem.ToString()
        Dim keyword As String = txtSearch.Text.Trim().ToLower()

        If selectedYear <> "All Years" AndAlso item.Year <> selectedYear Then
            Return False
        End If

        If selectedRegion <> "All Regions" AndAlso item.Region <> selectedRegion Then
            Return False
        End If

        If selectedCategory <> "All Sections" AndAlso item.Category <> selectedCategory Then
            Return False
        End If

        If keyword <> "" Then
            Dim found As Boolean = item.ProductName.ToLower().Contains(keyword) OrElse
                                   item.Category.ToLower().Contains(keyword) OrElse
                                   item.Region.ToLower().Contains(keyword)
            If Not found Then
                Return False
            End If
        End If

        Return True
    End Function

    ' Get the text value of a chosen dimension (row or column)
    Private Function GetDimensionValue(item As SalesRecord, dimensionName As String) As String
        If dimensionName = "Year" Then
            Return item.Year
        ElseIf dimensionName = "Quarter" Then
            Return item.Quarter
        ElseIf dimensionName = "Region" Then
            Return item.Region
        ElseIf dimensionName = "Category" Then
            Return item.Category
        ElseIf dimensionName = "Product" Then
            Return item.ProductName
        Else
            Return ""
        End If
    End Function

    ' Get the numeric value of the selected measure
    Private Function GetMeasureValue(item As SalesRecord, measureName As String) As Decimal
        If measureName = "Profit ($)" Then
            Return item.Profit
        ElseIf measureName = "Units Sold" Then
            Return item.Units
        Else
            Return item.Sales
        End If
    End Function

    ' Format numbers nicely for display
    Private Function FormatValue(value As Decimal, measureName As String) As String
        If measureName = "Units Sold" Then
            Return value.ToString("#,##0")
        Else
            Return value.ToString("$#,##0.00")
        End If
    End Function

    ' Build the OLAP Pivot table inside DataGridView
    Private Sub BuildOlapReport()
        If isInitializing Then Return

        Dim rowDim As String = cmbRowBy.SelectedItem.ToString()
        Dim colDim As String = cmbColumnBy.SelectedItem.ToString()
        Dim measureName As String = cmbMeasure.SelectedItem.ToString()
        Dim useColumns As Boolean = (colDim <> "None" AndAlso colDim <> rowDim)

        ' 1. Filter records and calculate summary totals
        Dim filtered As New List(Of SalesRecord)()
        Dim sumSales As Decimal = 0D
        Dim sumProfit As Decimal = 0D
        Dim sumUnits As Integer = 0

        For Each item As SalesRecord In salesList
            If MatchesFilters(item) Then
                filtered.Add(item)
                sumSales += item.Sales
                sumProfit += item.Profit
                sumUnits += item.Units
            End If
        Next

        lblTotalSales.Text = "Total Sales: " & sumSales.ToString("$#,##0.00")
        lblTotalProfit.Text = "Total Profit: " & sumProfit.ToString("$#,##0.00")
        lblTotalUnits.Text = "Total Units: " & sumUnits.ToString("#,##0")
        lblRecordCount.Text = "Records: " & filtered.Count.ToString()

        ' 2. Collect unique row names and column names
        Dim rowNames As New List(Of String)()
        Dim colNames As New List(Of String)()

        For Each item As SalesRecord In filtered
            Dim rName As String = GetDimensionValue(item, rowDim)
            If Not rowNames.Contains(rName) Then
                rowNames.Add(rName)
            End If

            If useColumns Then
                Dim cName As String = GetDimensionValue(item, colDim)
                If Not colNames.Contains(cName) Then
                    colNames.Add(cName)
                End If
            End If
        Next

        rowNames.Sort()
        colNames.Sort()

        ' 3. Create columns in DataGridView
        dgvReport.Rows.Clear()
        dgvReport.Columns.Clear()

        dgvReport.Columns.Add("colRowName", rowDim)

        If useColumns Then
            For Each cName As String In colNames
                dgvReport.Columns.Add("col_" & cName, cName)
            Next
        End If

        dgvReport.Columns.Add("colTotal", "Total")

        If rowNames.Count = 0 Then Return

        ' 4. Add one row for each row name
        For Each rName As String In rowNames
            Dim rowIndex As Integer = dgvReport.Rows.Add()
            dgvReport.Rows(rowIndex).Cells(0).Value = rName

            Dim rowTotal As Decimal = 0D

            If useColumns Then
                For c As Integer = 0 To colNames.Count - 1
                    Dim cName As String = colNames(c)
                    Dim cellTotal As Decimal = 0D

                    For Each item As SalesRecord In filtered
                        If GetDimensionValue(item, rowDim) = rName AndAlso GetDimensionValue(item, colDim) = cName Then
                            cellTotal += GetMeasureValue(item, measureName)
                        End If
                    Next

                    dgvReport.Rows(rowIndex).Cells(c + 1).Value = FormatValue(cellTotal, measureName)
                    rowTotal += cellTotal
                Next
            Else
                For Each item As SalesRecord In filtered
                    If GetDimensionValue(item, rowDim) = rName Then
                        rowTotal += GetMeasureValue(item, measureName)
                    End If
                Next
            End If

            dgvReport.Rows(rowIndex).Cells(dgvReport.Columns.Count - 1).Value = FormatValue(rowTotal, measureName)
        Next

        ' 5. Add Grand Total row at the bottom
        Dim grandRowIndex As Integer = dgvReport.Rows.Add()
        dgvReport.Rows(grandRowIndex).Cells(0).Value = "Grand Total"
        dgvReport.Rows(grandRowIndex).DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)

        Dim grandTotal As Decimal = 0D

        If useColumns Then
            For c As Integer = 0 To colNames.Count - 1
                Dim cName As String = colNames(c)
                Dim colTotal As Decimal = 0D

                For Each item As SalesRecord In filtered
                    If GetDimensionValue(item, colDim) = cName Then
                        colTotal += GetMeasureValue(item, measureName)
                    End If
                Next

                dgvReport.Rows(grandRowIndex).Cells(c + 1).Value = FormatValue(colTotal, measureName)
                grandTotal += colTotal
            Next
        Else
            For Each item As SalesRecord In filtered
                grandTotal += GetMeasureValue(item, measureName)
            Next
        End If

        dgvReport.Rows(grandRowIndex).Cells(dgvReport.Columns.Count - 1).Value = FormatValue(grandTotal, measureName)
    End Sub

    ' Refresh report when any dropdown changes
    Private Sub Filter_Changed(sender As Object, e As EventArgs) Handles _
        cmbRowBy.SelectedIndexChanged,
        cmbColumnBy.SelectedIndexChanged,
        cmbMeasure.SelectedIndexChanged,
        cmbFilterYear.SelectedIndexChanged,
        cmbFilterRegion.SelectedIndexChanged,
        cmbFilterCategory.SelectedIndexChanged

        BuildOlapReport()
    End Sub

    ' Refresh report when user types in search box
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        BuildOlapReport()
    End Sub

    ' Show OLAP Report button
    Private Sub btnShowReport_Click(sender As Object, e As EventArgs) Handles btnShowReport.Click
        BuildOlapReport()
    End Sub

    ' Reset all filters to default
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        isInitializing = True
        cmbRowBy.SelectedItem = "Category"
        cmbColumnBy.SelectedItem = "Quarter"
        cmbMeasure.SelectedItem = "Sales ($)"
        cmbFilterYear.SelectedIndex = 0
        cmbFilterRegion.SelectedIndex = 0
        cmbFilterCategory.SelectedIndex = 0
        txtSearch.Clear()
        isInitializing = False

        BuildOlapReport()
    End Sub

    ' Export the table to a CSV file
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If dgvReport.Rows.Count = 0 Then
            MessageBox.Show("There is no data to export.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "CSV File (*.csv)|*.csv"
        saveDialog.FileName = "OLAP_Sales_Report.csv"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Dim lines As New List(Of String)()

            ' Header line
            Dim headerLine As String = ""
            For c As Integer = 0 To dgvReport.Columns.Count - 1
                If c > 0 Then headerLine &= ","
                headerLine &= dgvReport.Columns(c).HeaderText
            Next
            lines.Add(headerLine)

            ' Data lines
            For Each row As DataGridViewRow In dgvReport.Rows
                Dim line As String = ""
                For c As Integer = 0 To dgvReport.Columns.Count - 1
                    If c > 0 Then line &= ","
                    Dim cellText As String = Convert.ToString(row.Cells(c).Value).Replace(",", "")
                    line &= cellText
                Next
                lines.Add(line)
            Next

            File.WriteAllLines(saveDialog.FileName, lines.ToArray())
            MessageBox.Show("Report exported successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class
