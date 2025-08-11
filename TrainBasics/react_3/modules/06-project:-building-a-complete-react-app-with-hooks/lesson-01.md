# Lesson 01: Planning the Application

**Module:** Project: Building a Complete React App with Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Define app requirements and features
- Design component structure and data flow

## 📚 Lesson Content

---
# Module: Project: Building a Complete React App with Hooks  
## Lesson: Planning the Application  
### Topic: React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

Building a complete React application involves more than just writing code; it requires thoughtful planning and clear understanding of both the features you want to provide and the way your components will interact. At the heart of modern React development are *React hooks*, which allow you to manage state, side effects, context, and more in a functional component-based architecture.

In this lesson, you’ll learn how to plan your React app by defining its requirements and features, and then designing an effective component structure and data flow. This planning stage is crucial: it enables you to write cleaner, more maintainable code and ensures your app meets user needs.

### Defining App Requirements and Features

Before you start coding, you must first determine *what* your app should do. This involves gathering requirements, which means deciding:

- **What is the main purpose of the app?**
- **Who are the users?**
- **What features will the app have?**

For example, if you're building a simple To-Do application, your requirements might be:

- Users can add new tasks.
- Users can mark tasks as complete.
- Users can delete tasks.
- The app should remember tasks even after refreshing the page.

Based on these requirements, you can list out *features*:

- Task input form
- Task list display
- Complete/delete functionality
- Persistent storage (e.g., localStorage)

This step prevents feature creep and keeps your project focused.

### Designing Component Structure

React applications are made up of components. Planning your component structure means deciding:

- **What components are needed?**
- **How are they related (parent-child, siblings)?**
- **Which components need to share data?**

Continuing the To-Do app example, possible components could be:

- `<App />`: The root component, manages overall state.
- `<TaskInput />`: Handles user input for new tasks.
- `<TaskList />`: Displays a list of tasks.
- `<TaskItem />`: Represents a single task with buttons to complete or delete.

This modular design makes your code more manageable and reusable.

### Planning Data Flow

In React, data typically flows *down* from parent to child components via *props*, and actions (such as button clicks) flow *up* via *callback functions*. 

With React hooks like `useState` and `useEffect`, you manage:

- **State:** Persistent data that can change over time (`useState`)
- **Side Effects:** Operations like data fetching or localStorage updates (`useEffect`)

Plan where the state should live. For example, in the To-Do app:

- The list of tasks (`tasks`) should be managed in the parent `<App />` component.
- The `<TaskInput />` can notify `<App />` when a new task is created.
- `<TaskList />` receives the tasks as props and renders `<TaskItem />` for each task.

If several components need access to the same state, keep that state in their nearest common ancestor. For complex data sharing, you might consider using `useContext`.

### Using React Hooks in Your Plan

React hooks will be central to implementing your plan:

- **`useState`** lets you add state to functional components.
- **`useEffect`** lets you handle side effects (like fetching data or interacting with localStorage).
- **`useContext`** lets you share global data across components (useful for larger apps).

For beginners, focus first on understanding `useState` and `useEffect` in the context of your planned components.

---

## 2. Step-by-Step Examples with Code

### Example 1: Planning a Simple Task List App

#### Step 1: Define Requirements and Features

- Add new tasks
- Mark tasks as completed
- Delete tasks

#### Step 2: Design Components

- `<App />` — main state holder
- `<TaskInput />` — input field and "Add" button
- `<TaskList />` — displays tasks
- `<TaskItem />` — shows a single task

#### Step 3: Plan Data Flow

- `tasks` state lives in `<App />`
- `<TaskInput />` sends new task info up to `<App />`
- `<TaskList />` receives tasks as props and renders `<TaskItem />`
- `<TaskItem />` receives props for its task data and callbacks for "complete" and "delete"

#### Step 4: Using Hooks (Pseudo-code)

```jsx
// App.js
import React, { useState } from 'react';
import TaskInput from './TaskInput';
import TaskList from './TaskList';

function App() {
  // useState to manage task list
  const [tasks, setTasks] = useState([]);

  // Handler to add new tasks
  const addTask = (taskText) => {
    setTasks([...tasks, { text: taskText, completed: false }]);
  };

  // Handler to mark a task as complete
  const completeTask = (index) => {
    const newTasks = tasks.map((task, i) =>
      i === index ? { ...task, completed: true } : task
    );
    setTasks(newTasks);
  };

  // Handler to delete a task
  const deleteTask = (index) => {
    setTasks(tasks.filter((_, i) => i !== index));
  };

  return (
    <div>
      <TaskInput onAdd={addTask} />
      <TaskList
        tasks={tasks}
        onComplete={completeTask}
        onDelete={deleteTask}
      />
    </div>
  );
}

export default App;
```

#### Step 5: Data Flow Diagram

```
App (holds state: tasks)
│
├─ TaskInput (calls onAdd → App)
│
└─ TaskList (receives tasks array)
      └─ TaskItem (calls onComplete/onDelete → App)
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Define App Requirements for a Habit Tracker

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Practice translating user needs into concrete app requirements and features.

**Description:**  
Before writing any code, it’s important to clarify what your app should do. In this exercise, you’ll imagine you’re building a simple Habit Tracker app. You’ll outline requirements and turn them into a feature list. This step is crucial for keeping your project focused and manageable.

**Instructions:**
1. Read the following scenario:  
   *You are building a Habit Tracker for users who want to track daily habits, mark them as done, and view progress.*
2. Write down 3-5 requirements based on what you think users need.
3. Translate each requirement into a concrete feature (e.g., "Users can add new habits").
4. Organize your features into a bullet point list.

**Expected Outcome:**  
A clear list of requirements and corresponding features, such as:
- Users can add new habits.
- Users can mark habits as completed for the day.
- Users can view a list of their habits.
- Users can see their habit completion progress over time.

**Hints:**
- Think about the main actions a user would want to perform.
- Focus on basic needs before adding advanced features.

**Sample Solution/Approach:**
Requirements:
- Users should be able to track multiple habits.
- Users want to mark habits as completed each day.
- Users want to see their progress.

Features:
- Add new habits
- Mark habits as done for the day
- Display all habits in a list
- Show completion streaks or percentages

**Real-World Application:**  
Defining requirements is the first step in any software project, ensuring you build what users truly need.

**Extension Challenge:**  
Add an "advanced" requirement and feature, like "Users can delete habits" or "Users can edit habit names."

---

### Exercise 2: Sketching a Component Structure

**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Gain hands-on experience in breaking an app down into components.

**Description:**  
Now that you have your features, it’s time to decide *how* to build them using React components. In this exercise, you’ll sketch a component hierarchy for the Habit Tracker app and briefly describe each component's role.

**Instructions:**
1. Review your feature list from Exercise 1.
2. Draw or list the components you think you'll need (e.g., `<App />`, `<HabitInput />`, `<HabitList />`, `<HabitItem />`, `<ProgressBar />`).
3. For each component, write 1-2 sentences describing its responsibility.
4. Indicate parent-child relationships (e.g., `<App />` contains `<HabitInput />` and `<HabitList />`).

**Expected Outcome:**  
A simple diagram or outline showing the main components and their relationships, with brief descriptions.

**Hints:**
- Start with `<App />` as the root.
- Think about which features need their own UI sections or logic.

**Sample Solution/Approach:**
```
App
│
├─ HabitInput (allows users to add a new habit)
├─ HabitList (displays all habits)
│    └─ HabitItem (displays a single habit with mark-as-done button)
└─ ProgressBar (shows overall completion progress)
```
Descriptions:
- `<HabitInput />`: Lets users type in a new habit and add it.
- `<HabitList />`: Shows all current habits.
- `<HabitItem />`: Shows one habit and a button to mark as done.
- `<ProgressBar />`: Visualizes how many habits have been completed today.

**Real-World Application:**  
Component planning is how professional React developers organize complex UIs into reusable parts.

**Extension Challenge:**  
Suggest how you might break down `<HabitItem />` further for more advanced features (e.g., editing or streak display).

---

### Exercise 3: Plan the Data Flow and State Placement

**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Practice determining where state should live and how data moves between components.

**Description:**  
Deciding where to keep your state and how components communicate are critical planning steps. In this exercise, you’ll decide which state variables are needed for your Habit Tracker, where they should live, and how data and actions flow between components.

**Instructions:**
1. List all the pieces of information (state) your app needs to track (e.g., list of habits, which are completed today).
2. For each state variable, decide which component should own it (usually the closest common ancestor of the components that need it).
3. Diagram or describe how data flows from parent to child (via props) and how actions (like marking a habit done) flow from child to parent (via callback functions).
4. Write a small code snippet using `useState` in the component you chose to own the state.

**Expected Outcome:**  
A documented plan for state placement and data flow, plus a code example showing initial state setup with `useState`.

**Hints:**
- If multiple components need access to the same piece of state, lift it to their common parent.
- Actions initiated in child components can use callback functions passed down from parents.

**Sample Solution/Approach:**
State variables:
- `habits` (array of habits, each with a name and completion status)
- `progress` (derived from habits)

State owner:
- `habits` lives in `<App />`
- `progress` can be derived in `<App />` and passed as prop to `<ProgressBar />`

Data flow:
- `<HabitInput />` notifies `<App />` when a new habit is added.
- `<HabitList />` receives `habits` as prop.
- `<HabitItem />` receives habit data and a callback to mark as done.

Code example:
```jsx
function App() {
  const [habits, setHabits] = useState([]);
  // ...handlers for adding and marking habits
}
```

**Real-World Application:**  
Correct data flow planning cuts down on bugs and makes your code easier to understand and maintain.

**Extension Challenge:**  
Suggest how to persist the `habits` state to localStorage using `useEffect`.

---

### Exercise 4: Mapping Features to Hooks

**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Connect planned features to specific React hooks and explain your reasoning.

**Description:**  
This exercise helps bridge the gap between your feature/component plans and the React hooks you'll use to implement them. You’ll identify which hooks (`useState`, `useEffect`, or others) are needed for each feature and explain why.

**Instructions:**
1. Take your feature/component plan from Exercises 1 and 2.
2. For each feature, specify which React hook(s) you'll use and in which component.
3. Write a brief explanation for each choice.
4. For one feature, write a sample hook implementation (e.g., using `useState` to manage the habits list).

**Expected Outcome:**  
A table or list matching features/components to hooks, with explanations and a code snippet.

**Hints:**
- `useState` is for state that changes over time (like habits).
- `useEffect` is for side effects (like saving to localStorage).
- Think about which component needs to "remember" information.

**Sample Solution/Approach:**
| Feature                 | Component     | Hook(s) Used   | Explanation                                         |
|-------------------------|--------------|---------------|-----------------------------------------------------|
| Add new habit           | App          | useState      | Need to keep track of an array of habits            |
| Mark habit as done      | App          | useState      | Update habit's completion status in state           |
| Display progress        | ProgressBar  | useState/Prop | Receives computed progress as prop from App         |
| Store habits persistently| App          | useEffect     | Save habits to localStorage on change               |

Sample code for `useState`:
```jsx
const [habits, setHabits] = useState(() => {
  const saved = localStorage.getItem('habits');
  return saved ? JSON.parse(saved) : [];
});
```

**Real-World Application:**  
Choosing the right hooks during planning saves time and prevents refactoring later.

**Extension Challenge:**  
Identify a scenario where `useContext` might be useful in this app (e.g., theme or user authentication).

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: Thinking in React](https://react.dev/learn/thinking-in-react)
- [React Hooks at a Glance](https://react.dev/reference/react)
- [“Lifting State Up” in React](https://react.dev/learn/sharing-state-between-components)
- [Planning Large React Apps](https://kentcdodds.com/blog/application-state-management-with-react)
- [Learn React with Codecademy](https://www.codecademy.com/learn/react-101)

---

## 5. Key Takeaways and Summary

- **Careful planning** is essential before building a React app: define clear requirements and features to guide development.
- **Component structure** should reflect your features, making your UI modular and maintainable.
- **Data flow** in React is generally top-down; state should be placed in the component that needs to manage or coordinate it.
- **React hooks** like `useState` and `useEffect` are powerful tools for managing state and side effects in functional components.
- Mapping features to components and then to hooks makes the transition from *idea* to *code* smooth and efficient.
- Real-world projects always begin with clear requirements, thoughtful component design, and planned data flow—skills you’re now ready to practice!

---

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** 

---

### Exercise 3

📝 **Task:** Difficulty:** Beginner

---

### Exercise 4

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 5

📝 **Task:** Objective:** Practice translating user needs into concrete app requirements and features.

---

### Exercise 6

📝 **Task:** Description:**

---

### Exercise 7

📝 **Task:** Instructions:**

---

### Exercise 8

📝 **Task:** You are building a Habit Tracker for users who want to track daily habits, mark them as done, and view progress.*

---

### Exercise 9

📝 **Task:** Expected Outcome:**

---

### Exercise 10

📝 **Task:** Users can add new habits.

---

### Exercise 11

📝 **Task:** Users can mark habits as completed for the day.

---

### Exercise 12

📝 **Task:** Users can view a list of their habits.

---

### Exercise 13

📝 **Task:** Users can see their habit completion progress over time.

---

### Exercise 14

📝 **Task:** Hints:**

---

### Exercise 15

📝 **Task:** Think about the main actions a user would want to perform.

---

### Exercise 16

📝 **Task:** Focus on basic needs before adding advanced features.

---

### Exercise 17

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 18

📝 **Task:** Users should be able to track multiple habits.

---

### Exercise 19

📝 **Task:** Users want to mark habits as completed each day.

---

### Exercise 20

📝 **Task:** Users want to see their progress.

---

### Exercise 21

📝 **Task:** Add new habits

---

### Exercise 22

📝 **Task:** Mark habits as done for the day

---

### Exercise 23

📝 **Task:** Display all habits in a list

---

### Exercise 24

📝 **Task:** Show completion streaks or percentages

---

### Exercise 25

📝 **Task:** Real-World Application:**

---

### Exercise 26

📝 **Task:** Extension Challenge:**

---

### Exercise 27

📝 **Task:** 

---

### Exercise 28

📝 **Task:** Difficulty:** Beginner

---

### Exercise 29

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 30

📝 **Task:** Objective:** Gain hands-on experience in breaking an app down into components.

---

### Exercise 31

📝 **Task:** Description:**

---

### Exercise 32

📝 **Task:** Instructions:**

---

### Exercise 33

📝 **Task:** Expected Outcome:**

---

### Exercise 34

📝 **Task:** Hints:**

---

### Exercise 35

📝 **Task:** Start with `<App />` as the root.

---

### Exercise 36

📝 **Task:** Think about which features need their own UI sections or logic.

---

### Exercise 37

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 38

📝 **Task:** `<HabitInput />`: Lets users type in a new habit and add it.

---

### Exercise 39

📝 **Task:** `<HabitList />`: Shows all current habits.

---

### Exercise 40

📝 **Task:** `<HabitItem />`: Shows one habit and a button to mark as done.

---

### Exercise 41

📝 **Task:** `<ProgressBar />`: Visualizes how many habits have been completed today.

---

### Exercise 42

📝 **Task:** Real-World Application:**

---

### Exercise 43

📝 **Task:** Extension Challenge:**

---

### Exercise 44

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 45

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 46

📝 **Task:** Objective:** Practice determining where state should live and how data moves between components.

---

### Exercise 47

📝 **Task:** Description:**

---

### Exercise 48

📝 **Task:** Instructions:**

---

### Exercise 49

📝 **Task:** Expected Outcome:**

---

### Exercise 50

📝 **Task:** Hints:**

---

### Exercise 51

📝 **Task:** If multiple components need access to the same piece of state, lift it to their common parent.

---

### Exercise 52

📝 **Task:** Actions initiated in child components can use callback functions passed down from parents.

---

### Exercise 53

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 54

📝 **Task:** `habits` (array of habits, each with a name and completion status)

---

### Exercise 55

📝 **Task:** `progress` (derived from habits)

---

### Exercise 56

📝 **Task:** `habits` lives in `<App />`

---

### Exercise 57

📝 **Task:** `progress` can be derived in `<App />` and passed as prop to `<ProgressBar />`

---

### Exercise 58

📝 **Task:** `<HabitInput />` notifies `<App />` when a new habit is added.

---

### Exercise 59

📝 **Task:** `<HabitList />` receives `habits` as prop.

---

### Exercise 60

📝 **Task:** `<HabitItem />` receives habit data and a callback to mark as done.

---

### Exercise 61

📝 **Task:** Real-World Application:**

---

### Exercise 62

📝 **Task:** Extension Challenge:**

---

### Exercise 63

📝 **Task:** 

---

### Exercise 64

📝 **Task:** Difficulty:** Challenge

---

### Exercise 65

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 66

📝 **Task:** Objective:** Connect planned features to specific React hooks and explain your reasoning.

---

### Exercise 67

📝 **Task:** Description:**

---

### Exercise 68

📝 **Task:** Instructions:**

---

### Exercise 69

📝 **Task:** Expected Outcome:**

---

### Exercise 70

📝 **Task:** Hints:**

---

### Exercise 71

📝 **Task:** `useState` is for state that changes over time (like habits).

---

### Exercise 72

📝 **Task:** `useEffect` is for side effects (like saving to localStorage).

---

### Exercise 73

📝 **Task:** Think about which component needs to "remember" information.

---

### Exercise 74

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 75

📝 **Task:** Real-World Application:**

---

### Exercise 76

📝 **Task:** Extension Challenge:**

---

### Exercise 77

📝 **Task:** 

---

### Exercise 78

📝 **Task:** Real-world projects always begin with clear requirements, thoughtful component design, and planned data flow—skills you’re now ready to practice!

---

### Exercise 79

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- [React Official Documentation: Thinking in React](https://react.dev/learn/thinking-in-react)
- [React Hooks at a Glance](https://react.dev/reference/react)
- [“Lifting State Up” in React](https://react.dev/learn/sharing-state-between-components)
- [Planning Large React Apps](https://kentcdodds.com/blog/application-state-management-with-react)
- [Learn React with Codecademy](https://www.codecademy.com/learn/react-101)
- 
- **Careful planning** is essential before building a React app: define clear requirements and features to guide development.
- **Component structure** should reflect your features, making your UI modular and maintainable.
- **Data flow** in React is generally top-down; state should be placed in the component that needs to manage or coordinate it.
- **React hooks** like `useState` and `useEffect` are powerful tools for managing state and side effects in functional components.
- Mapping features to components and then to hooks makes the transition from *idea* to *code* smooth and efficient.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
