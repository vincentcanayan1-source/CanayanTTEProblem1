<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        TextBoxTrackTitle = New TextBox()
        TextBoxArtist = New TextBox()
        ComboBoxGenre = New ComboBox()
        TextBoxDuration = New TextBox()
        Buttonconnectsql = New Button()
        ButtonAdd = New Button()
        ButtonDelete = New Button()
        ButtonLoad = New Button()
        ButtonUpdate = New Button()
        DataGridView1 = New DataGridView()
        GroupBox1 = New GroupBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TextBoxTrackTitle
        ' 
        TextBoxTrackTitle.Location = New Point(127, 65)
        TextBoxTrackTitle.Name = "TextBoxTrackTitle"
        TextBoxTrackTitle.Size = New Size(100, 23)
        TextBoxTrackTitle.TabIndex = 0
        ' 
        ' TextBoxArtist
        ' 
        TextBoxArtist.Location = New Point(127, 94)
        TextBoxArtist.Name = "TextBoxArtist"
        TextBoxArtist.Size = New Size(100, 23)
        TextBoxArtist.TabIndex = 1
        ' 
        ' ComboBoxGenre
        ' 
        ComboBoxGenre.FormattingEnabled = True
        ComboBoxGenre.Items.AddRange(New Object() {"Pop", "Rock", "Jazz", "Hip-Hop"})
        ComboBoxGenre.Location = New Point(127, 123)
        ComboBoxGenre.Name = "ComboBoxGenre"
        ComboBoxGenre.Size = New Size(100, 23)
        ComboBoxGenre.TabIndex = 2
        ' 
        ' TextBoxDuration
        ' 
        TextBoxDuration.Location = New Point(127, 152)
        TextBoxDuration.Name = "TextBoxDuration"
        TextBoxDuration.Size = New Size(100, 23)
        TextBoxDuration.TabIndex = 3
        ' 
        ' Buttonconnectsql
        ' 
        Buttonconnectsql.Location = New Point(98, 20)
        Buttonconnectsql.Name = "Buttonconnectsql"
        Buttonconnectsql.Size = New Size(179, 39)
        Buttonconnectsql.TabIndex = 4
        Buttonconnectsql.Text = "Connect to Sql"
        Buttonconnectsql.UseVisualStyleBackColor = True
        ' 
        ' ButtonAdd
        ' 
        ButtonAdd.Location = New Point(331, 65)
        ButtonAdd.Name = "ButtonAdd"
        ButtonAdd.Size = New Size(92, 52)
        ButtonAdd.TabIndex = 5
        ButtonAdd.Text = "Add Track"
        ButtonAdd.UseVisualStyleBackColor = True
        ' 
        ' ButtonDelete
        ' 
        ButtonDelete.Location = New Point(233, 123)
        ButtonDelete.Name = "ButtonDelete"
        ButtonDelete.Size = New Size(92, 52)
        ButtonDelete.TabIndex = 6
        ButtonDelete.Text = "Delete"
        ButtonDelete.UseVisualStyleBackColor = True
        ' 
        ' ButtonLoad
        ' 
        ButtonLoad.Location = New Point(331, 123)
        ButtonLoad.Name = "ButtonLoad"
        ButtonLoad.Size = New Size(92, 52)
        ButtonLoad.TabIndex = 7
        ButtonLoad.Text = "Load Tracks"
        ButtonLoad.UseVisualStyleBackColor = True
        ' 
        ' ButtonUpdate
        ' 
        ButtonUpdate.Location = New Point(233, 65)
        ButtonUpdate.Name = "ButtonUpdate"
        ButtonUpdate.Size = New Size(92, 52)
        ButtonUpdate.TabIndex = 8
        ButtonUpdate.Text = "Update Track"
        ButtonUpdate.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(114, 181)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(309, 103)
        DataGridView1.TabIndex = 9
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveCaption
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(DataGridView1)
        GroupBox1.Controls.Add(ButtonUpdate)
        GroupBox1.Controls.Add(ButtonLoad)
        GroupBox1.Controls.Add(ButtonDelete)
        GroupBox1.Controls.Add(ButtonAdd)
        GroupBox1.Controls.Add(Buttonconnectsql)
        GroupBox1.Controls.Add(TextBoxDuration)
        GroupBox1.Controls.Add(ComboBoxGenre)
        GroupBox1.Controls.Add(TextBoxArtist)
        GroupBox1.Controls.Add(TextBoxTrackTitle)
        GroupBox1.Location = New Point(35, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(507, 337)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(62, 155)
        Label1.Name = "Label1"
        Label1.Size = New Size(53, 15)
        Label1.TabIndex = 10
        Label1.Text = "Duration"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(77, 126)
        Label2.Name = "Label2"
        Label2.Size = New Size(38, 15)
        Label2.TabIndex = 11
        Label2.Text = "Genre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(80, 97)
        Label3.Name = "Label3"
        Label3.Size = New Size(35, 15)
        Label3.TabIndex = 12
        Label3.Text = "Artist"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(86, 68)
        Label4.Name = "Label4"
        Label4.Size = New Size(29, 15)
        Label4.TabIndex = 13
        Label4.Text = "Title"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(615, 450)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TextBoxTrackTitle As TextBox
    Friend WithEvents TextBoxArtist As TextBox
    Friend WithEvents ComboBoxGenre As ComboBox
    Friend WithEvents TextBoxDuration As TextBox
    Friend WithEvents Buttonconnectsql As Button
    Friend WithEvents ButtonAdd As Button
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ButtonLoad As Button
    Friend WithEvents ButtonUpdate As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label

End Class
