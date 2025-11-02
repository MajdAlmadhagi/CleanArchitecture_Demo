using SCleanArchitecture.SimpleAPI.Application.Converters;
using SCleanArchitecture.SimpleAPI.Application.DTOs;
using SCleanArchitecture.SimpleAPI.Domain.Repositories;

namespace SCleanArchitecture.SimpleAPI.Application.Services;

public interface IUserService
{
    //1-AddUserAsync 
    Task<AddUserResponseDto> AddUser(AddUserRequestDto requestDto);

    //2-GetAllUserAsync
    Task<IEnumerable<GetUserDto>> GetAllUsers();//سوف يتم ارجاع كائنات الDto ,وليس الEntity 

    //3-GetUserByIdAsync
    Task<GetUserDto> GetUserById(int id);//<User?>

    //4-DeleteUserAsync
    Task<bool> DeleteUserById(int id);

    //5-UpdateUserAsync

    Task<bool> UpdateUser(GetUserDto updatedUserDto);

}

internal sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }


    //1-
    public async Task<AddUserResponseDto> AddUser(AddUserRequestDto requestDto)
    {
        try
        {
            if (!requestDto.IsValid())
            {
                return UserErrors.InvalidRequest();
            }

            var userEntity = requestDto.ToUserEntity();

            await _userRepository.AddUserAsync(userEntity);

            var response = requestDto.ToAddUserResponse(userEntity.CreatedAt);

            return response;



        }catch(Exception ex)
        {
            throw new ArgumentException("Unexpected Error!");
        }
    }

    //2-

        public async Task<IEnumerable<GetUserDto>> GetAllUsers()
        {

            try{




                 // 1️⃣ جلب جميع المستخدمين من الـ Repository
        var users = await _userRepository.GetAllUsersAsync();//سيتم جلب مستخدمين من نوعUser,حسب ماهو ماعرف في ريبو الدومين والتنفيذ له

        // 2️⃣ تحويل كل مستخدم (Entity) إلى UserDto
        var userDtos = users.Select(u => u.ToUserDto());//?

        // 3️⃣ إرجاع قائمة الـ DTOs
        return userDtos;



                /*var userDtos=user.ToUserDto;
                await _userRepository.GetAllUserAsync();
                
                return userDtos;*/



            }catch(Exception ex){
                 throw new ArgumentException("Unexpected Error!");

            }








        }


    //3-

        public async Task<GetUserDto> GetUserById(int id)
        {
            try{

            // 1️⃣ جلب  المستخدم من الـ Repository

            var oneUser = await _userRepository.GetUserByIdAsync(id);//سيتم جلب مستخدم واحد من نوعUser,حسب ماهو ماعرف في ريبو الدومين والتنفيذ له

             // 2️⃣ تحويل كل مستخدم (Entity) إلى UserDto
            var userDto = oneUser.ToUserDto();//?

            return userDto;





            }catch(Exception ex)
            
            {
                throw new ArgumentException("Unexpected Errorrrrrr!");
            }




        }



    //4-

    public async Task<bool> DeleteUserById(int id)
        {
            try{

            // 1️⃣ جلب  المستخدم المحدد من الـ Repository للتحقق من وجوده قبل الحذف

            var oneUser = await _userRepository.GetUserByIdAsync(id);//سيتم جلب مستخدم واحد من نوعUser,حسب ماهو ماعرف في ريبو الدومين والتنفيذ له

            if(oneUser is null){

                return false;

            }
             // 2️⃣ حذف المستخدم الذي تم جلبه 

            await _userRepository.DeleteUserAsync(id);//سيتم جلب مستخدم واحد من نوعUser,حسب ماهو ماعرف في ريبو الدومين والتنفيذ له
            return true;




            }catch(Exception ex)
            
            {
                throw new ArgumentException("Unexpected Errorrrrrr!");
            }




        }


        //5-

          public async Task<bool> UpdateUser(GetUserDto updatedUserDto)
          {

            // 1️⃣ جلب  المستخدم المحدد من الـ Repository للتحقق من وجوده قبل التحديث

          var existingUser = await _userRepository.GetUserByIdAsync(updatedUserDto.Id);

          if(existingUser is null){
            return false;
            }


            // 2️⃣ تحديث المستخدم الذي تم جلبه 


            existingUser.Name = updatedUserDto.Name;//قادمة من السواجر Dto 
            existingUser.Email = updatedUserDto.Email;

            await _userRepository.UpdateUserAsync(existingUser);
            return true;




          }









}


public static class UserErrors
{
    public static AddUserResponseDto InvalidRequest()
    {
        return new AddUserResponseDto();
    }
}
