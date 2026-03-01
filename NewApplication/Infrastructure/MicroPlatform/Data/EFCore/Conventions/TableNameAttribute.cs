namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions
{
    public sealed class TableNameAttribute : Attribute
    {
        public string Schema { get; }

        public string Table { get; }

        public TableNameAttribute(string schema, string table)
        {
            Schema = schema;
            Table = table;
        }

        public TableNameAttribute(string table)
        {
            Schema = "dbo";
            Table = table;
        }
    }
}
