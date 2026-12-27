Public Class Form2
    Private isInitializing As Boolean = False

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isInitializing = True

        dtpDate.Value = DateTime.Today
        dtpDate.MaxDate = DateTime.Today

        LoadSampleData()
        PopulateCategories()

        isInitializing = False
        ApplyFilters()
    End Sub

    Private Sub LoadSampleData()
        dgvInventory.Rows.Clear()

        AddInventoryRow("6281001001", 2.5D, 50, 47, "Fresh Milk 1L", "Dairy")
        AddInventoryRow("6281001002", 3.2D, 30, 30, "Greek Yogurt 500g", "Dairy")
        AddInventoryRow("6281001003", 4.5D, 20, 22, "Cheddar Cheese 250g", "Dairy")
        AddInventoryRow("6281002001", 1.5D, 40, 36, "White Bread Loaf", "Bakery")
        AddInventoryRow("6281002002", 3.75D, 15, 15, "Croissant Pack", "Bakery")
        AddInventoryRow("6281003001", 2.8D, 35, 38, "Orange Juice 1L", "Beverages")
        AddInventoryRow("6281003002", 0.75D, 100, 95, "Bottled Water 1.5L", "Beverages")
        AddInventoryRow("6281004001", 8.0D, 25, 25, "Basmati Rice 5kg", "Grains")
        AddInventoryRow("6281005001", 3.0D, 28, 26, "Frozen Vegetables 1kg", "Frozen")
    End Sub

    Private Sub AddInventoryRow(barcodeValue As String,
                                costValue As Decimal,
                                systemQtyValue As Integer,
                                physicalQtyValue As Integer,
                                productNameValue As String,
                                categoryValue As String)
        Dim rowIndex As Integer = dgvInventory.Rows.Add(
            barcodeValue,
            costValue,
            systemQtyValue,
            physicalQtyValue,
            0,
            0D,
            "",
            productNameValue,
            categoryValue)

        RecalculateRow(dgvInventory.Rows(rowIndex))
    End Sub

    Private Sub PopulateCategories()
        cmbCategory.Items.Clear()
        cmbCategory.Items.Add("All Sections")

        Dim sections As New SortedSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow Then Continue For
            Dim section As String = Convert.ToString(row.Cells("Category").Value).Trim()
            If Not String.IsNullOrEmpty(section) Then
                sections.Add(section)
            End If
        Next

        For Each section As String In sections
            cmbCategory.Items.Add(section)
        Next

        cmbCategory.SelectedIndex = 0
    End Sub

    Private Sub RecalculateRow(row As DataGridViewRow)
        Dim costPrice As Decimal = 0D
        Dim systemQty As Integer = 0
        Dim physicalQty As Integer = 0

        Decimal.TryParse(Convert.ToString(row.Cells("CostPrice").Value), costPrice)
        Integer.TryParse(Convert.ToString(row.Cells("SystemQty").Value), systemQty)
        Integer.TryParse(Convert.ToString(row.Cells("PhysicalQty").Value), physicalQty)

        Dim variance As Integer = physicalQty - systemQty
        Dim valueDiff As Decimal = variance * costPrice

        row.Cells("DiscrepancyQty").Value = variance
        row.Cells("DiscrepancyValue").Value = valueDiff

        If variance = 0 Then
            row.Cells("Status").Value = "Matched"
            row.Cells("DiscrepancyQty").Style.ForeColor = Color.ForestGreen
            row.Cells("DiscrepancyValue").Style.ForeColor = Color.ForestGreen
            row.Cells("Status").Style.ForeColor = Color.ForestGreen
        ElseIf variance > 0 Then
            row.Cells("Status").Value = "Surplus"
            row.Cells("DiscrepancyQty").Style.ForeColor = Color.RoyalBlue
            row.Cells("DiscrepancyValue").Style.ForeColor = Color.RoyalBlue
            row.Cells("Status").Style.ForeColor = Color.RoyalBlue
        Else
            row.Cells("Status").Value = "Shortage"
            row.Cells("DiscrepancyQty").Style.ForeColor = Color.Crimson
            row.Cells("DiscrepancyValue").Style.ForeColor = Color.Crimson
            row.Cells("Status").Style.ForeColor = Color.Crimson
        End If
    End Sub

    Private Sub ApplyFilters()
        If isInitializing Then Return

        Dim selectedSection As String = If(cmbCategory.SelectedItem IsNot Nothing,
                                           cmbCategory.SelectedItem.ToString(),
                                           "All Sections")
        Dim keyword As String = txtSearch.Text.Trim().ToLower()

        dgvInventory.EndEdit()
        If dgvInventory.CurrentCell IsNot Nothing Then
            dgvInventory.CurrentCell = Nothing
        End If

        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow Then Continue For

            Dim barcodeText As String = Convert.ToString(row.Cells("Barcode").Value).ToLower()
            Dim itemName As String = Convert.ToString(row.Cells("ProductName").Value).ToLower()
            Dim rowSection As String = Convert.ToString(row.Cells("Category").Value)

            Dim matchSection As Boolean = (selectedSection = "All Sections" OrElse
                                           String.Equals(rowSection, selectedSection, StringComparison.OrdinalIgnoreCase))
            Dim matchSearch As Boolean = (String.IsNullOrEmpty(keyword) OrElse
                                          barcodeText.Contains(keyword) OrElse
                                          itemName.Contains(keyword) OrElse
                                          rowSection.ToLower().Contains(keyword))

            row.Visible = (matchSection AndAlso matchSearch)
        Next

        UpdateSummary()
    End Sub

    Private Sub UpdateSummary()
        Dim totalItems As Integer = 0
        Dim netQty As Integer = 0
        Dim netValue As Decimal = 0D

        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow OrElse Not row.Visible Then Continue For

            Dim variance As Integer = 0
            Dim valueDiff As Decimal = 0D
            Integer.TryParse(Convert.ToString(row.Cells("DiscrepancyQty").Value), variance)
            Decimal.TryParse(Convert.ToString(row.Cells("DiscrepancyValue").Value), valueDiff)

            totalItems += 1
            netQty += variance
            netValue += valueDiff
        Next

        lblTotalItems.Text = "Number of items: " & totalItems.ToString()
        lblTotalDiscrepancy.Text = "Net quantity: " & netQty.ToString()
        lblShortageValue.Text = "Net Value: " & netValue.ToString("$#,##0.00;-$#,##0.00;$0")

        If netValue < 0D Then
            lblShortageValue.ForeColor = Color.Crimson
        ElseIf netValue > 0D Then
            lblShortageValue.ForeColor = Color.RoyalBlue
        Else
            lblShortageValue.ForeColor = Color.ForestGreen
        End If
    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        If isInitializing Then Return

        If dtpDate.Value.Date > DateTime.Today Then
            MessageBox.Show("You cannot select a future date.", "Invalid Date",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpDate.Value = DateTime.Today
        End If
    End Sub

    Private Sub txtConductedBy_TextChanged(sender As Object, e As EventArgs) Handles txtConductedBy.TextChanged
        txtConductedBy.BackColor = Color.White
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilters()
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub dgvInventory_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles dgvInventory.CellValidating
        If e.RowIndex < 0 OrElse e.ColumnIndex <> dgvInventory.Columns("PhysicalQty").Index Then Return

        Dim input As String = Convert.ToString(e.FormattedValue).Trim()
        Dim qty As Integer

        If Not Integer.TryParse(input, qty) OrElse qty < 0 Then
            e.Cancel = True
            MessageBox.Show("Please enter a valid non-negative whole number for Physical inventory.",
                            "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub dgvInventory_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInventory.CellEndEdit
        If e.RowIndex < 0 OrElse e.ColumnIndex <> dgvInventory.Columns("PhysicalQty").Index Then Return

        Dim row As DataGridViewRow = dgvInventory.Rows(e.RowIndex)
        Dim qty As Integer
        If Integer.TryParse(Convert.ToString(row.Cells("PhysicalQty").Value), qty) Then
            row.Cells("PhysicalQty").Value = qty
        End If

        RecalculateRow(row)
        UpdateSummary()
    End Sub

    Private Sub btnAutoMatch_Click(sender As Object, e As EventArgs) Handles btnAutoMatch.Click
        Dim visibleCount As Integer = 0
        For Each row As DataGridViewRow In dgvInventory.Rows
            If Not row.IsNewRow AndAlso row.Visible Then visibleCount += 1
        Next

        If visibleCount = 0 Then
            MessageBox.Show("There are no displayed items to match.",
                            "Automatic Matching", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim confirm = MessageBox.Show(
            "Match Physical inventory with System balance for all " & visibleCount.ToString() & " displayed items?",
            "Automatic Matching",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirm <> DialogResult.Yes Then Return

        dgvInventory.EndEdit()

        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow OrElse Not row.Visible Then Continue For

            row.Cells("PhysicalQty").Value = row.Cells("SystemQty").Value
            RecalculateRow(row)
        Next

        UpdateSummary()
        MessageBox.Show("All displayed items have been matched.", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        dgvInventory.EndEdit()

        If String.IsNullOrWhiteSpace(txtConductedBy.Text) Then
            txtConductedBy.BackColor = Color.MistyRose
            MessageBox.Show("Please enter the Inventory Supervisor name.",
                            "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtConductedBy.Focus()
            Return
        End If

        Dim totalItems As Integer = 0
        Dim matchedCount As Integer = 0
        Dim surplusCount As Integer = 0
        Dim shortageCount As Integer = 0
        Dim netQty As Integer = 0
        Dim netValue As Decimal = 0D

        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow OrElse Not row.Visible Then Continue For

            Dim variance As Integer = 0
            Dim valueDiff As Decimal = 0D
            Integer.TryParse(Convert.ToString(row.Cells("DiscrepancyQty").Value), variance)
            Decimal.TryParse(Convert.ToString(row.Cells("DiscrepancyValue").Value), valueDiff)

            totalItems += 1
            netQty += variance
            netValue += valueDiff

            If variance = 0 Then
                matchedCount += 1
            ElseIf variance > 0 Then
                surplusCount += 1
            Else
                shortageCount += 1
            End If
        Next

        If totalItems = 0 Then
            MessageBox.Show("There are no items to reconcile.",
                            "Validation Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedSection As String = If(cmbCategory.SelectedItem IsNot Nothing,
                                           cmbCategory.SelectedItem.ToString(), "All Sections")

        Dim msg As String =
            "Date: " & dtpDate.Value.ToString("yyyy-MM-dd") & Environment.NewLine &
            "Supervisor: " & txtConductedBy.Text.Trim() & Environment.NewLine &
            "Section: " & selectedSection & Environment.NewLine & Environment.NewLine &
            "Total Items: " & totalItems.ToString() & Environment.NewLine &
            "Matched: " & matchedCount.ToString() & " | Surplus: " & surplusCount.ToString() & " | Shortage: " & shortageCount.ToString() & Environment.NewLine &
            "Net Quantity: " & netQty.ToString() & Environment.NewLine &
            "Net Value: " & netValue.ToString("$#,##0.00;-$#,##0.00;$0") & Environment.NewLine & Environment.NewLine &
            "Confirm and apply reconciliation?"

        If MessageBox.Show(msg, "Confirm Reconciliation",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        ' Commit reconciliation in memory: update SystemQty to match PhysicalQty
        For Each row As DataGridViewRow In dgvInventory.Rows
            If row.IsNewRow OrElse Not row.Visible Then Continue For

            row.Cells("SystemQty").Value = row.Cells("PhysicalQty").Value
            RecalculateRow(row)
        Next

        UpdateSummary()
        MessageBox.Show("Inventory reconciliation completed successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
