using Gym.Serviices.Interfaces;
<<<<<<< HEAD
using Gym.ViewModels.Member;
=======
>>>>>>> 866bff41fc44effed57fdd221f78ba8184090e87
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            // Implement logic to retrieve member details by ID
            var result =await memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
<<<<<<< HEAD

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(newMember);
            

            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Please check the provided information.");
                
                return View(newMember);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberToUpdate = await memberService.GetMemberToUpdateAsync(id, ct);
            if (memberToUpdate == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToUpdate);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updatedMember);
            
            // Implement logic to update member details
            // For example, call a service method to update the member in the database
            var result = await memberService.UpdateMemberAsync(id, updatedMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member. Please check the provided information.");
                return View(updatedMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public  async Task<IActionResult>  Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);

            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }
        [HttpPost]
        [ActionName ("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {

                TempData["SuccessMessage"] = "Member deleted successfully.";
               
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member. The member may have active memberships or does not exist.";
            }

            return RedirectToAction(nameof(Index));
        }


=======
>>>>>>> 866bff41fc44effed57fdd221f78ba8184090e87
    }
}
