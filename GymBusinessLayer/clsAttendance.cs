using GymDataAccessLayer;
using System;
using System.Data;

namespace GymBusinessLayer
{
    public class clsAttendance
    {
        public enum enCheckInResult
        {
            Success,
            MemberNotFound,
            NoActiveMembership,
            AlreadyCheckedInToday,
            Error
        }

        public int AttendanceID { get; private set; }
        public int MembershipID { get; private set; }
        public TimeSpan CheckInTime { get; private set; }
        public DateTime CheckInDate { get; private set; }
        public int CreatedByUserID { get; private set; }


        private clsAttendance(int attendanceID, int membershipID, TimeSpan checkInTime,
             DateTime checkInDate, int createdByUserID)
        {
            this.AttendanceID = attendanceID;
            this.MembershipID = membershipID;
            this.CheckInTime = checkInTime;
            this.CheckInDate = checkInDate;
            this.CreatedByUserID = createdByUserID;
        }

        public static clsAttendance Find(int attendanceID)
        {
            int membershipID = -1;
            int createdByUserID = -1;
            TimeSpan checkInTime = TimeSpan.MinValue;
            DateTime checkInDate = DateTime.MinValue;

            if (clsAttendanceData.GetAttendanceInfoByID(attendanceID, ref membershipID,
                ref checkInTime, ref checkInDate, ref createdByUserID))
            {
                return new clsAttendance(attendanceID, membershipID, checkInTime, checkInDate, createdByUserID);
            }

            return null;
        }

        public static enCheckInResult CheckIn(int memberID, int byUserID)
        {
            if (byUserID <= 0)
                return enCheckInResult.Error;
            
            if (clsMember.FindByMemberID(memberID) == null)
                return enCheckInResult.MemberNotFound;

            int activeMembershipID = clsMembership.GetActiveMembershipIDByMemberID(memberID);
            if (activeMembershipID <= 0)
                return enCheckInResult.NoActiveMembership;

            if (IsCheckedInToday(activeMembershipID))
                return enCheckInResult.AlreadyCheckedInToday;

            if (clsAttendanceData.AddNewAttendance(activeMembershipID, byUserID) != -1)
                return enCheckInResult.Success;

            return clsAttendanceData.IsCheckedInToday(activeMembershipID)
                            ? enCheckInResult.AlreadyCheckedInToday
                            : enCheckInResult.Error;
        }

        public static bool IsCheckedInToday(int membershipID)
        {
            return clsAttendanceData.IsCheckedInToday(membershipID);
        }

        public static DataTable GetAllAttendance()
        {
            return clsAttendanceData.GetAllAttendance();
        }

        public static bool DeleteAttendance(int attendanceID)
        {
            return clsAttendanceData.DeleteAttendance(attendanceID);
        }
    }
}
