using System;

namespace DesignPatterns.Structural.Facade;

public record StudentEnrollment(string StudentId, decimal AverageGrade, int TotalHours, bool CourseCompleted);
public record CertificateData(string StudentName, string CourseName, int TotalHours, string CertificateId);
