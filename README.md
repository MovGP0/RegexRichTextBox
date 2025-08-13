# RegexRichTextBox

RichTextBox for WPF with Regex syntax coloring

## Usage

Usage example of a custom WPF control for editing .NET regular expressions with validation:
```xaml
<Window x:Class="DemoRegex.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:DemoRegex"
        Title="Regex Editor" Height="320" Width="560">
    <Window.Resources>

        <!-- Define a custom style for the RegexRichTextBox control -->
        <Style TargetType="{x:Type local:RegexRichTextBox}">
            <Setter Property="FontFamily" Value="Consolas"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="BorderThickness" Value="1"/>
            <Setter Property="BorderBrush" Value="#FFB6B6B6"/>
            <Setter Property="Padding" Value="6"/>
            <Style.Triggers>
                <Trigger Property="Validation.HasError" Value="True">
                    <Setter Property="ToolTip"
                            Value="{Binding RelativeSource={RelativeSource Self},
                                            Path=(Validation.Errors)[0].ErrorContent}" />
                    <Setter Property="BorderBrush" Value="Tomato"/>
                </Trigger>
            </Style.Triggers>
        </Style>

        <!-- Define a validation rule for regex patterns -->
        <local:RegexValidationRule x:Key="RegexRule"/>
    </Window.Resources>

    <DockPanel>
        <TextBlock DockPanel.Dock="Top" Margin="6,6,6,2"
                   Text="Enter a .NET regular expression. Invalid patterns show red border + tooltip."/>

        <!-- The RegexRichTextBox control is a custom control that allows editing of regex patterns -->
        <local:RegexRichTextBox Margin="6"
                                Text="{Binding RegexPattern, UpdateSourceTrigger=PropertyChanged,
                                               ValidatesOnDataErrors=True, ValidatesOnExceptions=True,
                                               NotifyOnValidationError=True}">
            <Binding.ValidationRules>
                <StaticResource ResourceKey="RegexRule"/>
            </Binding.ValidationRules>
        </local:RegexRichTextBox>

        <TextBlock DockPanel.Dock="Bottom" Margin="6,2,6,6"
                   Text="{Binding RegexPattern}"/>
    </DockPanel>
</Window>
```

`Validation.HasError` is driven by the `RegexValidationRule`.
When the pattern fails to compile, the control shows a red border and a tooltip with the exact error (the standard WPF validation UX).

## Theming

To apply a custom theme to the Regex editor control, you can merge a resource dictionary in your XAML. Here's an example of how to do that:
```xaml
<ResourceDictionary>
  <ResourceDictionary.MergedDictionaries>
    <ResourceDictionary Source="RegexEditorTheme.xaml"/>
  </ResourceDictionary.MergedDictionaries>
</ResourceDictionary>
```

### Theming using Material Design in XAML Toolkit

To use Material Design in XAML Toolkit with the RegexRichTextBox,
you can define a custom style in your resource dictionary.

```xaml
<ResourceDictionary>
    <materialDesign:BooleanToVisibilityConverter x:Key="BooleanToVisibilityConverter" TrueValue="Visible" FalseValue="Collapsed" />
    <materialDesign:BooleanToVisibilityConverter x:Key="BooleanToInvisibilityConverter" TrueValue="Collapsed" FalseValue="Visible" />
    <Style TargetType="{x:Type regexControl:RegexRichTextBox}"
           BasedOn="{StaticResource MaterialDesignTextBoxBase}"
           x:Key="MaterialDesignRegexRichTextBox">
        <Style.Setters>
            <Setter Property="materialDesign:TextFieldAssist.CharacterCounterStyle" Value="{x:Null}" />
            <Setter Property="materialDesign:TextFieldAssist.TextBoxViewMargin" Value="-4 0 1 0" />
            <Setter Property="Padding" Value="0, 8, 0, 8" />
            <Setter Property="VerticalContentAlignment" Value="Center" />
            <Setter Property="materialDesign:HintAssist.IsFloating" Value="True" />
            <Setter Property="materialDesign:HintAssist.HintHorizontalAlignment" Value="Center" />
            <Setter Property="BorderBrush" Value="{DynamicResource MaterialDesign.Brush.TextBox.OutlineBorder}" />
            <Setter Property="BorderThickness" Value="1" />
            <Setter Property="materialDesign:TextFieldAssist.HasOutlinedTextField" Value="True" />
            <Setter Property="materialDesign:TextFieldAssist.TextFieldCornerRadius" Value="4" />
        </Style.Setters>
        <Style.Triggers>
            <Trigger Property="Validation.HasError" Value="True">
                <Setter Property="ToolTip"
                        Value="{Binding RelativeSource={RelativeSource Self},
                            Path=(Validation.Errors)[0].ErrorContent}" />
                <Setter Property="BorderBrush" Value="Tomato"/>
            </Trigger>
        </Style.Triggers>
    </Style>
    <regexControl:RegexValidationRule x:Key="RegexRule"/>
</ResourceDictionary>
<ResourceDictionary Source="/RegexControl/Theming/RegexEditorTheme.xaml"/>
```

Usage example:
```xaml
<regexControl:RegexRichTextBox Margin="4" Width="280" AcceptsReturn="False"
                               materialDesign:HintAssist.Hint="{DynamicResource SearchHintText}"
                               Style="{StaticResource MaterialDesignRegexRichTextBox}">
    <regexControl:RegexRichTextBox.Visibility>
        <Binding Path="UseSearchPattern"
                 Mode="OneWay"
                 UpdateSourceTrigger="PropertyChanged"
                 Converter="{StaticResource BooleanToVisibilityConverter}"/>
    </regexControl:RegexRichTextBox.Visibility>
    <regexControl:RegexRichTextBox.Text>
        <Binding Path="SearchPattern"
                 Mode="TwoWay"
                 UpdateSourceTrigger="PropertyChanged"
                 ValidatesOnDataErrors="True"
                 ValidatesOnExceptions="True"
                 NotifyOnValidationError="True">
            <Binding.ValidationRules>
                <StaticResource ResourceKey="RegexRule"/>
            </Binding.ValidationRules>
        </Binding>
    </regexControl:RegexRichTextBox.Text>
</regexControl:RegexRichTextBox>
```
