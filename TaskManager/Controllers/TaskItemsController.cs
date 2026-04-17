using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Repository.IRepository;

namespace TaskManager.Controllers
{
    [Authorize]
    public class TaskItemsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public TaskItemsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //get taskItem
        public IActionResult Index()
        {
            var appDbContext = _unitOfWork.Task.GetAll(includeProperties: "Category");
            return View(appDbContext);
        }

        // get taskItem detail
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = _unitOfWork.Task.GetAll(includeProperties: "Category").FirstOrDefault(t => t.Id == id);


            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // task item create 
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_unitOfWork.Category.GetAll(), "Id", "Name");
            return View();
        }


        [HttpPost]

        public IActionResult Create([Bind("Id,Title,Description,DueDate,TaskPriority,Id")] TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Task.Add(taskItem);
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Id"] = new SelectList(_unitOfWork.Category.GetAll(), "Id", "Name", taskItem.Id);
            return View(taskItem);
        }

        //get Taskitem edit 
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = _unitOfWork.Task.GetAll(includeProperties: "Category").FirstOrDefault(t => t.Id == id);
            if (taskItem == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_unitOfWork.Category.GetAll(), "Id", "Name  ", taskItem.Id);
            return View(taskItem);
        }


        [HttpPost]

        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DueDate,TaskPriority,CategoryId")] TaskItem taskItem)
        {
            if (id != taskItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _unitOfWork.Task.update(taskItem);
                    _unitOfWork.Save();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskItemExists(taskItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_unitOfWork.Category.GetAll(), "Id", "Name", taskItem.CategoryId);
            return View(taskItem);
        }

        //get delete 
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = _unitOfWork.Task.GetAll(includeProperties: "Category")
            .FirstOrDefault(m => m.Id == id);
            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }


        [HttpPost]

        public IActionResult Delete(int id)
        {

            var taskItem = _unitOfWork.Task.GetAll(includeProperties: "Category").FirstOrDefault(t => t.Id == id);
            if (taskItem == null)
            {
                return NotFound();
            }
            return View(taskItem);





        }

        private bool TaskItemExists(int id)
        {
            return _unitOfWork.Task.GetAll(includeProperties: "Category").Any(e => e.Id == id);
        }
    }
}
