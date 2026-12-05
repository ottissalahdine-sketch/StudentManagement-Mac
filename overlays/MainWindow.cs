using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using ClosedXML.Excel;

namespace StudentManagement.Desktop;

public sealed class MainWindow : Window
{
    private readonly Grid _homeGrid=new();
    private readonly WrapPanel _actions=new(){HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};

    public MainWindow()
    {
        Title="Student Management";
        Width=1080; Height=760;
        MinWidth=860; MinHeight=620;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Background=PremiumBackground();
        Content=BuildHome();
        ApplyPremiumWindow(this);
        Opened+=(_,_)=>ApplyHomeSizing();
        SizeChanged+=(_,_)=>ApplyHomeSizing();
    }

    private Control BuildHome()
    {
        _actions.Children.Clear();
        _homeGrid.RowDefinitions=RowDefinitions.Parse("Auto,*,Auto");
        _homeGrid.Margin=new Thickness(22,18,22,16);

        var heroLayer=new Grid{ClipToBounds=true};
        heroLayer.Children.Add(new Border{
            CornerRadius=new CornerRadius(28),
            Background=PremiumGradient("#071D42","#123E6B"),
            Effect=PremiumShadow(0.22,26,0,9)
        });
        heroLayer.Children.Add(new Border{
            Width=260,Height=260,CornerRadius=new CornerRadius(130),
            HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Top,
            Margin=new Thickness(-105,-150,0,0),
            Background=PremiumGradient("#18A68F","#087E78"),Opacity=0.34
        });
        heroLayer.Children.Add(new Border{
            Width=190,Height=190,CornerRadius=new CornerRadius(95),
            HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,
            Margin=new Thickness(0,0,-65,-95),
            Background=PremiumGradient("#7658DA","#46319B"),Opacity=0.28
        });

        var heroContent=new Grid{
            Margin=new Thickness(26,20),
            ColumnDefinitions=ColumnDefinitions.Parse("Auto,*,Auto")
        };

        var mark=new Border{
            Width=66,Height=66,CornerRadius=new CornerRadius(21),
            Background=new SolidColorBrush(Color.FromArgb(32,255,255,255)),
            BorderBrush=new SolidColorBrush(Color.FromArgb(65,255,255,255)),
            BorderThickness=new Thickness(1),
            Effect=PremiumShadow(0.20,18,0,6),
            Child=new TextBlock{
                Text="SM",FontSize=25,FontWeight=FontWeight.Bold,
                Foreground=Brush("#FFFFFF"),
                HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center
            }
        };
        heroContent.Children.Add(mark);

        var copy=new StackPanel{
            Margin=new Thickness(18,0,0,0),Spacing=3,VerticalAlignment=VerticalAlignment.Center,
            Children={
                new TextBlock{Text="ADMIN CONTROL CENTER",FontSize=10,FontWeight=FontWeight.Bold,Foreground=Brush("#76E0D0")},
                new TextBlock{Text="STUDENT MANAGEMENT",FontSize=27,FontWeight=FontWeight.Bold,Foreground=Brush("#FFFFFF")},
                new TextBlock{Text=AppSettingsManager.Current.SchoolName,FontSize=13,Foreground=new SolidColorBrush(Color.FromArgb(205,235,244,255))}
            }
        };
        copy.SetValue(Grid.ColumnProperty,1);
        heroContent.Children.Add(copy);

        var chips=new StackPanel{
            Orientation=Orientation.Horizontal,Spacing=7,
            VerticalAlignment=VerticalAlignment.Center,
            Children={
                HeroChip("LOCAL"),
                HeroChip("SECURE"),
                HeroChip("EXCEL")
            }
        };
        chips.SetValue(Grid.ColumnProperty,2);
        heroContent.Children.Add(chips);
        heroLayer.Children.Add(heroContent);

        var hero=new Border{
            Height=112,CornerRadius=new CornerRadius(28),
            Child=heroLayer,Margin=new Thickness(0,0,0,14)
        };
        _homeGrid.Children.Add(hero);

        var workspace=new Grid{
            RowDefinitions=RowDefinitions.Parse("Auto,*"),
            Margin=new Thickness(0,0,0,0)
        };

        var workspaceHead=new Grid{
            ColumnDefinitions=ColumnDefinitions.Parse("*,Auto"),
            Margin=new Thickness(6,0,6,7)
        };
        workspaceHead.Children.Add(new StackPanel{Spacing=1,Children={
            new TextBlock{Text="WORKSPACE",FontSize=13,FontWeight=FontWeight.Bold,Foreground=Brush("#0E2554")},
            new TextBlock{Text="Choose a module to continue",FontSize=11,Foreground=Brush("#64748B")}
        }});
        var moduleCount=new Border{
            Padding=new Thickness(10,5),CornerRadius=new CornerRadius(12),
            Background=Brush("#EAF4F3"),
            Child=new TextBlock{Text="8 MODULES",FontSize=10,FontWeight=FontWeight.Bold,Foreground=Brush("#087F73")}
        };
        moduleCount.SetValue(Grid.ColumnProperty,1);
        workspaceHead.Children.Add(moduleCount);
        workspace.Children.Add(workspaceHead);

        _actions.SetValue(Grid.RowProperty,1);
        workspace.Children.Add(_actions);
        workspace.SetValue(Grid.RowProperty,1);
        _homeGrid.Children.Add(workspace);

        AddAction("ADD STUDENT","＋","Create a new student record","RECORDS",PremiumGradient("#10A58F","#00796B"),async()=>{var w=new StudentFormWindow();await w.ShowDialog(this);});
        AddAction("SEARCH STUDENT","⌕","Find, review, edit and export","RECORDS",PremiumGradient("#183D78","#0E2554"),async()=>await new StudentsWindow().ShowDialog(this));
        AddAction("DASHBOARD","◫","Analytics, KPIs and summaries","ANALYTICS",PremiumGradient("#8665E5","#603BB9"),async()=>await new DashboardWindow().ShowDialog(this));
        AddAction("ACTIVITY LOG","≡","Audit trail and user activity","CONTROL",PremiumGradient("#2871E5","#1E54D2"),async()=>await new ActivityLogWindow().ShowDialog(this));
        AddAction("DATA QUALITY","✓","Check missing and invalid data","QUALITY",PremiumGradient("#F4A040","#D86A18"),async()=>await new DataQualityWindow().ShowDialog(this));
        AddAction("IMPORT STUDENTS","⇩","Preview and import Excel records","DATA",PremiumGradient("#20A6DF","#087EB4"),async()=>await new ImportWizardWindow().ShowDialog(this));
        AddAction("SETTINGS","⚙","Database, backup and security","SYSTEM",PremiumGradient("#64748B","#334155"),async()=>await new SettingsWindow().ShowDialog(this));
        AddAction("DELETED STUDENTS","↺","Restore deleted student records","RECOVERY",PremiumGradient("#835CCB","#5D389E"),async()=>await new DeletedStudentsWindow().ShowDialog(this));

        var footer=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto"),Margin=new Thickness(5,9,5,0)};
        footer.Children.Add(new StackPanel{
            Orientation=Orientation.Horizontal,Spacing=8,VerticalAlignment=VerticalAlignment.Center,
            Children={
                new Border{Width=7,Height=7,CornerRadius=new CornerRadius(4),Background=Brush("#20A58D")},
                new TextBlock{Text="Student Management · Local workspace ready",FontSize=10,Foreground=Brush("#94A3B8")}
            }
        });
        var exit=LightButton("EXIT"); exit.MinWidth=88; exit.Height=34;
        exit.Click+=async(_,_)=>{if(await Ui.Confirm(this,"Exit","Exit Student Management?"))Close();};
        exit.SetValue(Grid.ColumnProperty,1); footer.Children.Add(exit);
        footer.SetValue(Grid.RowProperty,2);
        _homeGrid.Children.Add(footer);

        return _homeGrid;
    }

    private static Border HeroChip(string text)=>new()
    {
        Padding=new Thickness(10,6),CornerRadius=new CornerRadius(14),
        Background=new SolidColorBrush(Color.FromArgb(24,255,255,255)),
        BorderBrush=new SolidColorBrush(Color.FromArgb(45,255,255,255)),
        BorderThickness=new Thickness(1),
        Child=new TextBlock{Text=text,FontSize=9,FontWeight=FontWeight.Bold,Foreground=Brush("#EAF5FF")}
    };

    private void AddAction(string title,string icon,string subtitle,string category,IBrush accent,Func<Task> action)
    {
        var iconBox=new Border{
            Width=48,Height=48,CornerRadius=new CornerRadius(15),
            Background=accent,
            Effect=PremiumShadow(0.20,15,0,5),
            Child=new TextBlock{
                Text=icon,FontSize=22,FontWeight=FontWeight.Bold,
                Foreground=Brush("#FFFFFF"),
                HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center
            }
        };

        var titleLine=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto")};
        titleLine.Children.Add(new TextBlock{
            Text=title,FontSize=13,FontWeight=FontWeight.Bold,Foreground=Brush("#0F172A")
        });
        var arrow=new Border{
            Width=24,Height=24,CornerRadius=new CornerRadius(12),
            Background=Brush("#EEF3F7"),
            Child=new TextBlock{
                Text="›",FontSize=18,FontWeight=FontWeight.Bold,Foreground=Brush("#64748B"),
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
                Margin=new Thickness(0,-2,0,0)
            }
        };
        arrow.SetValue(Grid.ColumnProperty,1);
        titleLine.Children.Add(arrow);

        var text=new StackPanel{Spacing=3,Children={
            new TextBlock{Text=category,FontSize=9,FontWeight=FontWeight.Bold,Foreground=Brush("#0A8C7D")},
            titleLine,
            new TextBlock{Text=subtitle,FontSize=10,Foreground=Brush("#64748B"),TextWrapping=TextWrapping.Wrap}
        }};

        var body=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("Auto,*"),Margin=new Thickness(14,12)};
        body.Children.Add(iconBox);
        text.SetValue(Grid.ColumnProperty,1);
        text.Margin=new Thickness(12,0,0,0);
        body.Children.Add(text);

        var tile=new Grid{RowDefinitions=RowDefinitions.Parse("4,*")};
        tile.Children.Add(new Border{
            Height=4,Background=accent,CornerRadius=new CornerRadius(3,3,0,0)
        });
        body.SetValue(Grid.RowProperty,1);
        tile.Children.Add(body);

        var button=new Button{
            Width=244,Height=112,
            Margin=new Thickness(6),
            Padding=new Thickness(0),
            HorizontalContentAlignment=HorizontalAlignment.Stretch,
            VerticalContentAlignment=VerticalAlignment.Stretch,
            Background=PremiumGradient("#FFFFFF","#F7FAFC"),
            BorderBrush=Brush("#D8E2EC"),
            BorderThickness=new Thickness(1),
            CornerRadius=new CornerRadius(18),
            Effect=PremiumShadow(0.11,18,0,5),
            Content=tile
        };
        ApplyButtonMotion(button,true);
        button.Click+=async(_,_)=>await action();
        _actions.Children.Add(button);
    }

    private void ApplyHomeSizing()
    {
        var usable=Math.Max(760,ClientSize.Width-44);
        var columns=usable>=980?4:usable>=720?2:1;
        var cardWidth=columns==4?Math.Min(250,(usable-56)/4):Math.Min(350,(usable-28)/2);

        var compact=ClientSize.Height<700;
        foreach(var child in _actions.Children)
        {
            if(child is not Button b)continue;
            b.Width=cardWidth;
            b.Height=compact?94:112;
            b.Margin=new Thickness(compact?4:6);
        }
    }

    internal static SolidColorBrush Brush(string hex)=>new(Color.Parse(hex));

    internal static LinearGradientBrush PremiumBackground()=>new()
    {
        StartPoint=new RelativePoint(0,0,RelativeUnit.Relative),
        EndPoint=new RelativePoint(1,1,RelativeUnit.Relative),
        GradientStops=new GradientStops
        {
            new GradientStop(Color.Parse("#F7F9FC"),0),
            new GradientStop(Color.Parse("#EDF3F8"),0.52),
            new GradientStop(Color.Parse("#E7EEF6"),1)
        }
    };

    internal static LinearGradientBrush PremiumGradient(string from,string to)=>new()
    {
        StartPoint=new RelativePoint(0,0,RelativeUnit.Relative),
        EndPoint=new RelativePoint(1,1,RelativeUnit.Relative),
        GradientStops=new GradientStops
        {
            new GradientStop(Color.Parse(from),0),
            new GradientStop(Color.Parse(to),1)
        }
    };

    internal static DropShadowEffect PremiumShadow(double opacity=0.12,double blur=18,double x=0,double y=5)=>new()
    {
        Color=Color.Parse("#1B2942"),
        Opacity=opacity,
        BlurRadius=blur,
        OffsetX=x,
        OffsetY=y
    };

    internal static Border Card(Control c,Thickness padding,string bg="#F8FAFC")
    {
        var card=new Border
        {
            Child=c,
            Padding=padding,
            CornerRadius=new CornerRadius(16),
            Background=Brush(bg),
            BorderBrush=Brush("#D6E0EA"),
            BorderThickness=new Thickness(1),
            Effect=PremiumShadow(0.10,18,0,5)
        };
        return card;
    }

    internal static Button PrimaryButton(string text)
    {
        var b=new Button
        {
            Content=text,Padding=new Thickness(18,10),
            Background=PremiumGradient("#059987","#00796B"),
            Foreground=Brush("#FFFFFF"),BorderThickness=new Thickness(0),
            CornerRadius=new CornerRadius(10),MinWidth=120,
            Effect=PremiumShadow(0.16,14,0,4)
        };
        ApplyButtonMotion(b);
        return b;
    }

    internal static Button SecondaryButton(string text)
    {
        var b=new Button
        {
            Content=text,Padding=new Thickness(16,9),
            Background=PremiumGradient("#183C78","#0E2554"),
            Foreground=Brush("#FFFFFF"),BorderThickness=new Thickness(0),
            CornerRadius=new CornerRadius(10),MinWidth=105,
            Effect=PremiumShadow(0.14,13,0,4)
        };
        ApplyButtonMotion(b);
        return b;
    }

    internal static Button LightButton(string text)
    {
        var b=new Button
        {
            Content=text,Padding=new Thickness(16,9),
            Background=PremiumGradient("#FFFFFF","#F3F6FA"),
            Foreground=Brush("#0F172A"),
            BorderBrush=Brush("#D3DDE7"),BorderThickness=new Thickness(1),
            CornerRadius=new CornerRadius(10),MinWidth=105,
            Effect=PremiumShadow(0.07,10,0,3)
        };
        ApplyButtonMotion(b);
        return b;
    }

    internal static TextBlock Header(string t,double s=24)=>new()
    {
        Text=t,FontSize=s,FontWeight=FontWeight.Bold,Foreground=Brush("#0F172A")
    };

    internal static TextBox Field(string hint="")=>new()
    {
        Watermark=hint,MinHeight=38,Padding=new Thickness(10,7),
        Background=Brush("#FFFFFF"),BorderBrush=Brush("#CDD8E4"),
        BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(9)
    };

    internal static StackPanel Row(params Control[] cs)
    {
        var p=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};
        foreach(var c in cs)p.Children.Add(c);
        return p;
    }

    internal static Border PageHero(string eyebrow,string title,string subtitle,params Control[] actions)
    {
        var layer=new Grid{ClipToBounds=true};
        layer.Children.Add(new Border{
            CornerRadius=new CornerRadius(22),
            Background=PremiumGradient("#081D42","#123E6B"),
            Effect=PremiumShadow(0.18,20,0,6)
        });
        layer.Children.Add(new Border{
            Width=180,Height=180,CornerRadius=new CornerRadius(90),
            HorizontalAlignment=HorizontalAlignment.Right,
            VerticalAlignment=VerticalAlignment.Top,
            Margin=new Thickness(0,-112,-35,0),
            Background=PremiumGradient("#18A690","#0B7775"),
            Opacity=0.30
        });

        var content=new Grid{
            Margin=new Thickness(20,12),
            ColumnDefinitions=ColumnDefinitions.Parse("*,Auto")
        };
        content.Children.Add(new StackPanel{Spacing=1,VerticalAlignment=VerticalAlignment.Center,Children={
            new TextBlock{Text=eyebrow,FontSize=9,FontWeight=FontWeight.Bold,Foreground=Brush("#7CE1D2")},
            new TextBlock{Text=title,FontSize=22,FontWeight=FontWeight.Bold,Foreground=Brush("#FFFFFF")},
            new TextBlock{Text=subtitle,FontSize=10,Foreground=new SolidColorBrush(Color.FromArgb(205,235,244,255))}
        }});

        var actionRow=Row(actions);
        actionRow.VerticalAlignment=VerticalAlignment.Center;
        actionRow.SetValue(Grid.ColumnProperty,1);
        content.Children.Add(actionRow);
        layer.Children.Add(content);

        return new Border{
            Height=82,
            CornerRadius=new CornerRadius(22),
            Child=layer
        };
    }

    internal static Border PremiumSection(string title,string subtitle,Control body,string accent="#0D9488")
    {
        var grid=new Grid{RowDefinitions=RowDefinitions.Parse("Auto,*")};
        var head=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("5,*"),Margin=new Thickness(0,0,0,9)};
        head.Children.Add(new Border{
            Width=5,Height=30,CornerRadius=new CornerRadius(3),
            Background=Brush(accent),VerticalAlignment=VerticalAlignment.Center
        });
        var labels=new StackPanel{Margin=new Thickness(10,0,0,0),Spacing=1,Children={
            new TextBlock{Text=title,FontSize=12,FontWeight=FontWeight.Bold,Foreground=Brush("#0E2554")},
            new TextBlock{Text=subtitle,FontSize=9,Foreground=Brush("#94A3B8")}
        }};
        labels.SetValue(Grid.ColumnProperty,1);
        head.Children.Add(labels);
        grid.Children.Add(head);
        body.SetValue(Grid.RowProperty,1);
        grid.Children.Add(body);

        var card=Card(grid,new Thickness(13),"#FFFFFF");
        card.CornerRadius=new CornerRadius(18);
        card.BorderBrush=Brush("#DCE5ED");
        card.Effect=PremiumShadow(0.09,16,0,4);
        return card;
    }

    internal static void ApplyPremiumWindow(Window window)
    {
        window.Background=PremiumBackground();
        window.Opened+=async(_,_)=>await AnimateEntrance(window);
    }

    internal static async Task AnimateEntrance(Control control)
    {
        control.Opacity=0;
        var transform=new TranslateTransform(0,10);
        control.RenderTransform=transform;

        const int frames=14;
        for(int i=1;i<=frames;i++)
        {
            await Task.Delay(12);
            var t=i/(double)frames;
            var eased=1-Math.Pow(1-t,3);
            control.Opacity=eased;
            transform.Y=10*(1-eased);
        }

        control.Opacity=1;
        transform.Y=0;
    }

    internal static void ApplyButtonMotion(Button button,bool stronger=false)
    {
        button.RenderTransformOrigin=new RelativePoint(0.5,0.5,RelativeUnit.Relative);
        var scale=new ScaleTransform(1,1);
        button.RenderTransform=scale;
        var version=0;

        async Task Move(double target,int duration)
        {
            var mine=++version;
            var start=scale.ScaleX;
            var frames=Math.Max(5,duration/12);
            for(int i=1;i<=frames;i++)
            {
                await Task.Delay(12);
                if(mine!=version)return;
                var t=i/(double)frames;
                var eased=1-Math.Pow(1-t,3);
                var value=start+(target-start)*eased;
                scale.ScaleX=value;
                scale.ScaleY=value;
            }
        }

        button.PointerEntered+=async(_,_)=>await Move(stronger?1.018:1.012,150);
        button.PointerExited+=async(_,_)=>await Move(1.0,170);
        button.PointerPressed+=async(_,_)=>await Move(0.985,80);
        button.PointerReleased+=async(_,_)=>await Move(stronger?1.018:1.012,100);
    }
    internal static string ExportPath(string stem,string ext)
    {
        var f=AppSettingsManager.Current.DefaultExportFolder;
        if(string.IsNullOrWhiteSpace(f)) f=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        Directory.CreateDirectory(f);
        var safe=string.Concat(stem.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));
        return Path.Combine(f,$"{safe}_{DateTime.Now:yyyyMMdd_HHmmss}.{ext}");
    }
    internal static void AddStudentColumns(DataGrid g)
    {
        Add(g,"Student No","StudentNo",105); Add(g,"Name","Name",220); Add(g,"Gender","Gender",90); Add(g,"Iquama","Iquama",130);
        Add(g,"Date of Birth","DateOfBirth",120); Add(g,"Grade","Grade",95); Add(g,"Room","Room",75); Add(g,"Phone No","Phone1",130);
        Add(g,"Phone No2","Phone2",130); Add(g,"Phone No3","Phone3",130); Add(g,"Phone No4","Phone4",130);
    }
    internal static void Add(DataGrid g,string h,string p,double w)=>g.Columns.Add(new DataGridTextColumn{Header=h,Binding=new Binding(p),Width=new DataGridLength(w)});
    internal static DataGrid GridBase()=>new(){AutoGenerateColumns=false,IsReadOnly=true,GridLinesVisibility=DataGridGridLinesVisibility.All,SelectionMode=DataGridSelectionMode.Single,HeadersVisibility=DataGridHeadersVisibility.All,RowHeight=34,ColumnHeaderHeight=40,Background=Brush("#FFFFFF"),BorderBrush=Brush("#CBD5E1"),BorderThickness=new Thickness(1),HorizontalGridLinesBrush=Brush("#E7EDF3"),VerticalGridLinesBrush=Brush("#E7EDF3"),Effect=PremiumShadow(0.06,12,0,3)};
    internal static async Task OpenPdfAfterExport(Window owner,string path)
    {
        try{Process.Start(new ProcessStartInfo("open",$"\"{path}\""){UseShellExecute=false});}
        catch{await Ui.Alert(owner,"PDF Created",path);}
    }
}

public sealed class DashboardWindow : Window
{
    private DataTable _all=new();
    private string _gender="All",_grade="All",_room="All";
    private readonly ComboBox gender=new(){MinWidth=145,MinHeight=36},grade=new(){MinWidth=145,MinHeight=36},room=new(){MinWidth=145,MinHeight=36};
    private readonly Grid kpis=new(){HorizontalAlignment=HorizontalAlignment.Stretch};
    private readonly StackPanel gradeChart=new(){Spacing=5};
    private readonly StackPanel roomChart=new(){Spacing=5};
    private readonly DataGrid summary=MainWindow.GridBase();
    private readonly DonutChart genderPie=new(){MinWidth=160,MinHeight=160,Width=170,Height=170,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
    private readonly TextBlock maleLegend=new(){FontWeight=FontWeight.SemiBold,Foreground=MainWindow.Brush("#334155")};
    private readonly TextBlock femaleLegend=new(){FontWeight=FontWeight.SemiBold,Foreground=MainWindow.Brush("#334155")};
    private readonly TextBlock status=new(){Foreground=MainWindow.Brush("#64748B"),FontSize=11};

    public DashboardWindow()
    {
        Title="Dashboard";
        Width=1480; Height=800; MinWidth=1280; MinHeight=720;
        MaxWidth=1560; MaxHeight=850;
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Background=MainWindow.PremiumBackground();

        summary.Columns.Add(new DataGridTextColumn{Header="Grade",Binding=new Binding("Grade"),Width=new DataGridLength(1.05,DataGridLengthUnitType.Star),MinWidth=72});
        summary.Columns.Add(new DataGridTextColumn{Header="Male",Binding=new Binding("Male"),Width=new DataGridLength(0.78,DataGridLengthUnitType.Star),MinWidth=58});
        summary.Columns.Add(new DataGridTextColumn{Header="Male %",Binding=new Binding("MalePercent"),Width=new DataGridLength(0.92,DataGridLengthUnitType.Star),MinWidth=72});
        summary.Columns.Add(new DataGridTextColumn{Header="Female",Binding=new Binding("Female"),Width=new DataGridLength(0.86,DataGridLengthUnitType.Star),MinWidth=66});
        summary.Columns.Add(new DataGridTextColumn{Header="Female %",Binding=new Binding("FemalePercent"),Width=new DataGridLength(1.0,DataGridLengthUnitType.Star),MinWidth=78});
        summary.Columns.Add(new DataGridTextColumn{Header="Total",Binding=new Binding("Total"),Width=new DataGridLength(0.76,DataGridLengthUnitType.Star),MinWidth=58});
        summary.Columns.Add(new DataGridTextColumn{Header="Share %",Binding=new Binding("SharePercent"),Width=new DataGridLength(0.96,DataGridLengthUnitType.Star),MinWidth=74});
        summary.RowHeight=23;
        summary.ColumnHeaderHeight=30;
        summary.HorizontalAlignment=HorizontalAlignment.Stretch;
        summary.VerticalAlignment=VerticalAlignment.Stretch;
        summary.FontSize=10.5;
        summary.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty,ScrollBarVisibility.Disabled);
        summary.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty,ScrollBarVisibility.Auto);

        Content=Build();
        MainWindow.ApplyPremiumWindow(this);
        Load();
    }

    private Control Build()
    {
        var back=MainWindow.SecondaryButton("← BACK"); back.Click+=(_,_)=>Close();
        var refresh=MainWindow.PrimaryButton("REFRESH"); refresh.Click+=(_,_)=>Load();
        var pdf=MainWindow.LightButton("EXPORT PDF"); pdf.Click+=async(_,_)=>await ExportDashboardPdf();
        var close=MainWindow.LightButton("CLOSE"); close.Click+=(_,_)=>Close();
        var clear=MainWindow.LightButton("CLEAR FILTERS");
        clear.Click+=(_,_)=>{gender.SelectedIndex=0;grade.SelectedIndex=0;room.SelectedIndex=0;};

        gender.SelectionChanged+=(_,_)=>{_gender=gender.SelectedItem?.ToString()??"All";Render();};
        grade.SelectionChanged+=(_,_)=>{_grade=grade.SelectedItem?.ToString()??"All";Render();};
        room.SelectionChanged+=(_,_)=>{_room=room.SelectedItem?.ToString()??"All";Render();};

        var root=new Grid{
            Margin=new Thickness(16),
            RowDefinitions=RowDefinitions.Parse("Auto,Auto,Auto,440,Auto")
        };

        var heroLayer=new Grid{ClipToBounds=true};
        heroLayer.Children.Add(new Border{
            CornerRadius=new CornerRadius(24),
            Background=MainWindow.PremiumGradient("#081D42","#123E6B"),
            Effect=MainWindow.PremiumShadow(0.20,22,0,7)
        });
        heroLayer.Children.Add(new Border{
            Width=188,Height=188,CornerRadius=new CornerRadius(94),
            HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,
            Margin=new Thickness(0,-130,-55,0),
            Background=MainWindow.PremiumGradient("#18A690","#0A7B78"),Opacity=0.34
        });

        var heroContent=new Grid{
            Margin=new Thickness(22,15),
            ColumnDefinitions=ColumnDefinitions.Parse("*,Auto")
        };
        heroContent.Children.Add(new StackPanel{Spacing=2,Children={
            new TextBlock{Text="ANALYTICS CENTER",FontSize=9,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#75E0D0")},
            new TextBlock{Text="STUDENT DASHBOARD",FontSize=26,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#FFFFFF")},
            new TextBlock{Text="Population intelligence · live filters · grade and room analysis",FontSize=11,Foreground=new SolidColorBrush(Color.FromArgb(205,235,244,255))}
        }});
        var actions=MainWindow.Row(back,refresh,pdf,close);
        actions.VerticalAlignment=VerticalAlignment.Center;
        actions.SetValue(Grid.ColumnProperty,1);
        heroContent.Children.Add(actions);
        heroLayer.Children.Add(heroContent);

        var hero=new Border{Height=86,CornerRadius=new CornerRadius(22),Child=heroLayer};
        root.Children.Add(hero);

        var filters=new Border{
            Margin=new Thickness(0,8,0,7),
            Padding=new Thickness(12,7),
            CornerRadius=new CornerRadius(18),
            Background=MainWindow.PremiumGradient("#FFFFFF","#F8FBFD"),
            BorderBrush=MainWindow.Brush("#D8E2EC"),
            BorderThickness=new Thickness(1),
            Effect=MainWindow.PremiumShadow(0.08,14,0,4),
            Child=new Grid{
                ColumnDefinitions=ColumnDefinitions.Parse("Auto,*,Auto"),
                Children={
                    new StackPanel{Margin=new Thickness(0,0,18,0),VerticalAlignment=VerticalAlignment.Center,Children={
                        new TextBlock{Text="LIVE FILTERS",FontSize=11,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#0E2554")},
                        new TextBlock{Text="Refine the dashboard instantly",FontSize=9,Foreground=MainWindow.Brush("#94A3B8")}
                    }}
                }
            }
        };
        var filterGrid=(Grid)filters.Child!;
        var selectors=new StackPanel{
            Orientation=Orientation.Horizontal,Spacing=10,
            VerticalAlignment=VerticalAlignment.Center,
            Children={
                FilterUnit("GENDER",gender),
                FilterUnit("GRADE",grade),
                FilterUnit("ROOM",room)
            }
        };
        selectors.SetValue(Grid.ColumnProperty,1);
        filterGrid.Children.Add(selectors);
        clear.SetValue(Grid.ColumnProperty,2);
        filterGrid.Children.Add(clear);

        filters.SetValue(Grid.RowProperty,1);
        root.Children.Add(filters);

        kpis.Margin=new Thickness(0,0,0,7);
        kpis.SetValue(Grid.RowProperty,2);
        root.Children.Add(kpis);

        var body=new Grid{
            Margin=new Thickness(0,1,0,6),
            Height=440,
            // The screenshot shows the content itself is compact; don't stretch it to the screen height.
            ColumnDefinitions=ColumnDefinitions.Parse("0.82*,1.04*,1.24*"),
            RowDefinitions=RowDefinitions.Parse("252,188")
        };

        var donutStage=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("178,*")};
        var donutGlow=new Border{
            Width=174,Height=174,CornerRadius=new CornerRadius(87),
            Background=MainWindow.PremiumGradient("#F1F8F7","#EEF2FB"),
            HorizontalAlignment=HorizontalAlignment.Center,
            VerticalAlignment=VerticalAlignment.Center
        };
        donutStage.Children.Add(donutGlow);
        donutStage.Children.Add(genderPie);
        var legendPanel=new StackPanel{Margin=new Thickness(7,3,0,0),Spacing=7,VerticalAlignment=VerticalAlignment.Center};
        legendPanel.Children.Add(Legend("#008F80",maleLegend));
        legendPanel.Children.Add(Legend("#E4518A",femaleLegend));
        legendPanel.Children.Add(new Border{
            Margin=new Thickness(0,5,0,0),Padding=new Thickness(8,5),
            CornerRadius=new CornerRadius(12),Background=MainWindow.Brush("#F3F7FA"),
            Child=new TextBlock{Text="Updates instantly with the active filters",FontSize=10,Foreground=MainWindow.Brush("#64748B"),TextWrapping=TextWrapping.Wrap}
        });
        legendPanel.SetValue(Grid.ColumnProperty,1);
        donutStage.Children.Add(legendPanel);

        var genderCard=ChartCard("GENDER DISTRIBUTION","Student composition",donutStage,"#0D9488");
        genderCard.Margin=new Thickness(0,0,6,6);
        body.Children.Add(genderCard);

        var roomCard=ChartCard("ROOM DISTRIBUTION","Current room allocation",roomChart,"#1689C4");
        roomCard.Margin=new Thickness(0,6,6,0);
        roomCard.SetValue(Grid.RowProperty,1);
        body.Children.Add(roomCard);

        var gradeCard=ChartCard("GRADE DISTRIBUTION","Students by academic grade",gradeChart,"#6D4BC3");
        gradeCard.Margin=new Thickness(6,0,6,0);
        gradeCard.SetValue(Grid.ColumnProperty,1);
        gradeCard.SetValue(Grid.RowSpanProperty,2);
        body.Children.Add(gradeCard);

        var summaryCard=ChartCard("GRADE SUMMARY","Male, female and total by grade",summary,"#D87922");
        summaryCard.Margin=new Thickness(6,0,0,0);
        summaryCard.SetValue(Grid.ColumnProperty,2);
        summaryCard.SetValue(Grid.RowSpanProperty,2);
        body.Children.Add(summaryCard);

        body.SetValue(Grid.RowProperty,3);
        root.Children.Add(body);

        var footer=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto")};
        footer.Children.Add(new StackPanel{
            Orientation=Orientation.Horizontal,Spacing=7,VerticalAlignment=VerticalAlignment.Center,
            Children={
                new Border{Width=7,Height=7,CornerRadius=new CornerRadius(4),Background=MainWindow.Brush("#21A58D")},
                status
            }
        });
        var hint=new TextBlock{Text="Analytics ready",Foreground=MainWindow.Brush("#94A3B8"),FontSize=10,HorizontalAlignment=HorizontalAlignment.Right};
        hint.SetValue(Grid.ColumnProperty,1);footer.Children.Add(hint);
        footer.SetValue(Grid.RowProperty,4);root.Children.Add(footer);

        return root;
    }

    private static Border FilterUnit(string label,Control control)=>new()
    {
        Padding=new Thickness(9,6),CornerRadius=new CornerRadius(13),
        Background=MainWindow.Brush("#F6F9FC"),
        BorderBrush=MainWindow.Brush("#E0E7EF"),
        BorderThickness=new Thickness(1),
        Child=new StackPanel{Spacing=3,Children={
            new TextBlock{Text=label,FontSize=8,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#64748B")},
            control
        }}
    };

    private Border ChartCard(string title,string subtitle,Control body,string accent)
    {
        var grid=new Grid{RowDefinitions=RowDefinitions.Parse("Auto,*")};

        var header=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("Auto,*"),Margin=new Thickness(0,0,0,5)};
        header.Children.Add(new Border{
            Width=5,Height=28,CornerRadius=new CornerRadius(3),
            Background=MainWindow.Brush(accent),
            VerticalAlignment=VerticalAlignment.Center
        });
        var texts=new StackPanel{Margin=new Thickness(10,0,0,0),Spacing=1,Children={
            new TextBlock{Text=title,FontWeight=FontWeight.Bold,FontSize=13,Foreground=MainWindow.Brush("#0E2554")},
            new TextBlock{Text=subtitle,FontSize=9,Foreground=MainWindow.Brush("#94A3B8")}
        }};
        texts.SetValue(Grid.ColumnProperty,1);
        header.Children.Add(texts);
        grid.Children.Add(header);

        body.SetValue(Grid.RowProperty,1);
        grid.Children.Add(body);

        var card=MainWindow.Card(grid,new Thickness(10),"#FFFFFF");
        card.CornerRadius=new CornerRadius(19);
        card.BorderBrush=MainWindow.Brush("#DCE5ED");
        card.Effect=MainWindow.PremiumShadow(0.10,18,0,5);
        return card;
    }

    private static StackPanel Legend(string color,TextBlock text)=>new()
    {
        Orientation=Orientation.Horizontal,Spacing=9,
        Children={
            new Border{
                Width=13,Height=13,CornerRadius=new CornerRadius(7),
                Background=MainWindow.Brush(color),VerticalAlignment=VerticalAlignment.Center,
                Effect=MainWindow.PremiumShadow(0.10,8,0,2)
            },
            text
        }
    };

    private void Load()
    {
        try{_all=ExcelRepository.LoadStudents();}
        catch(Exception ex){_all=new DataTable();_=Ui.Alert(this,"Database Error",ex.Message);return;}

        var grades=new[]{"All"}.Concat(Values("Grade")).ToList();
        var rooms=new[]{"All"}.Concat(Values("Room")).ToList();

        gender.ItemsSource=new[]{"All","Male","Female"};
        grade.ItemsSource=grades;
        room.ItemsSource=rooms;

        gender.SelectedItem=_gender;
        grade.SelectedItem=_grade;
        room.SelectedItem=_room;

        if(gender.SelectedItem is null)gender.SelectedIndex=0;
        if(grade.SelectedItem is null)grade.SelectedIndex=0;
        if(room.SelectedItem is null)room.SelectedIndex=0;
        Render();
    }

    private IEnumerable<string> Values(string col)=>_all.Columns.Contains(col)
        ?_all.Rows.Cast<DataRow>().Select(r=>Convert.ToString(r[col])?.Trim()??"").Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x)
        :Enumerable.Empty<string>();

    private IEnumerable<DataRow> Filtered()=>_all.Rows.Cast<DataRow>().Where(r=>MatchGender(r)&&Match(r,"Grade",_grade)&&Match(r,"Room",_room));
    private bool Match(DataRow r,string col,string val)=>val=="All"||string.Equals(S(r,col),val,StringComparison.OrdinalIgnoreCase);
    private bool MatchGender(DataRow r){if(_gender=="All")return true;return _gender=="Male"?IsMale(r):IsFemale(r);}

    private void Render()
    {
        if(_all.Columns.Count==0){status.Text="No database rows loaded.";return;}

        var rows=Filtered().ToList();
        int total=rows.Count,male=rows.Count(IsMale),female=rows.Count(IsFemale);

        kpis.Children.Clear();
        kpis.ColumnDefinitions.Clear();
        for(var i=0;i<5;i++)
            kpis.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1,GridUnitType.Star)));

        var kpiData=new[]{
            ("TOTAL STUDENTS",total.ToString("#,0")),
            ("MALE",male.ToString("#,0")),
            ("FEMALE",female.ToString("#,0")),
            ("GRADES",rows.Select(r=>S(r,"Grade")).Where(x=>x.Length>0).Distinct().Count().ToString()),
            ("ROOMS",rows.Select(r=>S(r,"Room")).Where(x=>x.Length>0).Distinct().Count().ToString())
        };
        for(var i=0;i<kpiData.Length;i++)
        {
            var card=Kpi(kpiData[i].Item1,kpiData[i].Item2);
            card.SetValue(Grid.ColumnProperty,i);
            kpis.Children.Add(card);
        }

        genderPie.Male=male;genderPie.Female=female;genderPie.InvalidateVisual();
        maleLegend.Text=$"Male   {male:#,0}   ·   {(total>0?(100.0*male/total):0):0.0}%";
        femaleLegend.Text=$"Female   {female:#,0}   ·   {(total>0?(100.0*female/total):0):0.0}%";

        var gc=rows.GroupBy(r=>S(r,"Grade")).Where(g=>g.Key.Length>0).OrderBy(g=>g.Key).Select(g=>(g.Key,g.Count())).ToArray();
        FillChart(gradeChart,gc,total,"#7452C8","#A891E3");

        var rc=rows.GroupBy(r=>S(r,"Room")).Where(g=>g.Key.Length>0).OrderBy(g=>g.Key).Select(g=>(g.Key,g.Count())).ToArray();
        FillChart(roomChart,rc,total,"#1689C4","#6BC4E8");

        var gradeRows=rows.GroupBy(r=>S(r,"Grade")).Where(g=>g.Key.Length>0).OrderBy(g=>g.Key)
            .Select(g=>{
                var gt=g.Count();
                var gm=g.Count(IsMale);
                var gf=g.Count(IsFemale);
                return new GradeSummary{
                    Grade=g.Key,
                    Male=gm,
                    MalePercent=$"{(gt>0?100.0*gm/gt:0):0.0}%",
                    Female=gf,
                    FemalePercent=$"{(gt>0?100.0*gf/gt:0):0.0}%",
                    Total=gt,
                    SharePercent=$"{(total>0?100.0*gt/total:0):0.0}%"
                };
            }).ToList();
        summary.ItemsSource=gradeRows;

        status.Text=$"Showing {total:#,0} students · {gradeRows.Count:#,0} grades · {_gender} · {_grade} · {_room}";
    }

    private DataTable BuildFilteredDashboardTable()
    {
        var table=_all.Clone();
        foreach(var row in Filtered().ToList())
            table.ImportRow(row);
        return table;
    }

    private string DashboardFilterSummary()
        =>$"Gender: {_gender} | Grade: {_grade} | Room: {_room} | Records: {Filtered().Count():#,0}";

    private async Task ExportDashboardPdf()
    {
        try
        {
            var table=BuildFilteredDashboardTable();
            var path=MainWindow.ExportPath("Student_Dashboard_Filtered","pdf");
            PremiumPdfExports.ExportDashboardPdf(
                path,
                table,
                DashboardFilterSummary(),
                AppSettingsManager.Current.SchoolName
            );
            await MainWindow.OpenPdfAfterExport(this,path);
        }
        catch(Exception ex)
        {
            await Ui.Alert(this,"Dashboard PDF Error",ex.Message);
        }
    }

    private static bool IsMale(DataRow r)
    {
        var v=S(r,"Gender");
        return v.Equals("M",StringComparison.OrdinalIgnoreCase)||v.Equals("Male",StringComparison.OrdinalIgnoreCase)||v.Equals("Boy",StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsFemale(DataRow r)
    {
        var v=S(r,"Gender");
        return v.Equals("F",StringComparison.OrdinalIgnoreCase)||v.Equals("Female",StringComparison.OrdinalIgnoreCase)||v.Equals("Girl",StringComparison.OrdinalIgnoreCase);
    }

    private static string S(DataRow r,string c)=>r.Table.Columns.Contains(c)?Convert.ToString(r[c])?.Trim()??"":"";

    private Border Kpi(string label,string value)
    {
        var theme=label switch
        {
            "TOTAL STUDENTS"=>(from:"#153D75",to:"#0E2554",tag:"TOTAL",icon:"Σ"),
            "MALE"=>(from:"#0AA48F",to:"#00796B",tag:"GENDER",icon:"M"),
            "FEMALE"=>(from:"#E8649A",to:"#C63F77",tag:"GENDER",icon:"F"),
            "GRADES"=>(from:"#8462D8",to:"#5E3AAF",tag:"ACADEMIC",icon:"G"),
            _=>(from:"#2F9FD0",to:"#147BAA",tag:"ALLOCATION",icon:"R")
        };

        var icon=new Border{
            Width=34,Height=34,CornerRadius=new CornerRadius(11),
            Background=new SolidColorBrush(Color.FromArgb(28,255,255,255)),
            Child=new TextBlock{
                Text=theme.icon,FontSize=13,FontWeight=FontWeight.Bold,
                Foreground=MainWindow.Brush("#FFFFFF"),
                HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center
            }
        };

        var top=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto")};
        top.Children.Add(new TextBlock{Text=theme.tag,FontSize=8,FontWeight=FontWeight.Bold,Foreground=new SolidColorBrush(Color.FromArgb(190,255,255,255))});
        icon.SetValue(Grid.ColumnProperty,1);top.Children.Add(icon);

        var card=new Border{
            Margin=new Thickness(0,0,7,0),
            Height=78,
            HorizontalAlignment=HorizontalAlignment.Stretch,
            Padding=new Thickness(12,9),
            CornerRadius=new CornerRadius(18),
            Background=MainWindow.PremiumGradient(theme.from,theme.to),
            Effect=MainWindow.PremiumShadow(0.16,18,0,5),
            Child=new StackPanel{Spacing=2,Children={
                top,
                new TextBlock{Text=value,FontSize=23,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#FFFFFF")},
                new TextBlock{Text=label,FontSize=9,FontWeight=FontWeight.SemiBold,Foreground=new SolidColorBrush(Color.FromArgb(210,255,255,255))}
            }}
        };
        return card;
    }

    private void FillChart(StackPanel panel,IEnumerable<(string,int)> data,int filteredTotal,string from,string to)
    {
        panel.Children.Clear();
        foreach(var (label,value) in data.Take(18))
        {
            var percent=filteredTotal>0?100.0*value/filteredTotal:0;
            var row=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("56,*,94"),Margin=new Thickness(0,0.5)};
            var l=new TextBlock{
                Text=label,FontSize=10,FontWeight=FontWeight.SemiBold,
                TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center,
                Foreground=MainWindow.Brush("#475569")
            };
            row.Children.Add(l);

            var track=new Grid{Height=10,VerticalAlignment=VerticalAlignment.Center};
            track.Children.Add(new Border{
                Height=7,CornerRadius=new CornerRadius(4),Background=MainWindow.Brush("#EDF2F6"),
                VerticalAlignment=VerticalAlignment.Center
            });

            // Bar length is the actual percentage share of the current filtered population.
            var proportion=Math.Clamp(percent/100.0,0,1);
            var fillGrid=new Grid{
                ColumnDefinitions=new ColumnDefinitions{
                    new ColumnDefinition(new GridLength(Math.Max(0.001,proportion),GridUnitType.Star)),
                    new ColumnDefinition(new GridLength(Math.Max(0.001,1-proportion),GridUnitType.Star))
                }
            };
            var fill=new Border{
                Height=7,CornerRadius=new CornerRadius(4),
                Background=MainWindow.PremiumGradient(from,to),
                VerticalAlignment=VerticalAlignment.Center,
                Effect=MainWindow.PremiumShadow(0.10,7,0,2)
            };
            fillGrid.Children.Add(fill);
            track.Children.Add(fillGrid);
            track.SetValue(Grid.ColumnProperty,1);
            row.Children.Add(track);

            var v=new TextBlock{
                Text=$"{value:#,0} · {percent:0.0}%",FontSize=10,FontWeight=FontWeight.Bold,
                HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,
                Foreground=MainWindow.Brush("#0E2554")
            };
            v.SetValue(Grid.ColumnProperty,2);
            row.Children.Add(v);
            panel.Children.Add(row);
        }
    }

    private sealed class GradeSummary
    {
        public string Grade{get;set;}="";
        public int Male{get;set;}
        public string MalePercent{get;set;}="";
        public int Female{get;set;}
        public string FemalePercent{get;set;}="";
        public int Total{get;set;}
        public string SharePercent{get;set;}="";
    }
}

public sealed class DonutChart : Control
{
    public int Male{get;set;}
    public int Female{get;set;}

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var total=Male+Female;
        double w=Math.Max(10,Bounds.Width); double h=Math.Max(10,Bounds.Height);
        var size=Math.Min(w,h)-20;
        var rect=new Rect((w-size)/2,(h-size)/2,size,size);

        if(total<=0)
        {
            context.DrawEllipse(MainWindow.Brush("#E2E8F0"),null,rect.Center,size/2,size/2);
            return;
        }

        DrawSlice(context,rect,-90,360.0*Male/total,MainWindow.Brush("#00796B"));
        DrawSlice(context,rect,-90+360.0*Male/total,360.0*Female/total,MainWindow.Brush("#E91E63"));

        var inner=size*0.55;
        context.DrawEllipse(MainWindow.Brush("#FFFFFF"),null,rect.Center,inner/2,inner/2);
        var text=new FormattedText(total.ToString("#,0"),System.Globalization.CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
            new Typeface("Arial",FontStyle.Normal,FontWeight.Bold),22,MainWindow.Brush("#0E2554"));
        context.DrawText(text,new Point(rect.Center.X-text.Width/2,rect.Center.Y-text.Height/2));
    }

    private static void DrawSlice(DrawingContext context,Rect rect,double startDeg,double sweepDeg,IBrush brush)
    {
        if(sweepDeg<=0)return;
        if(sweepDeg>=359.999)
        {
            context.DrawEllipse(brush,null,rect.Center,rect.Width/2,rect.Height/2);
            return;
        }
        double r=rect.Width/2; double cx=rect.Center.X; double cy=rect.Center.Y;
        double a1=startDeg*Math.PI/180.0, a2=(startDeg+sweepDeg)*Math.PI/180.0;
        var p1=new Point(cx+r*Math.Cos(a1),cy+r*Math.Sin(a1));
        var p2=new Point(cx+r*Math.Cos(a2),cy+r*Math.Sin(a2));
        var geom=new StreamGeometry();
        using(var g=geom.Open())
        {
            g.BeginFigure(rect.Center,true);
            g.LineTo(p1);
            g.ArcTo(p2,new Size(r,r),0,sweepDeg>180,SweepDirection.Clockwise);
            g.LineTo(rect.Center);
            g.EndFigure(true);
        }
        context.DrawGeometry(brush,null,geom);
    }
}

public sealed class StudentsWindow : Window
{
    private readonly ObservableCollection<StudentRecord> shown=new();
    private List<StudentRecord> all=new();
    private readonly DataGrid grid=MainWindow.GridBase();
    private DataGridTextColumn? nameColumn;
    private readonly TextBox search=MainWindow.Field("Search student no, name, grade, room, iqama, phone...");
    private readonly Button genderFilter=MainWindow.LightButton("GENDER: ALL");
    private readonly Button gradeFilter=MainWindow.LightButton("GRADE: ALL");
    private readonly Button roomFilter=MainWindow.LightButton("ROOM: ALL");
    private readonly TextBlock filterSummary=new(){Foreground=MainWindow.Brush("#64748B"),FontSize=11};

    private readonly HashSet<string> selectedGenders=new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> selectedGrades=new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> selectedRooms=new(StringComparer.OrdinalIgnoreCase);

    public StudentsWindow()
    {
        Title="Search Student";
        Width=1580; Height=900; MinWidth=1180; MinHeight=700;
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        ConfigureSearchGrid();
        grid.ItemsSource=shown;
        grid.FontSize=10.5;
        SizeChanged+=(_,_)=>FitSearchColumns();
        Content=Build();
        Opened+=(_,_)=>{WindowState=WindowState.Maximized;FitSearchColumns();};
        MainWindow.ApplyPremiumWindow(this);
        Load();
    }

    private Control Build()
    {
        search.PropertyChanged+=(_,e)=>{if(e.Property==TextBox.TextProperty)Apply();};

        genderFilter.Click+=async(_,_)=>await ShowMultiSelect("Gender",selectedGenders,all.Select(s=>NormalizeGender(s.Gender)).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x).ToList(),genderFilter);
        gradeFilter.Click+=async(_,_)=>await ShowMultiSelect("Grade",selectedGrades,all.Select(s=>s.Grade?.Trim()??"").Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x).ToList(),gradeFilter);
        roomFilter.Click+=async(_,_)=>await ShowMultiSelect("Room",selectedRooms,all.Select(s=>s.Room?.Trim()??"").Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x).ToList(),roomFilter);

        var clear=MainWindow.LightButton("CLEAR FILTERS");
        clear.Click+=(_,_)=>{selectedGenders.Clear();selectedGrades.Clear();selectedRooms.Clear();UpdateFilterButtons();Apply();};

        var add=MainWindow.PrimaryButton("ADD STUDENT");
        add.Click+=async(_,_)=>{var w=new StudentFormWindow();await w.ShowDialog(this);if(w.Saved)Load();};
        var edit=MainWindow.LightButton("EDIT");edit.Click+=async(_,_)=>await Edit();
        var profile=MainWindow.LightButton("PROFILE");profile.Click+=async(_,_)=>await Profile();
        var del=MainWindow.LightButton("DELETE");del.Click+=async(_,_)=>await Delete();
        var xls=MainWindow.LightButton("EXPORT EXCEL");xls.Click+=async(_,_)=>await Export("xlsx");
        var pdf=MainWindow.LightButton("EXPORT PDF");pdf.Click+=async(_,_)=>await Export("pdf");
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{
            Margin=new Thickness(18),
            RowDefinitions=RowDefinitions.Parse("Auto,Auto,*")
        };

        var hero=MainWindow.PageHero(
            "STUDENT RECORDS","SEARCH STUDENTS",
            "Search, filter, review and export the active student register",
            add,edit,profile,del,xls,pdf,back
        );
        root.Children.Add(hero);

        var controlArea=new Grid{
            Margin=new Thickness(0,10,0,9),
            ColumnDefinitions=ColumnDefinitions.Parse("1.2*,1.8*")
        };

        var searchBox=MainWindow.PremiumSection(
            "SMART SEARCH","Searches across student no, name, grade, room, iqama and phone",
            new Grid{
                ColumnDefinitions=ColumnDefinitions.Parse("Auto,*"),
                Children={
                    new Border{
                        Width=36,Height=36,CornerRadius=new CornerRadius(12),
                        Background=MainWindow.PremiumGradient("#173E78","#0E2554"),
                        Child=new TextBlock{
                            Text="⌕",FontSize=19,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#FFFFFF"),
                            HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center
                        }
                    }
                }
            },
            "#163B72"
        );
        var searchGrid=(Grid)((Grid)searchBox.Child!).Children[1];
        search.Margin=new Thickness(9,0,0,0);
        search.SetValue(Grid.ColumnProperty,1);
        searchGrid.Children.Add(search);
        searchBox.Margin=new Thickness(0,0,5,0);
        controlArea.Children.Add(searchBox);

        var filterBody=new Grid{RowDefinitions=RowDefinitions.Parse("Auto,Auto")};
        var filterButtons=MainWindow.Row(genderFilter,gradeFilter,roomFilter,clear);
        filterBody.Children.Add(filterButtons);
        filterSummary.Margin=new Thickness(2,7,0,0);
        filterSummary.SetValue(Grid.RowProperty,1);
        filterBody.Children.Add(filterSummary);

        var filters=MainWindow.PremiumSection(
            "MULTI-SELECT FILTERS","Combine gender, grade and room selections",
            filterBody,"#0D9488"
        );
        filters.Margin=new Thickness(5,0,0,0);
        filters.SetValue(Grid.ColumnProperty,1);
        controlArea.Children.Add(filters);

        controlArea.SetValue(Grid.RowProperty,1);
        root.Children.Add(controlArea);

        var tableShell=MainWindow.PremiumSection(
            "STUDENT REGISTER","The table always reflects your current search and filters",
            grid,"#6D4BC3"
        );
        tableShell.SetValue(Grid.RowProperty,2);
        root.Children.Add(tableShell);

        return root;
    }

    private void ConfigureSearchGrid()
    {
        grid.Columns.Clear();

        grid.Columns.Add(new DataGridTextColumn{Header="Student No",Binding=new Binding("StudentNo"),Width=new DataGridLength(92)});
        nameColumn=new DataGridTextColumn{Header="Name",Binding=new Binding("Name"),Width=new DataGridLength(260)};
        grid.Columns.Add(nameColumn);
        grid.Columns.Add(new DataGridTextColumn{Header="Gender",Binding=new Binding("Gender"),Width=new DataGridLength(76)});
        grid.Columns.Add(new DataGridTextColumn{Header="Iquama",Binding=new Binding("Iquama"),Width=new DataGridLength(112)});
        grid.Columns.Add(new DataGridTextColumn{Header="Date of Birth",Binding=new Binding("DateOfBirth"),Width=new DataGridLength(108)});
        grid.Columns.Add(new DataGridTextColumn{Header="Grade",Binding=new Binding("Grade"),Width=new DataGridLength(68)});
        grid.Columns.Add(new DataGridTextColumn{Header="Room",Binding=new Binding("Room"),Width=new DataGridLength(64)});
        grid.Columns.Add(new DataGridTextColumn{Header="Phone No",Binding=new Binding("Phone1"),Width=new DataGridLength(104)});
        grid.Columns.Add(new DataGridTextColumn{Header="Phone No2",Binding=new Binding("Phone2"),Width=new DataGridLength(104)});
        grid.Columns.Add(new DataGridTextColumn{Header="Phone No3",Binding=new Binding("Phone3"),Width=new DataGridLength(104)});
        grid.Columns.Add(new DataGridTextColumn{Header="Phone No4",Binding=new Binding("Phone4"),Width=new DataGridLength(104)});

        grid.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty,ScrollBarVisibility.Disabled);
        grid.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty,ScrollBarVisibility.Auto);
    }

    private static double SmartWidth(string header,IEnumerable<string?> values,double min,double max,double charWidth=7.0)
    {
        var maxChars=Math.Max(
            header.Length,
            values.Select(v=>(v??"").Trim().Length).DefaultIfEmpty(0).Max()
        );
        return Math.Clamp(28+maxChars*charWidth,min,max);
    }

    private void FitSearchColumns()
    {
        if(grid.Columns.Count<11 || nameColumn is null)return;

        IEnumerable<StudentRecord> rows=shown.Count>0?shown:all;
        var widths=new double[11];

        widths[0]=SmartWidth("Student No",rows.Select(x=>x.StudentNo),92,118,6.8);
        widths[1]=SmartWidth("Name",rows.Select(x=>x.Name),220,460,7.6);
        widths[2]=SmartWidth("Gender",rows.Select(x=>x.Gender),74,92,6.8);
        widths[3]=SmartWidth("Iquama",rows.Select(x=>x.Iquama),100,138,6.9);
        widths[4]=SmartWidth("Date of Birth",rows.Select(x=>x.DateOfBirth),108,128,6.8);
        widths[5]=SmartWidth("Grade",rows.Select(x=>x.Grade),66,82,6.8);
        widths[6]=SmartWidth("Room",rows.Select(x=>x.Room),62,76,6.8);
        widths[7]=SmartWidth("Phone No",rows.Select(x=>x.Phone1),98,126,6.8);
        widths[8]=SmartWidth("Phone No2",rows.Select(x=>x.Phone2),98,126,6.8);
        widths[9]=SmartWidth("Phone No3",rows.Select(x=>x.Phone3),98,126,6.8);
        widths[10]=SmartWidth("Phone No4",rows.Select(x=>x.Phone4),98,126,6.8);

        // Use the maximized client area efficiently. The Name column receives spare width first.
        var usable=Math.Max(1120,ClientSize.Width-82);
        var total=widths.Sum();

        if(total<usable)
        {
            var spare=usable-total;
            var nameGrowth=Math.Min(spare,460-widths[1]);
            widths[1]+=nameGrowth;
            spare-=nameGrowth;

            if(spare>0)
            {
                // Spread any remaining space across phone and identifier columns instead of leaving a blank strip.
                var targets=new[]{0,3,4,7,8,9,10};
                var each=spare/targets.Length;
                foreach(var i in targets)widths[i]+=each;
            }
        }
        else if(total>usable)
        {
            // Preserve readable minimums; shrink the flexible Name column before any factual fields.
            var over=total-usable;
            var shrink=Math.Min(over,widths[1]-220);
            widths[1]-=shrink;
            over-=shrink;

            if(over>0)
            {
                var flexible=new[]{7,8,9,10,3};
                foreach(var i in flexible)
                {
                    if(over<=0)break;
                    var min=i==3?100:98;
                    var can=Math.Max(0,widths[i]-min);
                    var take=Math.Min(can,over);
                    widths[i]-=take;
                    over-=take;
                }
            }
        }

        for(var i=0;i<grid.Columns.Count && i<widths.Length;i++)
            grid.Columns[i].Width=new DataGridLength(widths[i]);
    }

    private void Load()
    {
        try
        {
            all=ExcelRepository.LoadStudents().Rows.Cast<DataRow>().Select(StudentRecord.From).ToList();
            UpdateFilterButtons();
            Apply();
        }
        catch(Exception ex)
        {
            _=Ui.Alert(this,"Database Error",ex.Message);
        }
    }

    private void Apply()
    {
        var q=(search.Text??"").Trim();

        var filtered=all.Where(s=>{
            var text=$"{s.StudentNo} {s.Name} {s.Gender} {s.Iquama} {s.DateOfBirth} {s.Grade} {s.Room} {s.Phone1} {s.Phone2} {s.Phone3} {s.Phone4}";
            if(q.Length>0 && !text.Contains(q,StringComparison.OrdinalIgnoreCase)) return false;

            var g=NormalizeGender(s.Gender);
            if(selectedGenders.Count>0 && !selectedGenders.Contains(g)) return false;

            var gr=s.Grade?.Trim()??"";
            if(selectedGrades.Count>0 && !selectedGrades.Contains(gr)) return false;

            var rm=s.Room?.Trim()??"";
            if(selectedRooms.Count>0 && !selectedRooms.Contains(rm)) return false;

            return true;
        }).ToList();

        shown.Clear();
        foreach(var s in filtered) shown.Add(s);
        FitSearchColumns();

        var parts=new List<string>();
        if(selectedGenders.Count>0) parts.Add($"Gender: {string.Join(", ",selectedGenders)}");
        if(selectedGrades.Count>0) parts.Add($"Grade: {string.Join(", ",selectedGrades)}");
        if(selectedRooms.Count>0) parts.Add($"Room: {string.Join(", ",selectedRooms)}");
        filterSummary.Text=(parts.Count==0?"No active filters":string.Join("  ·  ",parts))+$"  ·  {shown.Count:#,0} students";
    }

    private async Task ShowMultiSelect(string title,HashSet<string> selected,List<string> values,Button ownerButton)
    {
        var dialog=new Window{
            Title=$"Select {title}",
            Width=420,
            Height=Math.Min(620,220+values.Count*34),
            MinHeight=300,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=MainWindow.Brush("#EEF3F8")
        };

        var checks=new List<CheckBox>();
        var list=new StackPanel{Spacing=4};

        foreach(var value in values)
        {
            var cb=new CheckBox{
                Content=value,
                IsChecked=selected.Contains(value),
                Margin=new Thickness(4,2)
            };
            checks.Add(cb);
            list.Children.Add(cb);
        }

        var selectAll=MainWindow.LightButton("SELECT ALL");
        selectAll.Click+=(_,_)=>{foreach(var cb in checks)cb.IsChecked=true;};

        var clear=MainWindow.LightButton("CLEAR");
        clear.Click+=(_,_)=>{foreach(var cb in checks)cb.IsChecked=false;};

        var apply=MainWindow.PrimaryButton("APPLY");
        apply.Click+=(_,_)=>{
            selected.Clear();
            foreach(var cb in checks)
                if(cb.IsChecked==true && cb.Content is string s) selected.Add(s);
            dialog.Close(true);
        };

        var cancel=MainWindow.SecondaryButton("CANCEL");
        cancel.Click+=(_,_)=>dialog.Close(false);

        var root=new Grid{
            Margin=new Thickness(18),
            RowDefinitions=RowDefinitions.Parse("Auto,*,Auto")
        };
        root.Children.Add(new StackPanel{Spacing=4,Children={
            MainWindow.Header($"SELECT {title.ToUpperInvariant()}",20),
            new TextBlock{Text="Choose one or more values",Foreground=MainWindow.Brush("#64748B")}
        }});

        var scroll=new ScrollViewer{Content=list,Margin=new Thickness(0,12,0,12)};
        scroll.SetValue(Grid.RowProperty,1);
        root.Children.Add(scroll);

        var footer=MainWindow.Row(selectAll,clear,apply,cancel);
        footer.SetValue(Grid.RowProperty,2);
        root.Children.Add(footer);

        dialog.Content=root;
        var result=await dialog.ShowDialog<bool>(this);
        if(result)
        {
            UpdateFilterButtons();
            Apply();
        }
    }

    private void UpdateFilterButtons()
    {
        genderFilter.Content=selectedGenders.Count==0?"GENDER: ALL":$"GENDER: {selectedGenders.Count} SELECTED";
        gradeFilter.Content=selectedGrades.Count==0?"GRADE: ALL":$"GRADE: {selectedGrades.Count} SELECTED";
        roomFilter.Content=selectedRooms.Count==0?"ROOM: ALL":$"ROOM: {selectedRooms.Count} SELECTED";
    }

    private static string NormalizeGender(string? g)
    {
        var v=(g??"").Trim();
        if(v.Equals("M",StringComparison.OrdinalIgnoreCase)||v.Equals("Male",StringComparison.OrdinalIgnoreCase)||v.Equals("Boy",StringComparison.OrdinalIgnoreCase))return "Male";
        if(v.Equals("F",StringComparison.OrdinalIgnoreCase)||v.Equals("Female",StringComparison.OrdinalIgnoreCase)||v.Equals("Girl",StringComparison.OrdinalIgnoreCase))return "Female";
        return v;
    }

    private async Task Edit()
    {
        if(grid.SelectedItem is not StudentRecord s){await Ui.Alert(this,"Edit","Select a student first.");return;}
        var w=new StudentFormWindow(s);
        await w.ShowDialog(this);
        if(w.Saved)Load();
    }

    private async Task Profile()
    {
        if(grid.SelectedItem is not StudentRecord s){await Ui.Alert(this,"Profile","Select a student first.");return;}
        await new StudentProfileWindow(s).ShowDialog(this);
        Load();
    }

    private async Task Delete()
    {
        if(grid.SelectedItem is not StudentRecord s){await Ui.Alert(this,"Delete","Select a student first.");return;}
        if(await Ui.Confirm(this,"Delete Student",$"Move {s.StudentNo} - {s.Name} to Deleted Students?"))
        {
            try{ExcelRepository.DeleteStudent(s.StudentNo);Load();}
            catch(Exception ex){await Ui.Alert(this,"Delete Error",ex.Message);}
        }
    }

    private DataTable BuildCurrentViewTable()
    {
        var table=new DataTable();
        table.Columns.Add("Student No");
        table.Columns.Add("Name");
        table.Columns.Add("Gender");
        table.Columns.Add("Iquama");
        table.Columns.Add("Date of Birth");
        table.Columns.Add("Grade");
        table.Columns.Add("Room");
        table.Columns.Add("Phone No");
        table.Columns.Add("Phone No2");
        table.Columns.Add("Phone No3");
        table.Columns.Add("Phone No4");

        foreach(var s in shown)
        {
            var row=table.NewRow();
            row["Student No"]=s.StudentNo??"";
            row["Name"]=s.Name??"";
            row["Gender"]=s.Gender??"";
            row["Iquama"]=s.Iquama??"";
            row["Date of Birth"]=s.DateOfBirth??"";
            row["Grade"]=s.Grade??"";
            row["Room"]=s.Room??"";
            row["Phone No"]=s.Phone1??"";
            row["Phone No2"]=s.Phone2??"";
            row["Phone No3"]=s.Phone3??"";
            row["Phone No4"]=s.Phone4??"";
            table.Rows.Add(row);
        }

        return table;
    }

    private string BuildExportFilterSummary()
    {
        var parts=new List<string>();
        var q=(search.Text??"").Trim();
        if(q.Length>0) parts.Add($"Search: {q}");
        if(selectedGenders.Count>0) parts.Add($"Gender: {string.Join(", ",selectedGenders.OrderBy(x=>x))}");
        if(selectedGrades.Count>0) parts.Add($"Grade: {string.Join(", ",selectedGrades.OrderBy(x=>x))}");
        if(selectedRooms.Count>0) parts.Add($"Room: {string.Join(", ",selectedRooms.OrderBy(x=>x))}");
        if(parts.Count==0) parts.Add("Filters: All students");
        parts.Add($"Records: {shown.Count:#,0}");
        return string.Join(" | ",parts);
    }

    private async Task Export(string ext)
    {
        try
        {
            // Export exactly the current Search Students view, never reload the full database here.
            var table=BuildCurrentViewTable();
            var summary=BuildExportFilterSummary();
            var path=MainWindow.ExportPath("Student_Search_Filtered",ext);
            if(ext=="xlsx")
                ReportExportService.ExportStudentsExcel(path,table,"Student Search",summary);
            else
                PremiumPdfExports.ExportSearchStudentsPdf(
                    path,
                    shown.ToList(),
                    summary,
                    AppSettingsManager.Current.SchoolName
                );
            await Ui.Alert(this,"Export Complete",$"{table.Rows.Count:#,0} displayed students exported.\n{path}");
        }
        catch(Exception ex){await Ui.Alert(this,"Export Error",ex.Message);}
    }
}

public sealed class StudentProfileWindow : Window
{
    private readonly StudentRecord student; private readonly DataGrid activity=MainWindow.GridBase();
    public StudentProfileWindow(StudentRecord s){student=s;Title="Student Profile";Width=1180;Height=820;MinWidth=900;MinHeight=620;WindowStartupLocation=WindowStartupLocation.CenterOwner;MainWindow.Add(activity,"Date / Time","DateTimeText",170);MainWindow.Add(activity,"Action","Action",140);MainWindow.Add(activity,"Details","Details",520);Content=Build();MainWindow.ApplyPremiumWindow(this);LoadActivity();}
    private Control Build()
    {
        var edit=MainWindow.PrimaryButton("EDIT");
        edit.Click+=async(_,_)=>{var w=new StudentFormWindow(student);await w.ShowDialog(this);if(w.Saved)Close();};
        var del=MainWindow.LightButton("DELETE");
        del.Click+=async(_,_)=>{if(await Ui.Confirm(this,"Delete Student",$"Move {student.Name} to Deleted Students?")){ExcelRepository.DeleteStudent(student.StudentNo);Close();}};
        var pdf=MainWindow.LightButton("PDF");pdf.Click+=async(_,_)=>await Pdf(false);
        var print=MainWindow.LightButton("PRINT");print.Click+=async(_,_)=>await Pdf(true);
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "STUDENT RECORD","STUDENT PROFILE",
            $"{student.StudentNo}  ·  {student.Name}",
            edit,del,print,pdf,back
        ));

        var details=new Grid{
            ColumnDefinitions=ColumnDefinitions.Parse("150,*,150,*"),
            RowDefinitions=RowDefinitions.Parse("Auto,Auto,Auto,Auto,Auto")
        };
        AddD(details,0,0,"Student No",student.StudentNo);
        AddD(details,0,1,"Name",student.Name);
        AddD(details,1,0,"Gender",student.Gender);
        AddD(details,1,1,"Iquama",student.Iquama);
        AddD(details,2,0,"Date of Birth",student.DateOfBirth);
        AddD(details,2,1,"Grade",student.Grade);
        AddD(details,3,0,"Room",student.Room);
        AddD(details,3,1,"Phone",student.Phone1);
        AddD(details,4,0,"Phone 2",student.Phone2);
        AddD(details,4,1,"Phone 3 / 4",$"{student.Phone3}  {student.Phone4}");

        var identity=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("Auto,*")};
        var initial=string.IsNullOrWhiteSpace(student.Name)?"S":student.Name.Trim()[0].ToString().ToUpperInvariant();
        identity.Children.Add(new Border{
            Width=66,Height=66,CornerRadius=new CornerRadius(21),
            Background=MainWindow.PremiumGradient("#0F9B88","#0E5F70"),
            Effect=MainWindow.PremiumShadow(0.15,15,0,4),
            Child=new TextBlock{
                Text=initial,FontSize=25,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#FFFFFF"),
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center
            }
        });
        var identityText=new StackPanel{Margin=new Thickness(14,5,0,0),Spacing=3,Children={
            new TextBlock{Text=student.Name,FontSize=20,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#0E2554")},
            new TextBlock{Text=$"{student.Grade}  ·  Room {student.Room}  ·  {student.Gender}",FontSize=11,Foreground=MainWindow.Brush("#64748B")}
        }};
        identityText.SetValue(Grid.ColumnProperty,1);identity.Children.Add(identityText);

        var detailContent=new Grid{RowDefinitions=RowDefinitions.Parse("Auto,Auto")};
        detailContent.Children.Add(identity);
        details.Margin=new Thickness(0,14,0,0);
        details.SetValue(Grid.RowProperty,1);
        detailContent.Children.Add(details);

        var detailCard=MainWindow.PremiumSection("PROFILE DETAILS","Core student information",detailContent,"#0D9488");
        detailCard.Margin=new Thickness(0,10,0,9);
        detailCard.SetValue(Grid.RowProperty,1);
        root.Children.Add(detailCard);

        var activityCard=MainWindow.PremiumSection("ACTIVITY HISTORY","Actions recorded for this student",activity,"#6D4BC3");
        activityCard.SetValue(Grid.RowProperty,2);
        root.Children.Add(activityCard);

        return root;
    }

    private void AddD(Grid g,int r,int c,string l,string v){var label=new TextBlock{Text=l,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#475569"),Margin=new Thickness(4,8)};label.SetValue(Grid.RowProperty,r);label.SetValue(Grid.ColumnProperty,c*2);var val=new TextBlock{Text=v,Margin=new Thickness(4,8),TextWrapping=TextWrapping.Wrap};val.SetValue(Grid.RowProperty,r);val.SetValue(Grid.ColumnProperty,c*2+1);g.Children.Add(label);g.Children.Add(val);}
    private void LoadActivity(){try{var t=ActivityLogRepository.LoadActivityLog();activity.ItemsSource=t.Rows.Cast<DataRow>().Where(r=>(r.Table.Columns.Contains("Student No")?Convert.ToString(r["Student No"]):"")?.Trim()==student.StudentNo).Select(ActivityRecord.From).ToList();}catch{activity.ItemsSource=Array.Empty<ActivityRecord>();}}
    private async Task Pdf(bool open){try{var path=MainWindow.ExportPath($"Student_Profile_{student.StudentNo}","pdf");ReportExportService.ExportStudentProfilePdf(path,ExcelRepository.GetStudentByNo(student.StudentNo),ActivityLogRepository.LoadActivityLog());if(open)await MainWindow.OpenPdfAfterExport(this,path);else await Ui.Alert(this,"PDF Export Complete",path);}catch(Exception ex){await Ui.Alert(this,"PDF Error",ex.Message);}}
}

public sealed class DeletedStudentsWindow : Window
{
    private readonly ObservableCollection<StudentRecord> shown=new();private List<StudentRecord> all=new();private readonly DataGrid grid=MainWindow.GridBase();private readonly TextBox search=MainWindow.Field("Search deleted students...");
    public DeletedStudentsWindow(){Title="Deleted Students";Width=1320;Height=760;WindowStartupLocation=WindowStartupLocation.CenterOwner;MainWindow.AddStudentColumns(grid);grid.ItemsSource=shown;Content=Build();MainWindow.ApplyPremiumWindow(this);Load();}
    private Control Build()
    {
        search.PropertyChanged+=(_,e)=>{if(e.Property==TextBox.TextProperty)Apply();};
        var restore=MainWindow.PrimaryButton("RESTORE");
        restore.Click+=async(_,_)=>{
            if(grid.SelectedItem is not StudentRecord s){await Ui.Alert(this,"Restore","Select a student first.");return;}
            try{ExcelRepository.RestoreDeletedStudent(s.StudentNo);Load();}catch(Exception ex){await Ui.Alert(this,"Restore Error",ex.Message);}
        };
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "RECOVERY","DELETED STUDENTS",
            "Review and restore student records from the deleted register",
            restore,back
        ));

        var searchCard=MainWindow.PremiumSection("SEARCH DELETED RECORDS","Find a deleted student before restoring",search,"#835CCB");
        searchCard.Margin=new Thickness(0,10,0,9);
        searchCard.SetValue(Grid.RowProperty,1);
        root.Children.Add(searchCard);

        var table=MainWindow.PremiumSection("DELETED REGISTER","Select a row and use Restore",grid,"#6D4BC3");
        table.SetValue(Grid.RowProperty,2);
        root.Children.Add(table);
        return root;
    }

    private void Load(){try{all=ExcelRepository.LoadDeletedStudents().Rows.Cast<DataRow>().Select(StudentRecord.From).ToList();Apply();}catch(Exception ex){_=Ui.Alert(this,"Database Error",ex.Message);}}
    private void Apply(){var q=(search.Text??"").Trim();shown.Clear();foreach(var s in all.Where(s=>q.Length==0||$"{s.StudentNo} {s.Name} {s.Grade} {s.Room} {s.Iquama}".Contains(q,StringComparison.OrdinalIgnoreCase)))shown.Add(s);}
}

public sealed class ActivityLogWindow : Window
{
    private readonly DataGrid grid=MainWindow.GridBase();private readonly TextBox search=MainWindow.Field("Search action, student, details...");private readonly ComboBox action=new(){MinWidth=180};private DataTable all=new();
    public ActivityLogWindow(){Title="Activity Log";Width=1380;Height=800;WindowStartupLocation=WindowStartupLocation.CenterOwner;MainWindow.Add(grid,"Date / Time","DateTimeText",170);MainWindow.Add(grid,"Action","Action",150);MainWindow.Add(grid,"Student No","StudentNo",110);MainWindow.Add(grid,"Student Name","StudentName",220);MainWindow.Add(grid,"Details","Details",620);Content=Build();MainWindow.ApplyPremiumWindow(this);Load();}
    private Control Build()
    {
        search.PropertyChanged+=(_,e)=>{if(e.Property==TextBox.TextProperty)Apply();};
        action.SelectionChanged+=(_,_)=>Apply();

        var xls=MainWindow.LightButton("EXPORT EXCEL");xls.Click+=async(_,_)=>await Export("xlsx");
        var pdf=MainWindow.LightButton("EXPORT PDF");pdf.Click+=async(_,_)=>await Export("pdf");
        var refresh=MainWindow.PrimaryButton("REFRESH");refresh.Click+=(_,_)=>Load();
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "AUDIT & CONTROL","ACTIVITY LOG",
            "Trace administrator actions and student record activity",
            refresh,xls,pdf,back
        ));

        var controls=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,220")};
        search.Margin=new Thickness(0,0,8,0);controls.Children.Add(search);
        action.Margin=new Thickness(8,0,0,0);action.SetValue(Grid.ColumnProperty,1);controls.Children.Add(action);

        var filters=MainWindow.PremiumSection("ACTIVITY FILTERS","Search details and filter by action type",controls,"#2871E5");
        filters.Margin=new Thickness(0,10,0,9);
        filters.SetValue(Grid.RowProperty,1);
        root.Children.Add(filters);

        var table=MainWindow.PremiumSection("AUDIT TRAIL","Chronological application activity",grid,"#1E54D2");
        table.SetValue(Grid.RowProperty,2);
        root.Children.Add(table);
        return root;
    }

    private void Load(){try{all=ActivityLogRepository.LoadActivityLog();var acts=new[]{"All"}.Concat(all.Rows.Cast<DataRow>().Select(r=>Convert.ToString(r["Action"])?.Trim()??"").Where(x=>x.Length>0).Distinct().OrderBy(x=>x)).ToList();action.ItemsSource=acts;action.SelectedIndex=0;Apply();}catch(Exception ex){_=Ui.Alert(this,"Activity Log",ex.Message);}}
    private void Apply(){var q=(search.Text??"").Trim();var a=action.SelectedItem?.ToString()??"All";grid.ItemsSource=all.Rows.Cast<DataRow>().Select(ActivityRecord.From).Where(x=>(a=="All"||x.Action.Equals(a,StringComparison.OrdinalIgnoreCase))&&(q.Length==0||$"{x.DateTimeText} {x.Action} {x.StudentNo} {x.StudentName} {x.Details}".Contains(q,StringComparison.OrdinalIgnoreCase))).ToList();}
    private async Task Export(string ext){try{var p=MainWindow.ExportPath("Activity_Log",ext);if(ext=="xlsx")ReportExportService.ExportActivityExcel(p,all,$"Activities: {all.Rows.Count:#,0}");else ReportExportService.ExportActivityPdf(p,all,$"Activities: {all.Rows.Count:#,0}");await Ui.Alert(this,"Export Complete",p);}catch(Exception ex){await Ui.Alert(this,"Export Error",ex.Message);}}
}

public sealed class DataQualityWindow : Window
{
    private readonly DataGrid grid=MainWindow.GridBase();private DataTable table=new();
    public DataQualityWindow(){Title="Data Quality";Width=1280;Height=760;WindowStartupLocation=WindowStartupLocation.CenterOwner;Content=Build();MainWindow.ApplyPremiumWindow(this);Load();}
    private Control Build()
    {
        var refresh=MainWindow.PrimaryButton("REFRESH");refresh.Click+=(_,_)=>Load();
        var xls=MainWindow.LightButton("EXPORT EXCEL");xls.Click+=async(_,_)=>await Export("xlsx");
        var pdf=MainWindow.LightButton("EXPORT PDF");pdf.Click+=async(_,_)=>await Export("pdf");
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "QUALITY CONTROL","DATA QUALITY",
            "Identify missing, invalid or inconsistent student information",
            refresh,xls,pdf,back
        ));

        var table=MainWindow.PremiumSection("QUALITY FINDINGS","Current data issues detected in the student register",grid,"#D87922");
        table.Margin=new Thickness(0,10,0,0);
        table.SetValue(Grid.RowProperty,1);
        root.Children.Add(table);
        return root;
    }

    private void Load(){try{table=DataQualityScanner.ScanStudents();grid.Columns.Clear();foreach(DataColumn c in table.Columns)MainWindow.Add(grid,c.ColumnName,c.ColumnName,Math.Clamp(c.ColumnName.Length*14,100,300));grid.ItemsSource=table.DefaultView;}catch(Exception ex){_=Ui.Alert(this,"Data Quality",ex.Message);}}
    private async Task Export(string ext){try{var p=MainWindow.ExportPath("Data_Quality",ext);if(ext=="xlsx")ReportExportService.ExportDataQualityExcel(p,table,$"Issues: {table.Rows.Count:#,0}");else ReportExportService.ExportDataQualityPdf(p,table,$"Issues: {table.Rows.Count:#,0}");await Ui.Alert(this,"Export Complete",p);}catch(Exception ex){await Ui.Alert(this,"Export Error",ex.Message);}}
}

public sealed class ImportWizardWindow : Window
{
    private readonly TextBox file=MainWindow.Field("Excel workbook path");private readonly DataGrid preview=MainWindow.GridBase();private DataTable? data;
    public ImportWizardWindow(){Title="Import Students";Width=1200;Height=760;WindowStartupLocation=WindowStartupLocation.CenterOwner;Content=Build();MainWindow.ApplyPremiumWindow(this);}
    private Control Build()
    {
        var browse=MainWindow.PrimaryButton("SELECT EXCEL");browse.Click+=async(_,_)=>await Browse();
        var load=MainWindow.LightButton("PREVIEW");load.Click+=async(_,_)=>await LoadPreview(file.Text??"");
        var import=MainWindow.PrimaryButton("IMPORT STUDENTS");import.Click+=async(_,_)=>await Import();
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "DATA INTAKE","IMPORT STUDENTS",
            "Preview workbook rows before importing them into the local student database",
            import,back
        ));

        var sourceGrid=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto,Auto")};
        file.Margin=new Thickness(0,0,8,0);sourceGrid.Children.Add(file);
        browse.SetValue(Grid.ColumnProperty,1);sourceGrid.Children.Add(browse);
        load.Margin=new Thickness(8,0,0,0);load.SetValue(Grid.ColumnProperty,2);sourceGrid.Children.Add(load);

        var source=MainWindow.PremiumSection("SOURCE WORKBOOK","Select an Excel workbook and verify its rows",sourceGrid,"#1689C4");
        source.Margin=new Thickness(0,10,0,9);
        source.SetValue(Grid.RowProperty,1);
        root.Children.Add(source);

        var table=MainWindow.PremiumSection("IMPORT PREVIEW","No records are imported until you confirm",preview,"#0D9488");
        table.SetValue(Grid.RowProperty,2);
        root.Children.Add(table);
        return root;
    }

    private async Task Browse(){try{var fs=await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions{Title="Import Students from Excel",AllowMultiple=false,FileTypeFilter=new[]{new FilePickerFileType("Excel workbook"){Patterns=new[]{"*.xlsx","*.xlsm"}}}});var f=fs.FirstOrDefault();if(f is null)return;var p=f.TryGetLocalPath();if(string.IsNullOrWhiteSpace(p))return;file.Text=p;await LoadPreview(p);}catch(Exception ex){await Ui.Alert(this,"Import",ex.Message);}}
    private async Task LoadPreview(string path){try{if(!File.Exists(path))throw new Exception("Excel file not found.");data=ReadWorkbook(path);preview.Columns.Clear();foreach(DataColumn c in data.Columns)MainWindow.Add(preview,c.ColumnName,c.ColumnName,Math.Clamp(c.ColumnName.Length*14,90,180));preview.ItemsSource=data.DefaultView;}catch(Exception ex){await Ui.Alert(this,"Preview Error",ex.Message);}}
    private async Task Import(){try{if(data is null||data.Rows.Count==0)throw new Exception("Load a workbook preview first.");var count=ExcelRepository.ImportStudentsBatch(data);await Ui.Alert(this,"Import Complete",$"{count:#,0} students imported successfully.");Close();}catch(Exception ex){await Ui.Alert(this,"Import Error",ex.Message);}}
    private static DataTable ReadWorkbook(string path){string[] fields={"Student No","Name","Gender","Iquama","Date of Birth","Grade","Room","Phone No","Phone No2","Phone No3","Phone No4"};var dt=new DataTable();foreach(var f in fields)dt.Columns.Add(f);using var wb=new XLWorkbook(path);var ws=wb.Worksheets.First();var headers=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);var last=ws.LastColumnUsed()?.ColumnNumber()??0;for(int c=1;c<=last;c++){var h=ws.Cell(1,c).GetFormattedString().Trim();if(h.Length>0&&!headers.ContainsKey(h))headers[h]=c;}if(!headers.ContainsKey("Student No")||!headers.ContainsKey("Name"))throw new Exception("Workbook must contain Student No and Name headers in row 1.");var end=ws.LastRowUsed()?.RowNumber()??1;for(int r=2;r<=end;r++){var row=dt.NewRow();bool any=false;foreach(var f in fields){var v=headers.TryGetValue(f,out var c)?ws.Cell(r,c).GetFormattedString().Trim():"";row[f]=v;if(v.Length>0)any=true;}if(any)dt.Rows.Add(row);}return dt;}
}

public sealed class SettingsWindow : Window
{
    private readonly TextBox school=MainWindow.Field(),db=MainWindow.Field(),export=MainWindow.Field();private readonly CheckBox backup=new(){Content="Automatic backup enabled"};private readonly NumericUpDown retention=new(){Minimum=1,Maximum=365,Width=130};
    public SettingsWindow(){Title="Settings";Width=980;Height=820;WindowStartupLocation=WindowStartupLocation.CenterOwner;Content=Build();MainWindow.ApplyPremiumWindow(this);Load();}
    private Control Build()
    {
        var save=MainWindow.PrimaryButton("SAVE");save.Click+=async(_,_)=>await Save();
        var reset=MainWindow.LightButton("RESET DEFAULTS");
        reset.Click+=async(_,_)=>{if(await Ui.Confirm(this,"Reset Settings","Reset application settings to defaults?")){AppSettingsManager.ResetToDefaults();Load();}};
        var pass=MainWindow.LightButton("CHANGE PASSWORD");pass.Click+=async(_,_)=>await new ChangePasswordWindow().ShowDialog(this);
        var back=MainWindow.SecondaryButton("← BACK");back.Click+=(_,_)=>Close();

        var root=new Grid{Margin=new Thickness(18),RowDefinitions=RowDefinitions.Parse("Auto,*")};
        root.Children.Add(MainWindow.PageHero(
            "APPLICATION CONTROL","SETTINGS",
            "Configure the local database, backups, exports and administrator security",
            save,reset,pass,back
        ));

        var content=new Grid{
            Margin=new Thickness(0,10,0,0),
            ColumnDefinitions=ColumnDefinitions.Parse("*,*"),
            RowDefinitions=RowDefinitions.Parse("*,*")
        };

        var appBody=new StackPanel{Spacing=7,Children={
            new TextBlock{Text="School name",FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#475569")},
            school
        }};
        var app=MainWindow.PremiumSection("APPLICATION","School identity displayed throughout the app",appBody,"#0D9488");
        app.Margin=new Thickness(0,0,6,6);content.Children.Add(app);

        var dbBody=new StackPanel{Spacing=7,Children={
            new TextBlock{Text="Database folder",FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#475569")},
            db,
            new TextBlock{Text="Mac default: Documents/StudentsDatabase",FontSize=9,Foreground=MainWindow.Brush("#94A3B8")}
        }};
        var database=MainWindow.PremiumSection("DATABASE","Local Excel database location",dbBody,"#163B72");
        database.Margin=new Thickness(6,0,0,6);database.SetValue(Grid.ColumnProperty,1);content.Children.Add(database);

        var backupBody=new StackPanel{Spacing=8,Children={
            backup,
            new TextBlock{Text="Backup retention count",FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#475569")},
            retention
        }};
        var backupCard=MainWindow.PremiumSection("BACKUP","Automatic local protection and retention",backupBody,"#D87922");
        backupCard.Margin=new Thickness(0,6,6,0);backupCard.SetValue(Grid.RowProperty,1);content.Children.Add(backupCard);

        var securityBody=new StackPanel{Spacing=8,Children={
            new TextBlock{Text="Default export folder",FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#475569")},
            export,
            new Border{Height=1,Background=MainWindow.Brush("#E5EBF1"),Margin=new Thickness(0,4)},
            new TextBlock{Text="ADMINISTRATOR",FontSize=9,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#64748B")},
            new TextBlock{Text=AdminAuthManager.GetAdminUsername(),FontSize=14,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#0E2554")}
        }};
        var security=MainWindow.PremiumSection("EXPORT & SECURITY","Output location and administrator identity",securityBody,"#6D4BC3");
        security.Margin=new Thickness(6,6,0,0);security.SetValue(Grid.RowProperty,1);security.SetValue(Grid.ColumnProperty,1);content.Children.Add(security);

        content.SetValue(Grid.RowProperty,1);
        root.Children.Add(content);
        return root;
    }

    private void Load(){var s=AppSettingsManager.Current;school.Text=s.SchoolName;db.Text=s.DatabaseFolder;export.Text=s.DefaultExportFolder;backup.IsChecked=s.AutomaticBackupEnabled;retention.Value=s.BackupRetentionCount;}
    private async Task Save(){try{AppSettingsManager.UpdateSettings(school.Text??"",db.Text??"",backup.IsChecked==true,(int)(retention.Value??30),export.Text??"");await Ui.Alert(this,"Settings","Settings saved successfully.");}catch(Exception ex){await Ui.Alert(this,"Settings Error",ex.Message);}}
}