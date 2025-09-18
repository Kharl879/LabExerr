namespace StudentNamespace
{
    internal class StudentInfo
    {
        private int id;
        private string firstName;
        private string lastName;

        public StudentInfo()
        {
            id = 0;
            firstName = "Unknown";
            lastName = "Unknown";
        }

        public StudentInfo(int id, string firstName, string lastName)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }
    }
}
