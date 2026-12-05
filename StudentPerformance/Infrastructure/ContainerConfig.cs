using Autofac;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using StudentPerformance.Data;
using StudentPerformance.Forms;
using StudentPerformance.Repositories.Implementations;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Infrastructure;

public static class ContainerConfig
{
    public static IContainer Build()
    {
        ContainerBuilder builder = new();

        #region Logging

        builder.RegisterInstance(new SerilogLoggerFactory(Log.Logger, dispose: false)).As<ILoggerFactory>();
        builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();

        #endregion

        #region Data

        builder.RegisterType<DataContext>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<DatabaseSeeder>().AsSelf().InstancePerLifetimeScope();

        #endregion

        #region Repositories

        builder.RegisterType<DeaneryRepository>().As<IDeaneryRepository>().InstancePerLifetimeScope();
        builder.RegisterType<StudyStreamRepository>().As<IStudyStreamRepository>().InstancePerLifetimeScope();
        builder.RegisterType<StudentGroupRepository>().As<IStudentGroupRepository>().InstancePerLifetimeScope();
        builder.RegisterType<StudentRepository>().As<IStudentRepository>().InstancePerLifetimeScope();
        builder.RegisterType<DepartmentRepository>().As<IDepartmentRepository>().InstancePerLifetimeScope();
        builder.RegisterType<SubjectRepository>().As<ISubjectRepository>().InstancePerLifetimeScope();
        builder.RegisterType<TeacherRepository>().As<ITeacherRepository>().InstancePerLifetimeScope();
        builder.RegisterType<TeachingAssignmentRepository>().As<ITeachingAssignmentRepository>().InstancePerLifetimeScope();
        builder.RegisterType<GradeRepository>().As<IGradeRepository>().InstancePerLifetimeScope();

        #endregion

        #region Forms

        builder.RegisterType<MainForm>();
        builder.RegisterType<DepartmentListForm>().ExternallyOwned();
        builder.RegisterType<SubjectListForm>().ExternallyOwned();
        builder.RegisterType<TeacherListForm>().ExternallyOwned();
        builder.RegisterType<TeachingAssignmentListForm>().ExternallyOwned();
        builder.RegisterType<GradeListForm>().ExternallyOwned();

        #endregion

        return builder.Build();
    }
}
