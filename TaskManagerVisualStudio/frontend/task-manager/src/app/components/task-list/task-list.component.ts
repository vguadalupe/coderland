import { Component, OnInit } from '@angular/core';
import { TaskItem } from '../../models/task-item';
import { TaskService } from '../../services/task.service';

@Component({
  selector: 'app-task-list',
  templateUrl: './task-list.component.html'
})
export class TaskListComponent implements OnInit {
  tasks: TaskItem[] = [];
  title = '';
  errorMessage = '';
  isLoading = false;

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.taskService.getAll().subscribe({
      next: tasks => {
        this.tasks = tasks;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Error loading tasks';
        this.isLoading = false;
      }
    });
  }

  addTask(): void {
    if (!this.title.trim()) {
      this.errorMessage = 'Title is required';
      return;
    }

    this.taskService.create(this.title).subscribe({
      next: task => {
        this.tasks = [...this.tasks, task];
        this.title = '';
        this.errorMessage = '';
      },
      error: () => {
        this.errorMessage = 'Error creating task';
      }
    });
  }

  completeTask(task: TaskItem): void {
    this.taskService.complete(task.id).subscribe({
      next: () => {
        task.isCompleted = true;
      },
      error: () => {
        this.errorMessage = 'Error completing task';
      }
    });
  }

  deleteTask(task: TaskItem): void {
    this.taskService.delete(task.id).subscribe({
      next: () => {
        this.tasks = this.tasks.filter(x => x.id !== task.id);
      },
      error: () => {
        this.errorMessage = 'Error deleting task';
      }
    });
  }
}
