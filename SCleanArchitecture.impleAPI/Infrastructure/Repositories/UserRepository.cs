using SCleanArchitecture.SimpleAPI.Domain.Entities;
using SCleanArchitecture.SimpleAPI.Domain.Repositories;

namespace SCleanArchitecture.SimpleAPI.Infrastructure.Repositories;

internal sealed class UserRepository : IUserRepository
{

 //var userList = new List<User>(); // temporary db table , we will configure database next day

    private static readonly  List<User> userList = new(); 


    public async Task AddUserAsync(User user)
    {
       //var userList = new List<User>(); // temporary db table , we will configure database next day

        userList.Add(user);  // add new user to the table 

        await Task.CompletedTask;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync ()
    {
        
        /*
        في C# 
        عندما نكتب دالة 
        async (أي دالة غير متزامنة)،
يجب أن تُعيد Task أو Task<T>.


        */
        
    return await Task.FromResult(userList);//تعيد النتيجه بشكل غير متزامن





        /*

        return _users; ← تُعيد القائمة مباشرة (عادي).

return Task.FromResult(_users); ← تُعيدها كمهمة Task (غير متزامنة).

await Task.FromResult(_users); ← تنتظر النتيجة من الـ Task، ثم تُعيدها.

        */
    }

    public async Task<User> GetUserByIdAsync(int id)
    {
        var user = userList.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(user);







            /*

            هذه دالة LINQ جاهزة من .NET 
            تُستخدم للبحث داخل المجموعات.

        تعني:

    "أعطني أول عنصر في القائمة يحقق الشرط الذي سأضعه بين القوسين (...).
    وإذا لم أجد أي عنصر يحقق الشرط، أرجع القيمة الافتراضية 
    (Default)."
    والتي ستكون 
    null


            */
    }


    public async Task DeleteUserAsync(int id)
    {
        var user = userList.FirstOrDefault(u => u.Id == id);
            if (user is not null){
              userList.Remove(user);

            }

            await Task.CompletedTask;

            //Task.CompletedTask; عملناها هكذا لانه لاترجع نوع او قيمه
    }

    


    public async Task UpdateUserAsync(User user)
    {

       var existingUser=userList.FirstOrDefault(u=> u.Id==user.Id);//user.Id      هذه البيانات التي تم تخزينها ك   UserEntity وبالتالي في هذه الطبقه يتم التعامل مع الدومين فقط 

        if(existingUser is not null){

            /*
            تحديث البيانات القادمه من المستخدم ك
            Dto 
            من ثم تصبح هنا ك
            Entity 
            لان التعامل هنا مع الدومين

            اي بدون التحويل كان هكذا
            existingUser.Name=userDto.Name,

            */
            existingUser.Name=user.Name;
            existingUser.Email=user.Email;



        }

        await Task.CompletedTask;//لانها لاترجع قيمه


    }
}
