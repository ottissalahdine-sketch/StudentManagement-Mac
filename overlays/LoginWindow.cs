using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace StudentManagement.Desktop;

public sealed class LoginWindow : Window
{
    private readonly bool setupMode;
    private readonly TextBox username=MainWindow.Field("Administrator username");
    private readonly TextBox password=MainWindow.Field("Password");
    private readonly TextBox confirm=MainWindow.Field("Confirm password");
    private readonly TextBlock status=new(){FontSize=11,Foreground=MainWindow.Brush("#64748B"),TextWrapping=TextWrapping.Wrap};

    public LoginWindow()
    {
        setupMode=!AdminAuthManager.AdminExists();

        Title="Student Management — Administrator";
        Width=900; Height=610;
        MinWidth=820; MinHeight=570;
        MaxWidth=980; MaxHeight=680;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        CanResize=true;
        Background=MainWindow.PremiumBackground();

        password.PasswordChar='●';
        confirm.PasswordChar='●';

        var known=AdminAuthManager.GetAdminUsername();
        if(!setupMode && !string.IsNullOrWhiteSpace(known))
            username.Text=known;

        Content=Build();
        MainWindow.ApplyPremiumWindow(this);

        KeyDown+=async(_,e)=>{
            if(e.Key==Key.Enter){e.Handled=true;await Submit();}
        };

        Opened+=(_,_)=>{
            if(string.IsNullOrWhiteSpace(username.Text))username.Focus();
            else password.Focus();
        };
    }

    private Control Build()
    {
        var root=new Grid{
            Margin=new Thickness(26),
            ColumnDefinitions=ColumnDefinitions.Parse("0.92*,1.08*")
        };

        // Left cinematic brand panel.
        var leftLayer=new Grid{ClipToBounds=true};
        leftLayer.Children.Add(new Border{
            CornerRadius=new CornerRadius(30),
            Background=MainWindow.PremiumGradient("#081D43","#123D6D"),
            Effect=MainWindow.PremiumShadow(0.24,28,0,10)
        });

        leftLayer.Children.Add(new Border{
            Width=270,Height=270,CornerRadius=new CornerRadius(135),
            HorizontalAlignment=HorizontalAlignment.Left,
            VerticalAlignment=VerticalAlignment.Top,
            Margin=new Thickness(-92,-110,0,0),
            Background=MainWindow.PremiumGradient("#1AA994","#0B7B79"),
            Opacity=0.34
        });

        leftLayer.Children.Add(new Border{
            Width=210,Height=210,CornerRadius=new CornerRadius(105),
            HorizontalAlignment=HorizontalAlignment.Right,
            VerticalAlignment=VerticalAlignment.Bottom,
            Margin=new Thickness(0,0,-74,-88),
            Background=MainWindow.PremiumGradient("#7657D9","#3E2C8F"),
            Opacity=0.30
        });

        var badge=new Border{
            Width=74,Height=74,CornerRadius=new CornerRadius(22),
            Background=new SolidColorBrush(Color.FromArgb(32,255,255,255)),
            BorderBrush=new SolidColorBrush(Color.FromArgb(64,255,255,255)),
            BorderThickness=new Thickness(1),
            Child=new TextBlock{
                Text="SM",FontSize=28,FontWeight=FontWeight.Bold,
                Foreground=MainWindow.Brush("#FFFFFF"),
                HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center
            }
        };

        var brandCopy=new StackPanel{
            Margin=new Thickness(36),
            VerticalAlignment=VerticalAlignment.Center,
            Spacing=14,
            Children={
                badge,
                new TextBlock{
                    Text="STUDENT\nMANAGEMENT",
                    FontSize=35,FontWeight=FontWeight.Bold,
                    Foreground=MainWindow.Brush("#FFFFFF"),
                    LineHeight=38
                },
                new Border{
                    Width=54,Height=4,CornerRadius=new CornerRadius(2),
                    HorizontalAlignment=HorizontalAlignment.Left,
                    Background=MainWindow.PremiumGradient("#40D7C0","#83EAD9")
                },
                new TextBlock{
                    Text="A focused workspace for student records, analytics and school operations.",
                    FontSize=13,Foreground=new SolidColorBrush(Color.FromArgb(205,235,244,255)),
                    TextWrapping=TextWrapping.Wrap,MaxWidth=300,LineHeight=20
                },
                new Border{
                    Margin=new Thickness(0,16,0,0),
                    Padding=new Thickness(14,10),
                    CornerRadius=new CornerRadius(14),
                    Background=new SolidColorBrush(Color.FromArgb(24,255,255,255)),
                    BorderBrush=new SolidColorBrush(Color.FromArgb(45,255,255,255)),
                    BorderThickness=new Thickness(1),
                    Child=new StackPanel{Spacing=3,Children={
                        new TextBlock{Text="SECURE LOCAL WORKSPACE",FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#8FE7DA")},
                        new TextBlock{Text="Administrator access • Local Excel database",FontSize=11,Foreground=MainWindow.Brush("#E7EFF8")}
                    }}
                }
            }
        };
        leftLayer.Children.Add(brandCopy);
        root.Children.Add(leftLayer);

        // Right authentication panel.
        var formTitle=new TextBlock{
            Text=setupMode?"CREATE ADMIN ACCOUNT":"WELCOME BACK",
            FontSize=28,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#0F172A")
        };
        var formSub=new TextBlock{
            Text=setupMode?"Create the administrator account for this installation.":"Sign in to continue to Student Management.",
            FontSize=12,Foreground=MainWindow.Brush("#64748B"),TextWrapping=TextWrapping.Wrap
        };

        var userHost=FieldBlock("USERNAME","Administrator account",username,"◉");
        var passHost=FieldBlock("PASSWORD","Secure administrator password",password,"●");
        var confirmHost=FieldBlock("CONFIRM PASSWORD","Enter the same password again",confirm,"✓");
        confirmHost.IsVisible=setupMode;

        var primary=MainWindow.PrimaryButton(setupMode?"CREATE ACCOUNT":"SIGN IN");
        primary.Height=48; primary.HorizontalAlignment=HorizontalAlignment.Stretch;
        primary.FontWeight=FontWeight.Bold;
        primary.Click+=async(_,_)=>await Submit();

        var close=MainWindow.LightButton("CLOSE");
        close.Height=42; close.HorizontalAlignment=HorizontalAlignment.Stretch;
        close.Click+=(_,_)=>Close();

        status.Text=setupMode
            ?"Password: at least 8 characters, uppercase, lowercase and a number."
            :"Use the same administrator credentials already configured for this application.";

        var cardContent=new StackPanel{Spacing=15,Children={
            new StackPanel{Spacing=5,Children={formTitle,formSub}},
            new Border{Height=1,Background=MainWindow.Brush("#E3EAF1"),Margin=new Thickness(0,3)},
            userHost,passHost,confirmHost,status,primary,close,
            new TextBlock{
                Text="Student Management • Administrator Portal",
                FontSize=10,Foreground=MainWindow.Brush("#94A3B8"),
                HorizontalAlignment=HorizontalAlignment.Center,
                Margin=new Thickness(0,5,0,0)
            }
        }};

        var card=new Border{
            Width=390,
            MaxHeight=545,
            Padding=new Thickness(28,26),
            CornerRadius=new CornerRadius(26),
            Background=MainWindow.PremiumGradient("#FFFFFF","#F8FBFE"),
            BorderBrush=MainWindow.Brush("#D8E2EC"),
            BorderThickness=new Thickness(1),
            Effect=MainWindow.PremiumShadow(0.17,28,0,10),
            Child=cardContent,
            HorizontalAlignment=HorizontalAlignment.Center,
            VerticalAlignment=VerticalAlignment.Center
        };

        var right=new Grid{Margin=new Thickness(28,6,6,6)};
        right.Children.Add(new Border{
            Width=250,Height=250,CornerRadius=new CornerRadius(125),
            Background=MainWindow.PremiumGradient("#DDEEF6","#EAE7FC"),
            Opacity=0.50,
            HorizontalAlignment=HorizontalAlignment.Right,
            VerticalAlignment=VerticalAlignment.Top,
            Margin=new Thickness(0,-90,-90,0)
        });
        right.Children.Add(card);
        right.SetValue(Grid.ColumnProperty,1);
        root.Children.Add(right);

        return root;
    }

    private static Border FieldBlock(string label,string hint,TextBox field,string icon)
    {
        field.MinHeight=43;
        var grid=new Grid{ColumnDefinitions=ColumnDefinitions.Parse("38,*")};
        var iconBox=new Border{
            Width=32,Height=32,CornerRadius=new CornerRadius(10),
            Background=MainWindow.Brush("#EEF5F7"),
            VerticalAlignment=VerticalAlignment.Center,
            Child=new TextBlock{
                Text=icon,FontSize=13,FontWeight=FontWeight.Bold,
                Foreground=MainWindow.Brush("#087F73"),
                HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center
            }
        };
        grid.Children.Add(iconBox);

        var stack=new StackPanel{Spacing=5,Children={
            new Grid{ColumnDefinitions=ColumnDefinitions.Parse("*,Auto"),Children={
                new TextBlock{Text=label,FontSize=10,FontWeight=FontWeight.Bold,Foreground=MainWindow.Brush("#334155")},
                new TextBlock{Text=hint,FontSize=9,Foreground=MainWindow.Brush("#94A3B8"),HorizontalAlignment=HorizontalAlignment.Right}
            }},
            field
        }};
        stack.SetValue(Grid.ColumnProperty,1);
        stack.Margin=new Thickness(8,0,0,0);
        grid.Children.Add(stack);

        return new Border{
            Padding=new Thickness(12,10),
            CornerRadius=new CornerRadius(16),
            Background=MainWindow.Brush("#FBFCFE"),
            BorderBrush=MainWindow.Brush("#E1E8F0"),
            BorderThickness=new Thickness(1),
            Child=grid
        };
    }

    private async Task Submit()
    {
        try
        {
            var u=(username.Text??"").Trim();
            var p=password.Text??"";

            if(setupMode)
            {
                if(p!=(confirm.Text??""))
                {
                    status.Text="Passwords do not match.";
                    status.Foreground=MainWindow.Brush("#C2413A");
                    return;
                }

                AdminAuthManager.CreateAdmin(u,p);
                status.Text="Administrator account created successfully.";
            }
            else
            {
                if(!AdminAuthManager.VerifyCredentials(u,p))
                {
                    status.Text="Incorrect administrator username or password.";
                    status.Foreground=MainWindow.Brush("#C2413A");
                    password.SelectAll();
                    password.Focus();
                    return;
                }
            }

            var main=new MainWindow();
            if(Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow=main;
            main.Show();
            Close();
        }
        catch(Exception ex)
        {
            status.Text=ex.Message;
            status.Foreground=MainWindow.Brush("#C2413A");
        }

        await Task.CompletedTask;
    }
}
