namespace System.Windows.Controls.Entities;

public readonly record struct ValidationResult(bool IsValid, string? Message, int? ErrorIndex);
