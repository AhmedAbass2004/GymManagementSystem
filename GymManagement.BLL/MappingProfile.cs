using AutoMapper;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;

namespace GymManagement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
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
