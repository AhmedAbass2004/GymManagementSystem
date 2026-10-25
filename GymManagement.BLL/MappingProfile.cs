using AutoMapper;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;

namespace GymManagement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapSession();
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(
                    dest => dest.Address,
                    opt =>
                        opt.MapFrom(m => new Address
                        {
                            BuildingNumber = m.BuildingNumber,
                            City = m.City,
                            Street = m.Street,
                        })
                )
                .ForMember(
                    dest => dest.HealthRecord,
                    opt => opt.MapFrom(m => m.HealthRecordViewModel)
                );

            CreateMap<HealthRecordViewModel, HealthRecord>();
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name))
                .ForMember(
                    dest => dest.CategoryName,
                    opt => opt.MapFrom(s => s.Category.CategoryName)
                );

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();

            CreateMap<Session, SessionToUpdateVeiwModel>().ReverseMap();
        }
    }
}
