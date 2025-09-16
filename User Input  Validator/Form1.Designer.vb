<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtAge = New System.Windows.Forms.TextBox()
        Me.btnCheckAge = New System.Windows.Forms.Button()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtAge
        '
        Me.txtAge.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.txtAge.Location = New System.Drawing.Point(74, 90)
        Me.txtAge.Multiline = True
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Size = New System.Drawing.Size(272, 30)
        Me.txtAge.TabIndex = 1
        '
        'btnCheckAge
        '
        Me.btnCheckAge.Location = New System.Drawing.Point(74, 227)
        Me.btnCheckAge.Name = "btnCheckAge"
        Me.btnCheckAge.Size = New System.Drawing.Size(78, 32)
        Me.btnCheckAge.TabIndex = 2
        Me.btnCheckAge.Text = "Button1"
        Me.btnCheckAge.UseVisualStyleBackColor = True
        '
        'lblResult
        '
        Me.lblResult.BackColor = System.Drawing.SystemColors.ControlDark
        Me.lblResult.Location = New System.Drawing.Point(74, 153)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(272, 42)
        Me.lblResult.TabIndex = 3
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(406, 358)
        Me.Controls.Add(Me.lblResult)
        Me.Controls.Add(Me.btnCheckAge)
        Me.Controls.Add(Me.txtAge)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtAge As TextBox
    Friend WithEvents btnCheckAge As Button
    Friend WithEvents lblResult As Label
End Class
