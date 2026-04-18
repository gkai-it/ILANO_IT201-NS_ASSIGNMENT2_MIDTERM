# Productivity & Habit Tracker MDI System

## Overview
A comprehensive MDI (Multiple Document Interface) Windows Forms application designed to help users manage their daily productivity, track habits, maintain a journal, and focus with a timer.

## Features

### Main MDI Container (MDIProductivityDashboard)
- MenuStrip with navigation options
- ToolStrip for quick access to all forms
- Window management options (Cascade, Tile Horizontal, Tile Vertical)
- Prevents duplicate form instances

### Child Forms

#### 1. Daily Planner
- Add tasks with priority levels (High, Medium, Low)
- Display tasks in a list box
- Remove individual tasks or clear all
- Input validation for task names

#### 2. Habit Tracker
- Add new habits
- Mark habits as completed
- Display active and completed habits separately
- Clear all habits

#### 3. Notes / Journal
- Write multi-line notes
- Save notes with timestamp (saved to Documents\ProductivityTracker)
- Clear notes
- Notes are automatically saved with dates

#### 4. Focus Timer
- Input time in minutes
- Start and stop countdown timer
- Display timer in MM:SS format
- Prevents invalid input
- Alerts when time is complete

#### 5. About Form
- System description
- Developer information
- Version number
- Can be displayed as modal or child window

## How to Use

1. **Opening Child Forms**: Use either the MenuStrip or ToolStrip to open any child form
2. **Window Arrangement**: Use Window menu to cascade or tile open windows
3. **Navigation**: Quick buttons in the ToolStrip provide rapid access to all forms
4. **Preventing Duplicates**: Opening a form that's already open brings it to the front instead of creating a duplicate

## Technical Details

- **Language**: C# (.NET Framework 4.7.2)
- **UI Framework**: Windows Forms
- **Architecture**: MDI with child forms
- **Error Handling**: Try-catch blocks in all interactive components
- **Input Validation**: All user inputs are validated before processing

## Key Code Features

- **Duplicate Prevention**: Forms are tracked using instance variables
- **Exception Handling**: All button clicks and operations use try-catch blocks
- **Validation**: Empty field checking, numeric validation for timer
- **File Operations**: Notes are saved to the user's Documents folder
- **Timer Implementation**: Uses System.Windows.Forms.Timer for countdown functionality
- **MDI Management**: Implements LayoutMdi method for window arrangement

## Testing Recommendations

1. Test opening and closing all child forms
2. Test window arrangement options (Cascade, Tile H/V)
3. Verify duplicate prevention when reopening forms
4. Test all input validations with empty and invalid inputs
5. Test timer functionality with various minute inputs
6. Verify notes are saved correctly
7. Test habit marking and task priority functions

## Notes

- The application creates a "ProductivityTracker" folder in Documents for storing notes
- Timer requires numeric input only (validation occurs on Start button click)
- All forms are non-modal and can be arranged using the Window menu
