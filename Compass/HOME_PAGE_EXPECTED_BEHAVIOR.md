# Home Page (Index) - Expected Behavior

## Overview
The home page displays a modern, interactive daily checklist for supervisors with data cards organized by category.

## What You Should See

### 1. Hero Header Section
- **Red gradient header** with animated light beam effect
- **Title**: "Daily Supervisor Checklist"
- **Date and Time badges** showing current date/time
- **Statistics cards** showing:
  - Completed count
  - Total tasks count

### 2. Progress Card
- **White card** with gradient border on hover
- **Progress title** and **percentage** display
- **Animated progress bar** that fills based on completion percentage
- Progress bar has a glow effect that moves with the fill

### 3. Category Sections
Each category should display:
- **Category header** with:
  - Colored icon (different color per category)
  - Category name
  - Statistics text: "X / Y completed (Z%)"
  - Circular progress ring showing percentage
- **Task cards grid** (3 columns on desktop, responsive)

### Categories (in order):
1. **Attendance** (icon: fa-user-check)
2. **Business Performance** (icon: fa-chart-line)
3. **People Performance** (icon: fa-star)
4. **Operations** (icon: fa-cogs)
5. **Administrative** (icon: fa-clipboard-list)

### 4. Task Data Cards
Each task card shows:

**Header:**
- Category icon (colored circle with icon)
- Checkbox for completion
- Incomplete button (exclamation icon) - only shown when not completed

**Body:**
- Task name (bold)
- Task description (if available)

**Footer:**
- Status badge:
  - ? Green "Completed" with time (if completed)
  - ?? Orange "Incomplete" with reason (if marked incomplete)
  - ?? Blue "Pending" (if not started)
- Details button (info icon)

### 5. Floating Action Button (FAB)
- **Red circular button** in bottom-right corner
- **Plus icon**
- Tooltip: "Add Task"
- Rotates on hover

## Interactive Features

### Task Completion Toggle
**Action:** Click checkbox on a task card
**Expected Result:**
- Checkbox fills with red background and white checkmark
- Card gets semi-transparent gray background
- Task title gets strikethrough
- Progress bar updates immediately
- Category progress ring updates
- Stat numbers update

### Mark Task as Incomplete
**Action:** Click exclamation icon on uncompleted task
**Expected Result:**
- Modal opens with:
  - Orange gradient header
  - Dropdown to select reason
  - Textarea for comments
  - Cancel and Submit buttons
- After submit:
  - Page reloads
  - Task shows orange "incomplete" badge in footer

### Add New Task
**Action:** Click red FAB button in bottom-right
**Expected Result:**
- Modal opens with:
  - Red gradient header
  - Dropdown showing all task templates
  - Template preview area (shows on selection)
  - Cancel and Load Task buttons
- After loading:
  - Page reloads
  - New task appears in appropriate category

### View Task Details
**Action:** Click info button on task card footer
**Expected Result:**
- Modal opens showing:
  - Task name
  - Description
  - Category
  - Status
  - Completion time (if completed)
  - Comments (if any)

## Visual Effects & Animations

### On Page Load:
1. **Hero section** fades in from top (fadeInDown)
2. **Progress card** fades in from bottom (fadeInUp)
3. **Category sections** fade in one by one with stagger effect
4. **Progress bar** animates from 0% to actual percentage

### On Hover:
- **Task cards**: Lift up with shadow increase and red border
- **Category headers**: Lift up slightly, icon rotates
- **Buttons**: Scale up slightly with color change
- **FAB**: Scales up and rotates 90 degrees

### Background Effects:
- **Animated gradient background** (subtle movement)
- **Light beams** sweeping across
- **Floating particles** (if particles.js loaded)
- **Abstract shapes** moving slowly

## Empty State
If no tasks exist for today:
- Shows centered message:
  - Green animated checkmark icon
  - "All Set for Today!"
  - "Your daily tasks have been automatically loaded"
  - Pulsing ring animation

## Responsive Behavior

### Desktop (> 1200px):
- 3-column task grid
- Full sidebar
- All elements in normal layout

### Tablet (768px - 1200px):
- 2-column task grid
- Category headers remain horizontal
- Sidebar remains visible

### Mobile (< 768px):
- 1-column task grid
- Category headers stack vertically
- Progress stats stack vertically
- FAB moves to bottom-left slightly

## Performance Expectations

### Load Time:
- Initial page load: < 2 seconds
- Task interaction: Instant visual feedback
- Database save: < 500ms

### Smooth Animations:
- All animations should be 60fps
- No jank or stuttering
- Smooth hover transitions

## Common Issues & Solutions

### Issue: Cards Not Appearing
**Check:**
1. Browser console for JavaScript errors
2. Network tab for failed CSS/JS requests
3. Database connection and data
4. Element inspector for hidden elements

### Issue: Interactions Not Working
**Check:**
1. JavaScript console for errors
2. Verify task-checklist.js is loaded
3. Check API endpoints are accessible
4. Verify event handlers are attached

### Issue: Styling Looks Wrong
**Check:**
1. task-checklist.css is loaded
2. colors.css and globals.css are loaded
3. Font Awesome CDN is accessible
4. Browser cache is cleared

## API Endpoints Used

The page interacts with these endpoints:

1. **POST** `/api/tasks/toggle-completion`
   - Toggles task completion status

2. **POST** `/api/tasks/mark-incomplete`
   - Marks task as incomplete with reason

3. **POST** `/api/tasks/load-task`
   - Loads a new task from template

4. **GET** `/api/tasks/template/{id}`
   - Gets template details for preview

5. **GET** `/api/tasks/{id}`
   - Gets full task details

## Database Tables Used

1. **LSW_Checklist**: Today's tasks for the supervisor
2. **LSW_TaskTemplatesDIM**: Available task templates
3. **LSW_SupervisorDIM**: Supervisor information

## Auto-Loading Feature

**When:** Page loads and no tasks exist for today
**What happens:**
1. System queries LSW_TaskTemplatesDIM for all templates
2. Creates new LSW_Checklist entries for each template
3. Sets LSW_Date to today
4. Sets LSW_SupervisorID to current user (hardcoded as 1)
5. Sets LSW_IsCompleted to "No"
6. Page reloads query to fetch newly created tasks

This ensures supervisors always have their daily checklist ready without manual loading.
