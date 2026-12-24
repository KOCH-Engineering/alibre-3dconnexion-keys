' KOCH 3Dconnexion Keys - entry point called by the loader add-on
' (c) 2026 KOCH Engineering - MIT License
'
' The loader (Koch3DconnexionKeys.dll) reads this assembly into memory, so the file is never
' locked and can be replaced while Alibre Design is running ("Reload" in the menu).

Imports System.Collections.Generic
Imports System.IO
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class Plugin
        Implements IDisposable

        Private ReadOnly _installFolder As String
        Private ReadOnly _getContext As Func(Of String)
        Private ReadOnly _log As Action(Of String)
        Private ReadOnly _timer As Timer
        Private _settings As Settings
        Private _applied As String = ""
        Private ReadOnly _runner As CommandRunner
        Private _hidden As New Dictionary(Of String, String)

        Public Shared Property AddOnFolder As String = ""

        Public Shared ReadOnly Property Version As String
            Get
                Return GetType(Plugin).Assembly.GetName().Version.ToString(3)
            End Get
        End Property

        ''' <param name="getContext">Returns "Part", "Assembly", "Sketch", "Drawing" or "" for the active Alibre window.</param>
        Public Sub New(installFolder As String, getContext As Func(Of String), log As Action(Of String))
            Me.New(installFolder, getContext, log, Nothing)
        End Sub

        ''' <param name="reloadIt">From loader 1.0: lets an update installed while Alibre runs take effect at once.</param>
        Public Sub New(installFolder As String, getContext As Func(Of String), log As Action(Of String), reloadIt As Action)
            _installFolder = installFolder
            AddOnFolder = installFolder
            _getContext = getContext
            _log = log
            AlibreShortcuts.Log = log
            KeySound.Log = log
            Diag.Log = log
            _reloadIt = reloadIt
            ' before 0.11 the settings were in ...\Koch Engineering\SpaceMouse and the log in ...\KochSpaceMouse
            Migration.Run("SpaceMouse", "KochSpaceMouse", "Koch3DconnexionKeys", Nothing, log)
            _settings = Settings.Load(installFolder)
            Dim rotated = LogFile.KeepSmall()
            _log("Core " & Version & " loaded; " & _settings.Functions.Count & " functions")
            If rotated <> "" Then _log(rotated)
            _runner = New CommandRunner(log)
            _runner.Pressed = Sub(f)
                                  Try
                                      Usage.Add(If(_applied <> "", _applied, _lastMode), f.Id)
                                  Catch
                                  End Try
                              End Sub
            UpdateRunner()
            Application.AddMessageFilter(_runner)
            _timer = New Timer With {.Interval = 500}
            AddHandler _timer.Tick, AddressOf OnTick
            _timer.Start()
            WatchCoreFile()
            Try
                Updater.Start("3Dconnexion Keys", "alibre-3dconnexion-keys", "KOCH-3Dconnexion-Keys-Setup-", Version, log, 50000, IO.Path.Combine(installFolder, "Koch3DconnexionKeys.ico"), _reloadIt)
            Catch
            End Try
            Try
                ReportUpload.SendKeptLater("3Dconnexion Keys", log, 90000)   ' reports that could not be sent before
            Catch
            End Try
        End Sub

        Private ReadOnly _reloadIt As Action
        Private _lastMode As String = ""

        ' A new core installed while Alibre runs (installer /S /HOT, or by hand): reload it by itself - no need to
        ' click a reload menu item (Henrik 2026-12-19; the item was removed in 0.15.0). The file is compared by its hash, so a test build with the same
        ' version number counts too. Not while one of the add-on's windows is open.
        Private _coreHash As String = ""
        Private _coreWatch As IO.FileSystemWatcher
        Private _coreChangedAt As DateTime = DateTime.MinValue
        Private _reloading As Boolean

        Private ReadOnly Property CoreFile As String
            Get
                Return IO.Path.Combine(_installFolder, "Koch3DconnexionKeys.Core.dll")
            End Get
        End Property

        Private Function HashOf(file As String) As String
            Try
                Using sha = Security.Cryptography.SHA256.Create(), fs = New IO.FileStream(file, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite Or IO.FileShare.Delete)
                    Return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "")
                End Using
            Catch
                Return ""
            End Try
        End Function

        Private Sub WatchCoreFile()
            If _reloadIt Is Nothing Then Return
            Try
                _coreHash = HashOf(CoreFile)
                _coreWatch = New IO.FileSystemWatcher(_installFolder, "Koch3DconnexionKeys.Core.dll") With {
                    .NotifyFilter = IO.NotifyFilters.LastWrite Or IO.NotifyFilters.Size Or IO.NotifyFilters.FileName}
                Dim changed As IO.FileSystemEventHandler = Sub(s, e) _coreChangedAt = DateTime.Now
                AddHandler _coreWatch.Changed, changed
                AddHandler _coreWatch.Created, changed
                AddHandler _coreWatch.Renamed, Sub(s, e) _coreChangedAt = DateTime.Now
                _coreWatch.EnableRaisingEvents = True
            Catch ex As Exception
                _log("Watching the core file failed: " & ex.Message)
            End Try
        End Sub

        ' from the timer: 2 s after the last change, when no window of the add-on is open
        Private Sub ReloadIfCoreChanged()
            If _reloading OrElse _coreChangedAt = DateTime.MinValue OrElse _reloadIt Is Nothing Then Return
            If (DateTime.Now - _coreChangedAt).TotalSeconds < 2 Then Return
            For Each f As Form In Application.OpenForms
                If f.GetType().Assembly Is GetType(Plugin).Assembly AndAlso f.Visible Then Return
            Next
            _coreChangedAt = DateTime.MinValue
            Dim now = HashOf(CoreFile)
            If now = "" OrElse now = _coreHash Then Return
            _reloading = True
            _log("A new core was installed - reloading by itself")
            Dim reload = _reloadIt
            ' not from inside this core's own timer tick: the reload disposes this core
            Dim t As New Timer With {.Interval = 50}
            AddHandler t.Tick, Sub()
                                   t.Stop()
                                   t.Dispose()
                                   Try
                                       reload()
                                   Catch ex As Exception
                                       _log("Reload failed: " & ex.Message)
                                   End Try
                               End Sub
            t.Start()
        End Sub

        Private _designTicks As Integer
        Private _sketchLogged As Boolean?
        Private _sketchStateLogged As String = ""
        Private _sketchMissingLogged As Boolean
        Private _prewarmed As Boolean

        ' ---------------------------------------------------------------- season greeting invitation (GreetingBubble.vb)

        ''' <summary>The mode to write the keys for now - also while the settings window is open (its preview clears _applied).</summary>
        Private Function ModeNow() As String
            If _applied <> "" Then Return _applied
            If _lastMode <> "" Then Return _lastMode
            Return "Part"
        End Function

        Private _bubbleTicks As Integer
        Private _bubbleShown As Boolean

        ''' <summary>The greeting the speech bubble is for now: Christmas until 29 December, then New Year, and the mark
        ''' it gets in GreetingOffered ("Christmas2026", "NewYear2027"); "" outside the season.</summary>
        Private Function OfferKind(ByRef mark As String) As String
            Dim d = Date.Today
            mark = ""
            If Not Greeting.InSeason(d) Then Return ""
            Dim kind = If(Greeting.IsNewYearTime(d), Greeting.NewYear, Greeting.Christmas)
            mark = kind & If(kind = Greeting.NewYear AndAlso d.Month = 12, d.Year + 1, d.Year)
            Return kind
        End Function

        Private Sub MarkOffered(mark As String)
            _settings.GreetingOffered = String.Join(",", (If(_settings.GreetingOffered, "")).Split({","c}, StringSplitOptions.RemoveEmptyEntries).Concat({mark}))
            _settings.Save()
        End Sub

        ''' <summary>Shows the speech bubble for a greeting (also from Settings > "Bubble").</summary>
        Private Sub ShowBubble(kind As String, Optional turnedOn As Action(Of String) = Nothing)
            Try
                Dim hasEnterprise = False, hasKeyboard = False
                DxWareProfile.DetectDevices(hasEnterprise, hasKeyboard)
                Dim bubble As New GreetingBubble(kind, Form.ActiveForm, hasEnterprise)
                AddHandler bubble.TryIt, Sub()
                                             _settings.Greeting = kind
                                             _settings.Save()
                                             UpdateRunner()
                                             WriteProfile(_settings, _hidden, ModeNow(), "")
                                             Greeting.RaiseChanged(kind)
                                             _log("Season greeting: '" & kind & "' turned on from the speech bubble")
                                             turnedOn?.Invoke(kind)
                                         End Sub
                bubble.Show()
                _log("Season greeting: speech bubble shown (" & kind & ")")
            Catch ex As Exception
                _log("Season greeting bubble failed: " & ex.Message)
            End Try
        End Sub

        ''' <summary>Every tick: about 20 s after a design window is in front, once per greeting. Someone who has the
        ''' greeting on already knows it - that counts as offered, so the bubble never comes after they turn it off.</summary>
        Private Sub MaybeOfferGreeting(ctx As String)
            If _bubbleShown OrElse ctx = "" Then Return
            _bubbleTicks += 1
            If _bubbleTicks < 40 Then Return              ' 40 ticks of 0.5 s
            _bubbleShown = True
            Dim mark = ""
            Dim kind = OfferKind(mark)
            If kind = "" OrElse (If(_settings.GreetingOffered, "")).Split(","c).Contains(mark) Then Return
            Try
                If Greeting.Active(_settings.Greeting) <> "" Then
                    MarkOffered(mark)
                    _log("Season greeting: no speech bubble - the " & _settings.Greeting & " greeting is on already")
                    Return
                End If
                MarkOffered(mark)                          ' offered once, whatever the user does with it
                ShowBubble(kind)
            Catch ex As Exception
                _log("Season greeting bubble failed: " & ex.Message)
            End Try
        End Sub

        Private Sub OnTick(sender As Object, e As EventArgs)
            ReloadIfCoreChanged()
            If _reloading Then Return
            If _applied <> "" Then _lastMode = _applied
            Usage.SaveSometimes()
            Dim ctx As String = ""
            Try
                ctx = _getContext()
            Catch
            End Try
            MaybeOfferGreeting(ctx)
            ' read Alibre's command list in the background ~5 s after the first design window, so the dialog opens fast
            If Not _prewarmed AndAlso ctx <> "" Then
                _designTicks += 1
                If _designTicks >= 10 Then
                    _prewarmed = True
                    Try
                        Dim found = AlibreCommands.ScanCached()
                        _log("Pre-read " & found.Count & " Alibre commands: " & String.Join("; ", AlibreCommands.LastReport.Where(Function(l) l.StartsWith("Scan took") OrElse l.StartsWith("Commands found"))))
                        Dim linked = BuiltInNames.TieToAlibre(_settings, found) + BuiltInNames.MergeCopies(_settings)
                        _log("Alibre language setting: '" & BuiltInNames.AlibreLanguage() & "'")
                        Dim renamed = BuiltInNames.Localize(_settings, found)
                        If renamed = 0 Then _log("Ribbon names: none taken - " & BuiltInNames.LastWhy)
                        Dim synced = BuiltInNames.SyncRibbonNames(_settings, found)
                        If synced > 0 Then
                            _settings.Save()
                            _log("Names: " & synced & " of your functions now use the name on Alibre's ribbon")
                        End If
                        If linked > 0 AndAlso renamed = 0 Then _settings.Save()
                        If renamed > 0 Then
                            _settings.Save()
                            _log("Names: " & renamed & " built-in functions now have the names of your Alibre's language")
                        End If
                    Catch ex As Exception
                        _log("Pre-read failed: " & ex.Message)
                    End Try
                    ' shortcuts the add-on gave in Alibre and Alibre no longer has (new Alibre version = new profile):
                    ' the keys for those commands would do nothing - offer to give them back (Henrik 2026-12-19)
                    Try
                        Dim missing = AlibreShortcuts.MissingGiven()
                        If missing.Count > 0 Then
                            _log("Alibre shortcuts: " & missing.Count & " given by the add-on are gone from Alibre: " & String.Join(", ", missing.Keys))
                            Dim r = MessageBox.Show("Alibre no longer has " & missing.Count & " keyboard shortcut" & If(missing.Count = 1, "", "s") &
                                                    " that 3Dconnexion Keys gave - perhaps after an Alibre update:" & vbCrLf & vbCrLf &
                                                    String.Join(vbCrLf, missing.Take(15).Select(Function(kv) "   " & AlibreShortcuts.CommandName(kv.Key) & "  –  " & KeyStroke.FromKeys(kv.Value))) &
                                                    If(missing.Count > 15, vbCrLf & "   …", "") & vbCrLf & vbCrLf &
                                                    "Keys with these commands do nothing without them. Give them back?" & vbCrLf &
                                                    "(No: they are forgotten - give them again in 3Dconnexion Keys > Settings… > Alibre shortcuts… if you want.)",
                                                    "3Dconnexion Keys", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                            If r = DialogResult.Yes Then
                                _log("Alibre shortcuts: gave " & AlibreShortcuts.Restore(missing) & " back")
                            Else
                                AlibreShortcuts.Forget(missing.Keys)
                                _log("Alibre shortcuts: the user didn't want them back - forgotten")
                            End If
                        End If
                    Catch ex As Exception
                        _log("Alibre shortcuts check failed: " & ex.Message)
                    End Try
                End If
            End If
            ' Only an Alibre window in front tells the mode. With another program in front - also 3Dconnexion's own
            ' radial menu window - or this add-on's dialog, keep the current layout: the sketch check can't see the
            ' ribbon then and would wrongly switch a sketch to Part.
            Dim front = Form.ActiveForm
            If ctx <> "" AndAlso (front Is Nothing OrElse front.GetType().Assembly Is GetType(Plugin).Assembly) Then Return
            If ctx <> "" Then _runner.Track(front)       ' the Alibre window the keys act on (never this add-on's window)
            ' Alibre's own dialogs (e.g. 'EDIT SKETCH') have no ribbon: they say nothing about the mode - keep it
            If ctx <> "" AndAlso Not AlibreCommands.HasRibbon(front) Then Return
            ' a part window with the sketch tools enabled is a sketch (the loader's API check does not see it)
            If ctx = "Part" AndAlso Form.ActiveForm IsNot Nothing Then
                Dim sk As Boolean? = Nothing
                Try
                    sk = AlibreCommands.SketchToolsEnabled(Form.ActiveForm)
                Catch
                End Try
                If sk.HasValue AndAlso sk.Value Then ctx = "Sketch"
                If Not sk.HasValue AndAlso Not _sketchMissingLogged Then
                    _sketchMissingLogged = True
                    _log("Sketch detection: no Trim/Extend/Sketch Fillet button found in the ribbon of '" & Form.ActiveForm.Text & "'")
                End If
                ' measurement for the clean-up: how Alibre shows its Exit Sketch button and the 2D Sketch tab
                Try
                    Dim st = AlibreCommands.SketchStateForLog(Form.ActiveForm)
                    If st <> _sketchStateLogged Then
                        _sketchStateLogged = st
                        _log("Sketch state: " & st)
                    End If
                Catch
                End Try
                If sk.HasValue AndAlso (Not _sketchLogged.HasValue OrElse _sketchLogged.Value <> sk.Value) Then
                    _sketchLogged = sk
                    _log("Sketch tools " & If(sk.Value, "enabled -> Sketch", "disabled -> Part") & If(AlibreCommands.SketchReason <> "", " (" & AlibreCommands.SketchReason & ")", ""))
                End If
            End If
            ' sheet metal and weldment windows: own layouts (the API sees a part)
            If (ctx = "Part" OrElse ctx = "Sketch") AndAlso Form.ActiveForm IsNot Nothing Then
                Dim kind = ""
                Try
                    kind = AlibreCommands.PartKind(Form.ActiveForm)
                Catch
                End Try
                If kind <> "" Then ctx = kind & If(ctx = "Sketch", "Sketch", "")
                If kind <> "" AndAlso ctx = kind AndAlso Not _settings.Seeded.Contains(kind & SeedVersion) AndAlso _config Is Nothing Then Seed(kind, Form.ActiveForm)
                If kind <> _kindLogged Then
                    _kindLogged = kind
                    _log("Window kind: " & If(kind = "", "part", Contexts.Title(kind)) & If(AlibreCommands.PartKindReason <> "", " (" & AlibreCommands.PartKindReason & ")", ""))
                End If
            End If
            If ctx <> "" AndAlso ctx <> _current AndAlso _config IsNot Nothing AndAlso Not _config.IsDisposed Then _config.SetAlibreMode(ctx)
            If ctx <> "" Then _current = ctx
            LearnMode(ctx)
            If Not _settings.AutoSwitch Then Return
            If ctx = "" OrElse ctx = _applied Then Return
            Apply(ctx)
        End Sub

        ' note which commands Alibre lets you click in each mode, once the mode has been steady for 2 s
        Private _kindLogged As String = ""
        Private _current As String = ""      ' the mode Alibre is in, sketch included (the API alone says Part)
        Private _learnCtx As String = ""
        Private _learnTicks As Integer

        Private Sub LearnMode(ctx As String)
            If ctx <> _learnCtx Then
                _learnCtx = ctx
                _learnTicks = 0
                Return
            End If
            If ctx = "" OrElse _learnTicks < 0 Then Return
            ' only while an Alibre window is in front (not when another program or this add-on's own dialog is)
            Dim win = Form.ActiveForm
            If win Is Nothing OrElse win.GetType().Assembly Is GetType(Plugin).Assembly Then Return
            _learnTicks += 1
            If _learnTicks < 4 Then Return
            Try
                Dim first = Not ModeMemory.Knows(ctx)
                Dim names = AlibreCommands.ClickableNow(win)
                If names.Count = 0 Then
                    _learnTicks = 0          ' no ribbon in this window - try again later
                    Return
                End If
                _learnTicks = -1             ' once per visit to the mode
                Dim pages = AlibreCommands.VisiblePages(win)
                Dim added = ModeMemory.Learn(ctx, names, pages)
                If first OrElse added > 0 Then _log("Mode " & ctx & ": " & names.Count & " clickable commands, " & added & " new; tabs: " & String.Join(", ", pages))
            Catch ex As Exception
                _log("Learning mode " & ctx & " failed: " & ex.Message)
            End Try
        End Sub

        ' The first time a sheet metal / weldment window is seen and its layout is still empty: the commands on Alibre's
        ' own tab for it (in ribbon order) go on the 12 keys and the radial menu, with Alibre's icons (Henrik 2026-12-15:
        ' empty, the display showed 3DxWare's own keys). Once per mode; a layout the user made is left alone.
        ' "@2": the first test (2026-12-15) took the tab's first 12 commands - Undo, Copy, Paste ... (Henrik: "det ligner
        ' ikke sheet metal"); a layout that is exactly that is made again from the mode's own commands
        Private Const SeedVersion As String = "@2"

        Private Sub Seed(kind As String, form As Form)
            Try
                Dim keys = _settings.Layout(kind)
                Dim radial = _settings.Layout(kind & Contexts.RadialSuffix)
                Dim all = AlibreCommands.TabCommands(form, kind)
                ' one of each name on the display (the weldment tab has Extrude and Revolve twice: Boss and Cut)
                Dim cmds = AlibreCommands.TabCommands(form, kind, True).GroupBy(Function(c) c.Caption, StringComparer.OrdinalIgnoreCase).Select(Function(g) g.First()).ToList()
                If cmds.Count = 0 Then Return           ' the ribbon is not ready yet - next time
                _settings.Seeded.Add(kind & SeedVersion)
                Dim firstTry = all.Take(Contexts.KeyCount).Select(Function(c) "alibre_" & c.Id).ToList()
                Dim isFirstTry = keys.Where(Function(id) id <> "").SequenceEqual(firstTry)
                If Not isFirstTry AndAlso (keys.Any(Function(id) id <> "") OrElse radial.Any(Function(id) id <> "")) Then
                    _settings.Save()                     ' the user's own layout: left alone
                    Return
                End If
                For i = 0 To keys.Length - 1 : keys(i) = "" : Next
                For i = 0 To radial.Length - 1 : radial(i) = "" : Next
                Dim used = 0
                For Each fc In cmds.Take(Contexts.KeyCount)
                    Dim id = "alibre_" & fc.Id
                    Dim f = _settings.Find(id)
                    If f Is Nothing Then f = BuiltInNames.BuiltInFor(_settings, fc.Id)   ' e.g. Undo: the built-in one, not a copy
                    If f IsNot Nothing Then id = f.Id
                    If f Is Nothing Then
                        f = New KeyFunction With {.Id = id, .Name = fc.Caption, .Command = fc.Id, .Category = kind}
                        Try
                            Dim img = fc.Image
                            If img IsNot Nothing Then
                                IO.Directory.CreateDirectory(Settings.IconFolder)
                                img.Save(IO.Path.Combine(Settings.IconFolder, id & ".png"), Drawing.Imaging.ImageFormat.Png)
                                f.Icon = id & ".png"
                            End If
                        Catch
                        End Try
                        _settings.Functions.Add(f)
                    End If
                    keys(used) = id
                    If used < _settings.RadialSizeFor(kind) Then radial(used) = id
                    used += 1
                Next
                _settings.Save()
                UpdateRunner()
                _log("First " & Contexts.Title(kind) & " layout: " & used & " commands from Alibre's '" & cmds(0).Page.Split("/"c)(0).Trim() & "' tab: " &
                     String.Join(", ", cmds.Take(used).Select(Function(c) c.Caption)))
            Catch ex As Exception
                _log("First " & kind & " layout failed: " & ex.Message)
            End Try
        End Sub

        Private Sub UpdateRunner()
            _hidden = _settings.HiddenKeys()
            _runner.SetMap(_settings, _hidden)
            KeySound.Enabled = _settings.ClickSound
            Greeting.Prepare(Greeting.Active(_settings.Greeting))
            Greeting.ShowBubbleAgain = Sub(turnedOn)
                                           Dim m = ""
                                           Dim k = OfferKind(m)
                                           If k <> "" Then ShowBubble(k, turnedOn)
                                       End Sub
            Greeting.EndGreeting = Sub()
                                       _settings.Greeting = ""
                                       _settings.Save()
                                       UpdateRunner()
                                       WriteProfile(_settings, _hidden, ModeNow(), "")
                                       Greeting.RaiseChanged("")
                                       _log("Season greeting: turned off with Back to work - your own keys are back")
                                   End Sub
            Jingle.Log = _log
            If _hidden.Count > 0 Then _log(_hidden.Count & " functions are run by the add-on")
        End Sub

        ''' <summary>The function as 3DxWare should send it: its own shortcut, or its invisible key.</summary>
        Private Function Effective(f As KeyFunction) As KeyFunction
            Return Effective(f, _hidden)
        End Function

        Private Shared Function Effective(f As KeyFunction, hidden As Dictionary(Of String, String)) As KeyFunction
            If f Is Nothing Then Return f
            Dim hk As String = Nothing
            If Not hidden.TryGetValue(f.Id, hk) Then Return f
            ' Shortcut = what 3DxWare sends (the invisible key); the runner still knows the real shortcut from the catalog
            Return New KeyFunction With {.Id = f.Id, .Name = f.Name, .Shortcut = hk, .Category = f.Category,
                                         .Icon = f.Icon, .Command = f.Command, .RealShortcut = f.Shortcut}
        End Function

        ''' <summary>Writes the layout for this context into the 3DxWare profile.</summary>
        Public Sub Apply(ctx As String)
            If _previewing Then
                _previewing = False
                _previewSig = ""
                _runner.SetMap(_settings, _hidden)       ' the keys run the saved functions again
            End If
            WriteProfile(_settings, _hidden, ctx, "")
            _applied = ctx      ' also when it failed: don't retry every tick
        End Sub

        ' Preview: while the settings window is in front, the SpaceMouse shows the tab you look at - with your changes,
        ' before they are saved. Alibre in front again (or Cancel) puts the saved layout back.
        Private _previewing As Boolean
        Private _previewSig As String = ""

        Private Sub OnPreview(copy As Settings, ctx As String)
            Try
                Dim sig = ctx & vbLf & copy.ToXml().ToString(Xml.Linq.SaveOptions.DisableFormatting)
                If sig = _previewSig Then Return
                _previewSig = sig
                Dim hidden = copy.HiddenKeys()
                _runner.SetMap(copy, hidden)             ' a key pressed now runs what it shows
                _previewing = True
                WriteProfile(copy, hidden, ctx, " (preview, not saved)")
                _applied = ""                            ' Alibre in front again: its mode's saved layout is written
            Catch ex As Exception
                _log("Preview failed: " & ex.Message)
            End Try
        End Sub

        Private Function WriteProfile(s As Settings, hidden As Dictionary(Of String, String), ctx As String, note As String) As Boolean
            Try
                Dim ids = s.Layout(ctx)
                Dim kbIds = s.Layout(ctx & Contexts.KeyboardSuffix)
                Dim fs(Contexts.KeyCount - 1) As KeyFunction
                Dim kb(Contexts.KeyCount - 1) As KeyFunction
                For i = 0 To Contexts.KeyCount - 1
                    fs(i) = Effective(s.Find(ids(i)), hidden)
                    kb(i) = Effective(s.Find(kbIds(i)), hidden)
                Next
                ' all four radial menus are written (each with its own ID); MENU points at the one for this context
                Dim radials As New Dictionary(Of String, KeyFunction())
                For Each c In Contexts.All
                    Dim rmIds = s.Layout(c & Contexts.RadialSuffix)
                    Dim rm(s.RadialSizeFor(c) - 1) As KeyFunction
                    For i = 0 To rm.Length - 1
                        rm(i) = Effective(s.Find(rmIds(i)), hidden)
                    Next
                    radials(c) = rm
                    If s.Radial2 Then
                        Dim k2 = c & Contexts.Radial2Suffix
                        Dim r2Ids = s.Layout(k2)
                        Dim r2(s.RadialSizeFor(k2) - 1) As KeyFunction
                        For i = 0 To r2.Length - 1
                            r2(i) = Effective(s.Find(r2Ids(i)), hidden)
                        Next
                        radials(k2) = r2
                    End If
                Next
                ' the season greeting (Greeting.vb): on the Enterprise's twelve keys, or - without an Enterprise - in the
                ' radial menu; the same in every mode
                Dim greet = Greeting.Active(s.Greeting)
                If greet <> "" Then
                    Dim hasEnterprise = False, hasKeyboard = False
                    DxWareProfile.DetectDevices(hasEnterprise, hasKeyboard)
                    If hasEnterprise Then
                        Dim gk = Greeting.KeyFunctions(greet)
                        For i = 0 To Contexts.KeyCount - 1
                            fs(i) = Effective(gk(i), hidden)
                        Next
                    Else
                        Dim gr = Greeting.RadialFunctions(greet).Select(Function(f) Effective(f, hidden)).ToArray()
                        For Each k In radials.Keys.ToList()
                            radials(k) = gr
                        Next
                    End If
                    note &= " with the " & greet & " greeting on the " & If(hasEnterprise, "keys", "radial menu")
                End If
                DxWareProfile.LastRemoved.Clear()
                Dim file = DxWareProfile.Write(fs, kb, radials, ctx, AddressOf Icons.LcdPng)
                _log("Applied " & ctx & " layout" & note & " to " & file)
                For Each r In DxWareProfile.LastRemoved
                    _log("  removed a device binding that hid our radial menu: " & r)
                Next
                Return True
            Catch ex As Exception
                _log("Applying " & ctx & note & " failed: " & ex.ToString())
                Return False
            End Try
        End Function

        Public Sub ShowAbout(owner As IWin32Window)
            Using f As New AboutForm()
                f.ShowDialog(owner)
            End Using
        End Sub

        Public Sub ShowConfig(owner As IWin32Window)
            Dim ctx = ""
            Try
                ctx = _getContext()
            Catch
            End Try
            If ctx <> "" AndAlso _current <> "" Then ctx = _current    ' open on the mode you are in - Sketch too
            ' already open: bring it forward
            If _config IsNot Nothing AndAlso Not _config.IsDisposed Then
                If _config.WindowState = FormWindowState.Minimized Then _config.WindowState = FormWindowState.Normal
                _config.Activate()
                Return
            End If
            ' edit a copy, so Cancel really cancels. Not modal: Alibre can be used while it is open.
            Dim copy = Settings.FromXml(_settings.ToXml())
            Dim f As New ConfigForm(copy, ctx)
            Try
                f.Icon = Drawing.Icon.ExtractAssociatedIcon(IO.Path.Combine(_installFolder, "Koch3DconnexionKeys.ico"))
            Catch
            End Try
            _config = f
            AddHandler f.PreviewTick, Sub(c) OnPreview(copy, c)
            AddHandler f.FormClosed, Sub()
                                         _config = Nothing
                                         If f.DialogResult = DialogResult.OK Then
                                             Saved(copy, owner)
                                         ElseIf _previewing Then
                                             Apply(If(_current <> "", _current, "Part"))   ' Cancel: the saved layout back
                                         End If
                                         f.Dispose()
                                     End Sub
            f.Show()
        End Sub

        Private _config As ConfigForm

        Private Sub Saved(copy As Settings, owner As IWin32Window)
            _settings = copy
            _settings.Save()
            UpdateRunner()
            Dim target = If(_current <> "", _current, "Part")
            Apply(target)
            MessageBox.Show(owner, "Saved. The keys now show the " & target & " layout." &
                            If(_settings.AutoSwitch, vbCrLf & "They will follow the active Alibre window.", ""),
                            "3Dconnexion Keys", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            ' reload or Alibre closing: an open settings window belongs to this core - close it without saving
            Try
                If _config IsNot Nothing AndAlso Not _config.IsDisposed Then
                    _config.DialogResult = DialogResult.Cancel
                    _config.Close()
                End If
            Catch
            End Try
            _timer.Stop()
            _timer.Dispose()
            Usage.Save()
            Try
                If _coreWatch IsNot Nothing Then _coreWatch.Dispose()
            Catch
            End Try
            Application.RemoveMessageFilter(_runner)
            _runner.Remove()
        End Sub
    End Class

End Namespace
