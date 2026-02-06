using System;

namespace DesignPatterns.Structural.Adapter;

public record Notification(string ToEmail, string Subject, string Body);
