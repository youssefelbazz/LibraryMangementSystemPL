using LibraryMangementDAL;
using LibraryMangementModels;

namespace LibraryMangementBLL
{
    public class MemberBLL
    {
        private readonly MemberDAL _memberDAL;

        public MemberBLL()
        {
            _memberDAL = new MemberDAL();
        }

        // Get All Members
        public List<Member> GetAllMembers()
        {
            return _memberDAL.GetAllMembers();
        }

        // Add Member
        public bool AddMember(string fullName, string phone)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Full name cannot be empty.");

            if (fullName.Length > 100)
                throw new Exception("Full name is too long.");

            if (string.IsNullOrWhiteSpace(phone))
                throw new Exception("Phone cannot be empty.");

            if (phone.Length > 20)
                throw new Exception("Phone number is too long.");


            if (!phone.All(char.IsDigit))
                throw new Exception("Phone must contain only numbers.");

            return _memberDAL.AddMember(fullName.Trim(), phone.Trim());
        }
    }
}