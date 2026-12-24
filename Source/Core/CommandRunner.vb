' KOCH 3Dconnexion Keys - runs Alibre commands that have no keyboard shortcut
' (c) 2026 KOCH Engineering - MIT License
'
' 3DxWare can only send key strokes. For a function without a shortcut the add-on gives it an
' invisible key (F13-F24, with Ctrl/Shift/Alt - no normal keyboard has these keys). A low-level
' keyboard hook catches that key wherever it lands - also when 3Dconnexion's radial menu window has
' the focus - swallows it and clicks the command's ribbon button in the last active Alibre window.
' A message filter inside Alibre is the fallback if the hook cannot be installed.

Imports System.Collections.Generic
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class CommandRunner
        Implements IMessageFilter

        Private Const WM_KEYDOWN As Integer = &H100
        Private Const WM_KEYUP As Integer = &H101
        Private Const WM_SYSKEYDOWN As Integer = &H104
        Private Const WM_SYSKEYUP As Integer = &H105

        Private _map As New Dictionary(Of Keys, KeyFunction)
        Private ReadOnly _log As Action(Of String)
        ''' <summary>Told about every function a key runs (the use count).</summary>
        Public Pressed As Action(Of KeyFunction) = Sub(x)
                                                   End Sub

        Private _lastForm As Form
        Private ReadOnly _invoker As Control
        Private _hook As IntPtr = IntPtr.Zero
        Private ReadOnly _proc As LowLevelKeyboardProc   ' kept alive while the hook is installed

        Public Sub New(log As Action(Of String))
            _log = log
            _invoker = New Control()
            _invoker.CreateControl()
            Dim h = _invoker.Handle
            _proc = AddressOf HookProc
            Try
                Using p = Diagnostics.Process.GetCurrentProcess(), m = p.MainModule
                    _hook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(m.ModuleName), 0)
                End Using
            Catch ex As Exception
                _log("Keyboard hook failed: " & ex.Message)
            End Try
            If _hook = IntPtr.Zero Then _log("Keyboard hook not installed (error " & Marshal.GetLastWin32Error() & "); using the message filter only")
        End Sub

        ' The design window the user works in (set by the plug-in timer while an Alibre design window is active)
        Public Sub Track(f As Form)
            If f IsNot Nothing AndAlso Not f.IsDisposed Then _lastForm = f
        End Sub

        Public Sub Remove()
            If _hook <> IntPtr.Zero Then UnhookWindowsHookEx(_hook)
            _hook = IntPtr.Zero
            _invoker.Dispose()
        End Sub

        ' ---------------------------------------------------------------- low-level hook

        Private Const WH_KEYBOARD_LL As Integer = 13
        Private Delegate Function LowLevelKeyboardProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr

        <StructLayout(LayoutKind.Sequential)>
        Private Structure KBDLLHOOKSTRUCT
            Public vkCode As Integer
            Public scanCode As Integer
            Public flags As Integer
            Public time As Integer
            Public dwExtraInfo As IntPtr
        End Structure

        <DllImport("user32.dll", SetLastError:=True)>
        Private Shared Function SetWindowsHookEx(idHook As Integer, lpfn As LowLevelKeyboardProc, hMod As IntPtr, dwThreadId As Integer) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Private Shared Function UnhookWindowsHookEx(hhk As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")>
        Private Shared Function CallNextHookEx(hhk As IntPtr, nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function GetModuleHandle(name As String) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetAsyncKeyState(vKey As Integer) As Short
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetForegroundWindow() As IntPtr
        End Function
        <DllImport("user32.dll")>
        Private Shared Function GetWindowThreadProcessId(hWnd As IntPtr, ByRef pid As Integer) As Integer
        End Function

        Private ReadOnly _down As New HashSet(Of Integer)

        Private Function HookProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
            Try
                If nCode >= 0 Then
                    Dim k = Marshal.PtrToStructure(Of KBDLLHOOKSTRUCT)(lParam)
                    If k.vkCode >= Keys.F13 AndAlso k.vkCode <= Keys.F24 Then
                        Dim weGetIt = ForUs()
                        Dim msg = wParam.ToInt32()
                        Dim isDown = (msg = WM_KEYDOWN OrElse msg = WM_SYSKEYDOWN)
                        Dim mods As Keys = Keys.None
                        If GetAsyncKeyState(&H11) < 0 Then mods = mods Or Keys.Control
                        If GetAsyncKeyState(&H10) < 0 Then mods = mods Or Keys.Shift
                        If GetAsyncKeyState(&H12) < 0 Then mods = mods Or Keys.Alt
                        Dim f As KeyFunction = Nothing
                        Dim mapped = _map.TryGetValue(CType(k.vkCode, Keys) Or mods, f)
                        If isDown AndAlso Not _down.Contains(k.vkCode) Then
                            Dim line = "Key " & (CType(k.vkCode, Keys) Or mods).ToString() & " from 3DxWare -> " &
                                       If(f IsNot Nothing, "'" & f.Name & "'", "no function") & If(weGetIt, "", " (not for us)") & "; in front: " & FrontDescription()
                            _invoker.BeginInvoke(New MethodInvoker(Sub() _log(line)))
                        End If
                        If weGetIt AndAlso (mapped OrElse _down.Contains(k.vkCode)) Then
                            If isDown Then
                                If Not _down.Contains(k.vkCode) AndAlso f IsNot Nothing Then
                                    _down.Add(k.vkCode)
                                    Dim fn = f
                                    If Greeting.IsGreeting(fn) Then              ' the season greeting: its jingle, nothing else
                                        _invoker.BeginInvoke(New MethodInvoker(Sub() Greeting.Press(fn)))
                                        Return New IntPtr(1)
                                    End If
                                    KeySound.Play()
                                    _invoker.BeginInvoke(New MethodInvoker(Sub() Pressed(fn)))
                                    _invoker.BeginInvoke(New MethodInvoker(Sub() RunInLastWindow(fn)))
                                End If
                            Else
                                _down.Remove(k.vkCode)
                            End If
                            Return New IntPtr(1)     ' swallow: nobody else sees the invisible key
                        End If
                    End If
                End If
            Catch
            End Try
            Return CallNextHookEx(_hook, nCode, wParam, lParam)
        End Function

        ' Only when Alibre (this process) or 3Dconnexion's menu window is in front - not for a second Alibre
        Private Shared Function ForUs() As Boolean
            Try
                Dim pid As Integer
                GetWindowThreadProcessId(GetForegroundWindow(), pid)
                If pid = Diagnostics.Process.GetCurrentProcess().Id Then Return True
                Using p = Diagnostics.Process.GetProcessById(pid)
                    Return p.ProcessName.StartsWith("3Dx", StringComparison.OrdinalIgnoreCase)
                End Using
            Catch
                Return False
            End Try
        End Function

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Private Shared Function GetWindowText(h As IntPtr, sb As Text.StringBuilder, n As Integer) As Integer
        End Function

        ' the window in front and its program, for the log
        Private Shared Function FrontDescription() As String
            Try
                Dim h = GetForegroundWindow()
                Dim pid As Integer
                GetWindowThreadProcessId(h, pid)
                Using p = Diagnostics.Process.GetProcessById(pid)
                    ' Only Alibre's own window titles are logged; for any other program just its name, so the log
                    ' (and a problem report) never holds what the user has open elsewhere.
                    If pid <> Diagnostics.Process.GetCurrentProcess().Id Then Return p.ProcessName & " (title not logged)"
                    Dim t As New Text.StringBuilder(256)
                    GetWindowText(h, t, 256)
                    Return p.ProcessName & " '" & t.ToString() & "'"
                End Using
            Catch ex As Exception
                Return "? (" & ex.Message & ")"
            End Try
        End Function

        Private Sub RunInLastWindow(f As KeyFunction)
            Dim form As Form = Form.ActiveForm
            ' this add-on's own windows (settings, toast) are never where a command runs - the Alibre window behind them is
            If form Is Nothing OrElse form.GetType().Assembly Is GetType(CommandRunner).Assembly Then form = _lastForm
            If form Is Nothing OrElse form.IsDisposed Then
                _log("'" & f.Name & "': no Alibre window to run it in")
                Return
            End If
            Run(f, form)
        End Sub

        ''' <summary>Which invisible key runs which function (from Settings.HiddenKeys).</summary>
        Public Sub SetMap(settings As Settings, hidden As Dictionary(Of String, String))
            Dim m As New Dictionary(Of Keys, KeyFunction)
            For Each kv In hidden
                Dim f = settings.Find(kv.Key)
                If f Is Nothing Then Continue For
                Dim k = ToKeys(kv.Value)
                If k <> Keys.None Then m(k) = f
            Next
            _map = m
        End Sub

        Private Shared Function ToKeys(text As String) As Keys
            Dim k As Keys = Keys.None
            For Each p In text.ToUpperInvariant().Split("+"c)
                Select Case p
                    Case "CTRL" : k = k Or Keys.Control
                    Case "SHIFT" : k = k Or Keys.Shift
                    Case "ALT" : k = k Or Keys.Alt
                    Case Else
                        Dim n As Integer
                        If p.StartsWith("F") AndAlso Integer.TryParse(p.Substring(1), n) AndAlso n >= 13 AndAlso n <= 24 Then
                            k = k Or CType(Keys.F13 + (n - 13), Keys)
                        Else
                            Return Keys.None
                        End If
                End Select
            Next
            Return k
        End Function

        Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            If m.Msg <> WM_KEYDOWN AndAlso m.Msg <> WM_SYSKEYDOWN AndAlso m.Msg <> WM_KEYUP AndAlso m.Msg <> WM_SYSKEYUP Then Return False
            Dim vk = CInt(m.WParam.ToInt64() And &HFFFF)
            If vk < Keys.F13 OrElse vk > Keys.F24 Then Return False
            Dim f As KeyFunction = Nothing
            If Not _map.TryGetValue(CType(vk, Keys) Or Control.ModifierKeys, f) Then Return False
            Dim isDown = (m.Msg = WM_KEYDOWN OrElse m.Msg = WM_SYSKEYDOWN)
            Dim isRepeat = (m.LParam.ToInt64() And &H40000000L) <> 0
            If isDown AndAlso Not isRepeat Then
                Dim form As Form = Nothing
                Dim c = Control.FromChildHandle(m.HWnd)
                If c IsNot Nothing Then form = c.FindForm()
                If form Is Nothing Then form = Form.ActiveForm
                If form IsNot Nothing Then
                    Dim target = form
                    Dim fn = f
                    ' run after this key message is done, not inside it
                    form.BeginInvoke(New MethodInvoker(Sub() Run(fn, target)))
                End If
            End If
            Return True     ' Alibre never sees the invisible key
        End Function

        Private Enum RunAction
            ClickRibbon     ' the button on Alibre's ribbon - exactly what the user does
            TypeShortcut    ' the command's keyboard shortcut, typed into the Alibre window
            ClickHidden     ' Alibre's hidden menu item - last resort, often does nothing
            NotHere         ' nothing to do in this window
        End Enum

        ''' <summary>
        ''' How to run a function, in one fixed order:
        '''  1. its button on the ribbon, when shown and enabled (opens the dialog even with nothing selected - Harold);
        '''  2. its keyboard shortcut (a command that is not on the ribbon, a button that looks disabled for a moment like
        '''     Undo, another command with the same name like the 2D Sketch "Chamfer" in a part, or your own macro);
        '''  3. Alibre's hidden menu item, with a hint to pick the ribbon version;
        '''  4. otherwise: not available here.
        ''' </summary>
        Private Function Decide(f As KeyFunction, sc As String, item As Object, why As String, available As Boolean) As RunAction
            Dim hasKeys = Not String.IsNullOrWhiteSpace(sc) AndAlso ToSendKeys(sc) <> ""
            If item IsNot Nothing AndAlso available AndAlso AlibreCommands.IsOnRibbon(item) Then Return RunAction.ClickRibbon
            ' your own function (Edit functions…) with a shortcut is always typed - just as you would press it yourself,
            ' e.g. Alt+0 "Show reference geometry" from Alibre's right-click menu, which is on no ribbon (a user in Germany)
            Dim own = Not f.Id.StartsWith("alibre_") AndAlso String.IsNullOrEmpty(f.Command) ' not tied to a ribbon button
            If hasKeys AndAlso (item IsNot Nothing OrElse own OrElse Not KnownAlibreCommand(f)) Then Return RunAction.TypeShortcut
            If item IsNot Nothing AndAlso available Then Return RunAction.ClickHidden
            Return RunAction.NotHere
        End Function

        Private Sub Run(f As KeyFunction, form As Form)
            If Greeting.IsGreeting(f) Then          ' the season greeting: its jingle
                Greeting.Press(f)
                Return
            End If
            Try
                Dim item As Object = Nothing
                Dim candidates As New List(Of Form) From {form}
                If form.Owner IsNot Nothing Then candidates.Add(form.Owner)
                If form.MdiParent IsNot Nothing Then candidates.Add(form.MdiParent)
                For Each cf In candidates
                    item = AlibreCommands.FindItem(cf, f.Command, f.Name, f.Shortcut)
                    If item IsNot Nothing Then Exit For
                Next
                Dim why As String = If(item Is Nothing, "not in this window's ribbon", "")
                Dim available = item IsNot Nothing AndAlso AlibreCommands.Available(item, why)
                Dim where = " in '" & form.Text & "' (" & why & ")"
                ' no shortcut of its own: the one in Alibre's Keyboard Shortcuts table, if it has one there (set by the
                ' user, or by "Alibre shortcuts…" in the settings) - e.g. Edit Part/Subassembly, only in a right-click menu
                Dim sc = f.Shortcut
                If String.IsNullOrWhiteSpace(sc) AndAlso item IsNot Nothing AndAlso Not AlibreCommands.IsOnRibbon(item) Then
                    Try
                        sc = AlibreShortcuts.Lookup(AlibreShortcuts.Resolve(AlibreCommands.TagOf(item), If(String.IsNullOrWhiteSpace(f.Command), f.Name, f.Command)))
                        If sc <> "" Then where &= " - shortcut from Alibre's Keyboard Shortcuts"
                    Catch
                    End Try
                End If
                Select Case Decide(f, sc, item, why, available)
                    Case RunAction.ClickRibbon
                        AlibreCommands.Click(item)
                        Dim via = AlibreCommands.CaptionOf(item)
                        _log("Ran '" & f.Name & "'" & If(via <> "" AndAlso Not String.Equals(via, f.Name, StringComparison.OrdinalIgnoreCase), " via ribbon '" & via & "'", "") & where)
                    Case RunAction.TypeShortcut
                        TypeLater(form, sc)
                        _log("Typed " & sc & " for '" & f.Name & "'" & where)
                    Case RunAction.ClickHidden
                        AlibreCommands.Click(item)
                        _log("Ran hidden menu item '" & f.Name & "'" & where)
                        Toast.Show(f.Name & " is only in Alibre's right-click menu – give it a shortcut: 3Dconnexion Keys > Settings… > Alibre shortcuts…")
                    Case Else
                        _log("'" & f.Name & "' is not available" & where)
                        Toast.Show(f.Name & " is not available here")
                End Select
            Catch ex As Exception
                _log("Run '" & f.Name & "' failed: " & ex.Message & " – " & If(ex.InnerException, ex).ToString())
                Toast.Show(f.Name & " could not be run here – pick the version on Alibre's ribbon")
            End Try
        End Sub

        ' activate the Alibre window, wait until the radial menu has closed and the keys that fired us are up, then type.
        ' Before 0.14 it always waited 150 ms. Now it looks every 10 ms and types as soon as Alibre's window is in front
        ' and 3DxWare has let go of the invisible key and its Ctrl/Shift/Alt (those would mix into our shortcut) -
        ' at most 300 ms (Henrik 2026-12-19: "bliver det ikke hurtigere?").
        Private Sub TypeLater(form As Form, shortcut As String)
            Try
                form.Activate()
            Catch
            End Try
            Dim started = Diagnostics.Stopwatch.StartNew()
            Dim t As New Timer With {.Interval = 10}
            AddHandler t.Tick, Sub()
                                   Dim ready = ReadyToType(form)
                                   If Not ready AndAlso started.ElapsedMilliseconds < 300 Then Return
                                   t.Stop()
                                   t.Dispose()
                                   Try
                                       If Not form.IsDisposed Then form.Activate()
                                       PressLikeAPerson(shortcut)
                                       _log("  typed after " & started.ElapsedMilliseconds & " ms" & If(ready, "", " (waited the most)"))
                                   Catch ex As Exception
                                       _log("Typing " & shortcut & " failed: " & ex.Message)
                                   End Try
                               End Sub
            t.Start()
        End Sub

        ' Alibre's window in front, and no Ctrl/Shift/Alt or F13-F24 held down (by 3DxWare, or still by the user)
        Private Shared Function ReadyToType(form As Form) As Boolean
            Try
                ' a window of Alibre in front (not 3DxWare's radial menu) - any of Alibre's, it gets the keys either way
                If form.IsDisposed Then Return False
                Dim pid As Integer
                GetWindowThreadProcessId(GetForegroundWindow(), pid)
                If pid <> Diagnostics.Process.GetCurrentProcess().Id Then Return False
                For Each vk In {&H10, &H11, &H12}
                    If GetAsyncKeyState(vk) < 0 Then Return False
                Next
                For vk = CInt(Keys.F13) To CInt(Keys.F24)
                    If GetAsyncKeyState(vk) < 0 Then Return False
                Next
                Return True
            Catch
                Return False
            End Try
        End Function

        <DllImport("user32.dll")> Private Shared Sub keybd_event(vk As Byte, scan As Byte, flags As Integer, extra As IntPtr)
        End Sub
        <DllImport("user32.dll")> Private Shared Function MapVirtualKey(code As UInteger, mapType As UInteger) As UInteger
        End Function

        ' Press a shortcut the way a person does: modifiers down, key down, key up, and the modifiers released a moment
        ' later. Sending it all at once (SendKeys) works in the Design Explorer, but Alibre's 3D view then misses Alt
        ' (measured 2026-12-06 with Alt+0 "Show Reference Geometry": SendKeys → beep in the 3D view, held Alt → works).
        Private Shared Sub PressLikeAPerson(shortcut As String)
            Dim mods As New List(Of Keys), key As Keys = Keys.None
            If Not ParseShortcut(shortcut, mods, key) Then
                SendKeys.Send(ToSendKeys(shortcut))   ' fallback, never seen with Alibre's shortcuts
                Return
            End If
            For Each m In mods : KeyEvent(m, False) : Next
            Threading.Thread.Sleep(30)
            KeyEvent(key, False)
            Threading.Thread.Sleep(30)
            KeyEvent(key, True)
            Dim t As New Timer With {.Interval = 100}
            AddHandler t.Tick, Sub()
                                   t.Stop()
                                   t.Dispose()
                                   For k = mods.Count - 1 To 0 Step -1 : KeyEvent(mods(k), True) : Next
                               End Sub
            t.Start()
        End Sub

        Private Shared Sub KeyEvent(k As Keys, up As Boolean)
            Dim vk = CByte(CInt(k) And &HFF)
            Dim extended = k = Keys.Insert OrElse k = Keys.Delete OrElse k = Keys.Home OrElse k = Keys.End OrElse
                           k = Keys.PageUp OrElse k = Keys.PageDown OrElse k = Keys.Up OrElse k = Keys.Down OrElse
                           k = Keys.Left OrElse k = Keys.Right
            Dim flags = If(up, 2, 0) Or If(extended, 1, 0)
            keybd_event(vk, CByte(MapVirtualKey(vk, 0) And &HFF), flags, IntPtr.Zero)
        End Sub

        Friend Shared Function ParseShortcut(shortcut As String, mods As List(Of Keys), ByRef key As Keys) As Boolean
            key = Keys.None
            If String.IsNullOrWhiteSpace(shortcut) Then Return False
            Dim parts = shortcut.ToUpperInvariant().Split("+"c)
            For i = 0 To parts.Length - 1
                Dim p = parts(i).Trim()
                Select Case p
                    Case "CTRL", "CONTROL" : mods.Add(Keys.ControlKey)
                    Case "ALT" : mods.Add(Keys.Menu)
                    Case "SHIFT" : mods.Add(Keys.ShiftKey)
                    Case "" : If i = parts.Length - 1 Then key = Keys.Oemplus
                    Case "ENTER" : key = Keys.Enter
                    Case "ESC" : key = Keys.Escape
                    Case "DELETE", "DEL" : key = Keys.Delete
                    Case "BACKSPACE" : key = Keys.Back
                    Case "TAB" : key = Keys.Tab
                    Case "SPACE" : key = Keys.Space
                    Case "INSERT", "INS" : key = Keys.Insert
                    Case "HOME" : key = Keys.Home
                    Case "END" : key = Keys.End
                    Case "PGUP" : key = Keys.PageUp
                    Case "PGDN" : key = Keys.PageDown
                    Case "UP" : key = Keys.Up
                    Case "DOWN" : key = Keys.Down
                    Case "LEFT" : key = Keys.Left
                    Case "RIGHT" : key = Keys.Right
                    Case Else
                        If p.Length = 1 AndAlso ((p(0) >= "A"c AndAlso p(0) <= "Z"c) OrElse (p(0) >= "0"c AndAlso p(0) <= "9"c)) Then
                            key = CType(AscW(p(0)), Keys)
                        ElseIf p.Length >= 2 AndAlso p(0) = "F"c AndAlso Integer.TryParse(p.Substring(1), Nothing) Then
                            Dim n = Integer.Parse(p.Substring(1))
                            If n < 1 OrElse n > 24 Then Return False
                            key = CType(CInt(Keys.F1) + n - 1, Keys)
                        Else
                            Return False
                        End If
                End Select
            Next
            Return key <> Keys.None
        End Function

        ' Is this one of Alibre's ribbon commands (seen in any window)? Then typing its shortcut won't help either.
        Private Shared Function KnownAlibreCommand(f As KeyFunction) As Boolean
            If Not String.IsNullOrWhiteSpace(f.Command) Then Return True
            ' a command for a window type (Part, Assembly, Sketch, Drawing) is Alibre's own; own scripts are "General"
            If Contexts.All.Contains(f.Category) Then Return True
            Try
                Dim sc = If(f.Shortcut, "").Trim().ToUpperInvariant()
                For Each c In AlibreCommands.ScanCached()
                    If String.Equals(c.Caption, f.Name.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
                    If sc <> "" AndAlso c.Shortcut = sc Then Return True
                Next
            Catch
            End Try
            Return False
        End Function

        ' "CTRL+ALT+B" -> "^%b" for SendKeys
        Private Shared Function ToSendKeys(shortcut As String) As String
            Dim mods = ""
            Dim key = ""
            Dim parts = shortcut.ToUpperInvariant().Split("+"c)
            For i = 0 To parts.Length - 1
                Dim p = parts(i).Trim()
                Select Case p
                    Case "CTRL", "CONTROL" : mods &= "^"
                    Case "ALT" : mods &= "%"
                    Case "SHIFT" : mods &= "+"
                    Case "" : If i = parts.Length - 1 Then key = "{+}"
                    Case "ENTER" : key = "{ENTER}"
                    Case "ESC" : key = "{ESC}"
                    Case "DELETE" : key = "{DEL}"
                    Case "BACKSPACE" : key = "{BS}"
                    Case "TAB" : key = "{TAB}"
                    Case "SPACE" : key = " "
                    Case "INSERT" : key = "{INS}"
                    Case "HOME", "END", "PGUP", "PGDN", "UP", "DOWN", "LEFT", "RIGHT" : key = "{" & p & "}"
                    Case Else
                        If p.Length > 1 AndAlso p(0) = "F"c Then
                            key = "{" & p & "}"
                        ElseIf p.Length = 1 AndAlso "+^%~(){}[]".Contains(p) Then
                            key = "{" & p & "}"
                        Else
                            key = p.ToLowerInvariant()
                        End If
                End Select
            Next
            If key = "" Then Return ""
            Return mods & key
        End Function
    End Class

End Namespace
