using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsMember
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsPerson PersonInfo;

        public int MemberID { private set; get; }
        public int PersonID {  set; get; }

        public clsMember()
        {
            this.MemberID = -1;
            this.PersonID = -1;
            this.PersonInfo = null;
            Mode = enMode.AddNew;
        }

        private clsMember(int MemberID, int PersonID, clsPerson personInfo)
        {
            this.MemberID = MemberID;
            this.PersonID = PersonID;
            this.PersonInfo = personInfo;

            Mode = enMode.Update;
        }

        private bool _AddNewMember()
        {
            if (this.PersonID == -1)
            {
                if (this.PersonInfo == null || !this.PersonInfo.Save())
                    return false;

                this.PersonID = this.PersonInfo.PersonID;
            }

            if (this.PersonID <= 0)
                return false;
           

            this.MemberID = clsMemberData.AddNewMember(this.PersonID);

            return (this.MemberID != -1);
        }

        private bool _UpdateMember()
        {
            return this.PersonInfo.Save();
        }

        public static clsMember FindByMemberID(int MemberID)
        {
            int PersonID = -1;

            if (!clsMemberData.GetMemberInfoByMemberID(MemberID, ref PersonID))
                return null;

            clsPerson person = clsPerson.Find(PersonID);

            if (person == null)
                return null;
            else
                return new clsMember(MemberID, PersonID, person);
        }

        public static clsMember FindByPersonID(int PersonID)
        {
            int MemberID = -1;

            if (!clsMemberData.GetMemberInfoByPersonID(PersonID, ref MemberID))
                return null;

            clsPerson person = clsPerson.Find(PersonID);

            if (person == null)
                return null;
            else
                return new clsMember(MemberID, PersonID, person);
        }

        

        public static DataTable GetAllMembers()
        {
            return clsMemberData.GetAllMembers();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMember())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateMember();

            }

            return false;
        }

        public static int GetTotalMembersCount()
        {
            return clsMemberData.GetTotalMembersCount();
        }
    }
}
