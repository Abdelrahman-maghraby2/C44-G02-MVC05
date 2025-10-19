using GymMangmentBLL.Servers.Interfaces;
using GymMangmentBLL.ViewModel.MemberViewModel;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Class;
using GymMangmentDAL.Reposatories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Classes
{
    internal class MemberServes : IMemberServes
    {
        private readonly IUniteOfWork _uniteOfWork;

        public MemberServes(IUniteOfWork uniteOfWork )
        {
           _uniteOfWork = uniteOfWork;
        }

        //GenaricReposatory<Member> memberReposatory = new GenaricReposatory<Member>();


        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _uniteOfWork.GetReposatory<Member>().GetAll();

            if (Members == null || !Members.Any()) return [];

            var MemberViewModels = new List<MemberViewModel>();

            foreach (var Member in Members)
            {
                var memberViewModel = new MemberViewModel()
                {
                    Id = Member.Id,
                    Name = Member.Name,
                    Email = Member.Email,
                    Phone = Member.Phone,
                    Gender = Member.Gender.ToString()
                };
                MemberViewModels.Add(memberViewModel);
            }
            return MemberViewModels;
        }
       
        #region Helaper Methods
        private bool IsEmailExists(string Email)
        {
            return _uniteOfWork.GetReposatory<Member>().GetAll(x => x.Email == Email).Any();
        }
        private bool IsPhoneExists(string Phone)
        {
            return _uniteOfWork.GetReposatory<Member>().GetAll(x => x.Phone == Phone).Any();
        }
        #endregion

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                if (IsEmailExists(createMember.Email) || IsPhoneExists(createMember.Phone)) return false;

                var member = new Member()
                {
                    Name = createMember.Name,
                    Email = createMember.Email,
                    Phone = createMember.Phone,
                    DateOfBrith = createMember.DateOfBirth,
                    Gender = createMember.Gender,
                    Address = new Address()
                    {
                        BuildingNumber = createMember.BuildingNumber,
                        Street = createMember.Street,
                        City = createMember.City
                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createMember.HealthRecordViewModel.Heigth,
                        Weight = createMember.HealthRecordViewModel.Weigth,
                        BloddType = createMember.HealthRecordViewModel.BloodType,
                        Note = createMember.HealthRecordViewModel.HealthNote
                    }
                };

                 _uniteOfWork.GetReposatory<Member>().Add(member) ;
              return  _uniteOfWork.SaveChanges()>0;
            }
            catch
            {
                return false;
            }
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var member = _uniteOfWork.GetReposatory<Member>().GetById(MemberId);
            if (member == null) return null;

            var ViewModel = new MemberViewModel()
            {
              
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                Gender=member.Gender.ToString(),
                DateOfBirth= member.DateOfBrith.ToShortDateString(),
               Address= $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"

            };
            var ActivememberShip = _uniteOfWork.GetReposatory<MemberShip>().GetAll(x => x.MemberId == MemberId).FirstOrDefault();

            if (ActivememberShip is not null)
            { 
                ViewModel.MemberShipStartDate = ActivememberShip.CreatedAt.ToShortDateString();
                ViewModel.MemberShipEndDate = ActivememberShip.EndDate.ToShortDateString();

                var plan = _uniteOfWork.GetReposatory<Plan>().GetById(ActivememberShip.PlanId);
                ViewModel.PlanName = plan?.Name; 
            } 
            return ViewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _uniteOfWork.GetReposatory<HealthRecord>().GetById(MemberId);

            if (MemberHealthRecord == null) return null;
            return new HealthRecordViewModel()
            { 
                Weigth= MemberHealthRecord.Weight,
                Heigth= MemberHealthRecord.Height,
                BloodType   = MemberHealthRecord.BloddType,
                HealthNote= MemberHealthRecord.Note,
            };
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
           var member = _uniteOfWork.GetReposatory<Member>().GetById(MemberId);
            if(member == null) return null;

            return new MemberToUpdateViewModel()
            { 
                Phone= member.Phone,
                Photo= member.Photo,
                Name= member.Name,
                BuildingNumber= member.Address.BuildingNumber,
                City= member.Address.City,
                Street = member.Address.Street,
            };
        }

        public bool UpdateMemberDetails(int MemberId, MemberToUpdateViewModel memberToUpdate)
        {
            try 
            {
                if (IsEmailExists(memberToUpdate.Email) || IsPhoneExists(memberToUpdate.Phone)) return false;

               var member = _uniteOfWork.GetReposatory<Member>().GetById(MemberId);
                if (member == null) return false;
                
                member.Email= memberToUpdate.Email;
                member.Phone= memberToUpdate.Phone;
                member.Address.BuildingNumber= memberToUpdate.BuildingNumber;
                member.Address.City= memberToUpdate.City;
                member.Address.Street= memberToUpdate.Street;

                 _uniteOfWork.GetReposatory<Member>().Update(member) ;
                return _uniteOfWork.SaveChanges() > 0;

            }
            catch { return false; }
        }
        public bool RemoveMember(int MemberId)
        {
            try 
            {
                var member = _uniteOfWork.GetReposatory<Member>().GetById(MemberId);
                if (member == null) return false;
                 
                var HasActiveMemberSesstions = _uniteOfWork.GetReposatory<MemberSesstions>()
                    .GetAll(x => x.MemberId == MemberId && x.Session.StartDate > DateTime.Now).Any();

                if(HasActiveMemberSesstions) return false;

                var memberShips = _uniteOfWork.GetReposatory<MemberShip>().GetAll(x => x.MemberId == MemberId);
                if (memberShips.Any())
                {
                    foreach(var memberShip in memberShips)
                        _uniteOfWork.GetReposatory<MemberShip>().Delete(memberShip);
                }
                 _uniteOfWork.GetReposatory<Member>().Delete(member) ;
                return _uniteOfWork.SaveChanges() > 0;
            }
            catch { return false; }
        }

      
    }
}
