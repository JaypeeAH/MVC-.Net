Imports System.Data
Imports System.Runtime.CompilerServices
Imports Microsoft.Data.SqlClient

Class MainWindow

    Dim connectionString As String = "Data Source=10.49.39.67;Integrated Security=False; TrustServerCertificate=True;Initial Catalog=RPA_PROCUREMENT;User ID=SA-PROCUREMENT;Password=sa.p21Sgkl!s1m;"
    Dim conn As SqlConnection = New SqlConnection(connectionString)
    Dim comm As SqlCommand
    Dim query As String
    Dim dr As SqlDataReader
    Private Sub btnAdd_Click(sender As Object, e As RoutedEventArgs) Handles btnAdd.Click
        lstNames.Items.Clear()
        If txtName.Text <> "" Then


        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As RoutedEventArgs) Handles btnSearch.Click


        Dim dt As DataTable
        dt = SelectAll()

        For Each itm In dt.Rows
            lstNames.Items.Add(itm(1).ToString())
        Next

    End Sub


    Function SelectAll() As DataTable


        comm = New SqlCommand
        query = "SELECT * FROM refusers"

        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Open()

            Using myCommand As New SqlDataAdapter(query, conn)
                Using dtSet As New DataSet
                    myCommand.Fill(dtSet)
                    Return dtSet.Tables(0)
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Connection Fail" & ex.Message)
        Finally
            conn.Close()
            comm.Dispose()
        End Try


    End Function

    Private Sub btnSearchID_Click(sender As Object, e As RoutedEventArgs) Handles btnSearchID.Click
        ' Search by user ID from txtUserID
        If IsNumeric(txtUserID.Text) Then
            Dim id As Integer = Convert.ToInt32(txtUserID.Text)
            Dim userEid As String = SelectItem(id)
            If String.IsNullOrEmpty(userEid) Then
                MessageBox.Show("User not found.", "Search", MessageBoxButton.OK, MessageBoxImage.Information)
            Else
                txtName.Text = userEid
                ' Optionally populate email
                Dim email As String = GetUserById(id)
                txtEmail.Text = email
            End If
        Else
            MessageBox.Show("Please enter a valid numeric User ID.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning)
        End If

    End Sub


    Function SelectItem(ByVal userid As Integer) As String

        query = "SELECT * FROM REFUSERS WHERE USERID = @userid"
        comm = New SqlCommand(query, conn)
        comm.CommandType = CommandType.Text
        comm.Parameters.Clear()
        comm.Parameters.AddWithValue("@userid", userid)

        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Open()
            dr = comm.ExecuteReader()

            If dr IsNot Nothing AndAlso dr.Read() Then
                Return dr("eid").ToString()
            Else
                Return String.Empty
            End If
        Catch ex As Exception
            MessageBox.Show("Query failed: " & ex.Message)
            Return String.Empty
        Finally
            If dr IsNot Nothing Then
                dr.Close()
                dr = Nothing
            End If

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            If comm IsNot Nothing Then
                comm.Dispose()
            End If
        End Try

    End Function

    Private Sub btnInsert_Click(sender As Object, e As RoutedEventArgs) Handles btnInsert.Click

        ' Insert new record using values from txtName (EID) and txtEmail
        If String.IsNullOrWhiteSpace(txtName.Text) Or String.IsNullOrWhiteSpace(txtEmail.Text) Then
            MessageBox.Show("Please provide both Name (EID) and Email.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        Dim result As String = InsertData(txtName.Text.Trim(), txtEmail.Text.Trim())

        If result = "Success" Then
            MessageBox.Show("Record inserted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)

            ' Clear inputs
            txtName.Text = String.Empty
            txtEmail.Text = String.Empty

            ' Refresh list
            Try
                lstNames.Items.Clear()
                Dim dt As DataTable = SelectAll()
                For Each itm As DataRow In dt.Rows
                    lstNames.Items.Add(itm(1).ToString())
                Next
            Catch ex As Exception
                ' If refresh fails, just ignore or notify
                MessageBox.Show("Refresh failed: " & ex.Message)
            End Try
        Else
            MessageBox.Show("Insert failed: " & result, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
        End If

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As RoutedEventArgs) Handles btnEdit.Click
        If Not IsNumeric(txtUserID.Text) Then
            MessageBox.Show("Please enter a valid User ID to edit.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        Dim id As Integer = Convert.ToInt32(txtUserID.Text)
        If String.IsNullOrWhiteSpace(txtName.Text) Or String.IsNullOrWhiteSpace(txtEmail.Text) Then
            MessageBox.Show("Please provide both Name (EID) and Email.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        Dim result As String = EditData(id, txtName.Text.Trim(), txtEmail.Text.Trim())
        If result = "Success" Then
            MessageBox.Show("Record updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
        Else
            MessageBox.Show("Update failed: " & result, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As RoutedEventArgs) Handles btnDelete.Click
        If Not IsNumeric(txtUserID.Text) Then
            MessageBox.Show("Please enter a valid User ID to delete.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        Dim id As Integer = Convert.ToInt32(txtUserID.Text)
        If MessageBox.Show("Are you sure you want to delete User ID " & id & "?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) = MessageBoxResult.Yes Then
            Dim result As String = DeleteData(id)
            If result = "Success" Then
                MessageBox.Show("Record deleted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information)
                ' Clear fields
                txtUserID.Text = String.Empty
                txtName.Text = String.Empty
                txtEmail.Text = String.Empty
            Else
                MessageBox.Show("Delete failed: " & result, "Error", MessageBoxButton.OK, MessageBoxImage.Error)
            End If
        End If
    End Sub

    Function GetUserById(ByVal userid As Integer) As String
        ' Return email for given userid
        query = "SELECT EMAIL FROM REFUSERS WHERE USERID = @userid"
        comm = New SqlCommand(query, conn)
        comm.Parameters.Clear()
        comm.Parameters.AddWithValue("@userid", userid)

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            dr = comm.ExecuteReader()
            If dr IsNot Nothing AndAlso dr.Read() Then
                Return If(IsDBNull(dr("EMAIL")), String.Empty, dr("EMAIL").ToString())
            End If
            Return String.Empty
        Catch ex As Exception
            Return String.Empty
        Finally
            If dr IsNot Nothing Then dr.Close()
            If conn.State = ConnectionState.Open Then conn.Close()
            If comm IsNot Nothing Then comm.Dispose()
        End Try
    End Function

    Function EditData(ByVal userid As Integer, ByVal EID As String, ByVal email As String) As String
        Try
            query = "UPDATE REFUSERS SET EID = @EID, EMAIL = @EMAIL WHERE USERID = @userid"
            comm = New SqlCommand(query, conn)
            comm.Parameters.Clear()
            comm.Parameters.AddWithValue("@EID", EID)
            comm.Parameters.AddWithValue("@EMAIL", email)
            comm.Parameters.AddWithValue("@userid", userid)

            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim rows As Integer = comm.ExecuteNonQuery()
            If rows > 0 Then
                Return "Success"
            Else
                Return "No rows updated"
            End If
        Catch ex As Exception
            Return ex.Message
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            If comm IsNot Nothing Then comm.Dispose()
        End Try
    End Function

    Function DeleteData(ByVal userid As Integer) As String
        Try
            query = "DELETE FROM REFUSERS WHERE USERID = @userid"
            comm = New SqlCommand(query, conn)
            comm.Parameters.Clear()
            comm.Parameters.AddWithValue("@userid", userid)

            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim rows As Integer = comm.ExecuteNonQuery()
            If rows > 0 Then
                Return "Success"
            Else
                Return "No rows deleted"
            End If
        Catch ex As Exception
            Return ex.Message
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            If comm IsNot Nothing Then comm.Dispose()
        End Try
    End Function


    Function InsertData(ByVal EID As String, ByVal email As String) As String


        Try

            comm = New SqlCommand
            query = "INSERT INTO REFUSERS (EID, EMAIL) VALUES (@EID, @EMAIL) "

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            With comm
                .Connection = conn
                .CommandType = CommandType.Text
                .CommandText = query
                .Parameters.Clear()
                .Parameters.AddWithValue("@EID", EID)
                .Parameters.AddWithValue("@EMAIL", email)
            End With
            conn.Open()
            comm.ExecuteNonQuery()

            InsertData = "Success"

        Catch ex As Exception

            InsertData = ex.Message


        Finally
            If dr IsNot Nothing Then
                dr.Close()
                dr = Nothing
            End If

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            If comm IsNot Nothing Then
                comm.Dispose()
            End If

        End Try


    End Function



End Class
