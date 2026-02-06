using System;

namespace DesignPatterns.Behavorial.Observer;

public class ExecutorObserver
{
    public void Execute()
    {
        var enrollmentService = new Subject.EnrollmentService();

        var emailObserver = new Observer.EmailObserver();
        enrollmentService.RegisterObserver(emailObserver);
        enrollmentService.RegisterObserver(new Observer.PointsService());
        enrollmentService.RegisterObserver(new Observer.AnalyticsService());

        enrollmentService.EnrollStudent("student@example.com", "Design Patterns");
    }
}
