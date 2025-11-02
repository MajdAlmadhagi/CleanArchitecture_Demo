using Microsoft.AspNetCore.Mvc;
using SCleanArchitecture.SimpleAPI.Application.DTOs;
using SCleanArchitecture.SimpleAPI.Application.Services;

namespace SCleanArchitecture.SimpleAPI.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;//تعريف متغير من نوع واجهة الخدمات 
        public UserController(IUserService userService)//هنا يتم الحقن للواجهة ومن ثم تلقائيا يتم انشاء كائن من تنفيذ الواجهة من خلال ملف حقن الخدمات
        {
          _userService = userService;   
        }

        [HttpPost]   //هنا المستخدم يقوم بطلب تمرير بيانات من خلال ال controller
        public async Task<IActionResult> AddUser(AddUserRequestDto userRequestDto)
        {
            var result = await _userService.AddUser(userRequestDto);

            return Ok(result);
        }


        [HttpGet("all")] //GetAll Endpoint
        public async Task<IActionResult> GetAllUsers()
        
        {

            var result= await _userService.GetAllUsers();//تستدعي الدالة التابعه للservice والتي هي اساسا بدورها تستخدم دالة الريبو

            return Ok(result);


        }

        [HttpGet("{id}")]// GetById Endpoint             من اين اتى حقل الid

        public async Task<IActionResult>GetUserById(int id){
        
        var result= await _userService.GetUserById(id);//تستدعي الدالة التابعه للservice والتي هي اساسا بدورها تستخدم دالة الريبو

        if(result is null){
            return NotFound("User not found");//اين تعرض؟

        }

        return Ok(result);


        }


    [HttpDelete("{id}")] //Delete Endpoint 

    public async Task<IActionResult>DeleteUserById(int id )
    {
          var deleted=  await _userService.DeleteUserById(id);//القيمه المخزنه هنا true or false

            if (!deleted)
                return NotFound("User is't deleted,User not found..!");//الرساله التي تنعرض في السواجر في حال لم يوجد مستخدم

            return Ok("User deleted successfully");


    }

    [HttpPut("{id}")] 

    public async Task<IActionResult>UpdateUser(int id,GetUserDto updatedUserDto)
    {

            if(id != updatedUserDto.Id){//يتحقق من أن رقم المستخدم المدخل في الرابط اي السواجر يطابق الرقم الموجود داخل الجسم (body)،

            return BadRequest("User ID mismatch!!!!.");

            }
            var updated=await _userService.UpdateUser(updatedUserDto);

            if(!updated){
             return NotFound("User is't updated ,User not found..!");//الرساله التي تنعرض في السواجر في حال لم يوجد مستخدم


            }
            return Ok("User Updated Successfully>>");




    }







    }
}
