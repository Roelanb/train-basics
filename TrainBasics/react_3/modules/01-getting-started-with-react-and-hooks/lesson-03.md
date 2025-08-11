# Lesson 03: Setting Up Your Development Environment

**Module:** Getting Started with React and Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Install Node.js and npm
- Create a React application using Create React App

## 📚 Lesson Content

# Module: Getting Started with React and Hooks  
## Lesson: Setting Up Your Development Environment  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What Are React and React Hooks?

**React** is a popular open-source JavaScript library for building interactive user interfaces, especially single-page applications (SPAs). Developed by Facebook, React makes it easy to build and maintain complex UIs by breaking them down into reusable, self-contained components. React’s component-based architecture allows you to manage and display data efficiently, while keeping your code organized.

A key feature of React is its use of a “virtual DOM” – a lightweight copy of the actual Document Object Model (DOM) in the browser. React updates the virtual DOM when changes occur, compares it to the previous state, and efficiently updates only the parts of the real DOM that have changed. This leads to fast, responsive applications.

**React Hooks** are special functions introduced in React 16.8 that allow you to use React features like state and lifecycle methods inside functional components. Previously, only class components could handle state and lifecycle logic. With hooks, you can write cleaner, more concise functional components and still manage state, side effects, context, and more.

The most common React hooks are:

- `useState`: Allows you to add state to functional components.
- `useEffect`: Lets you perform side effects (like data fetching or DOM manipulation) in function components.
- Others include `useContext`, `useReducer`, and custom hooks.

This lesson focuses on setting up the environment necessary to start using React and hooks in your projects.

---

### Setting Up Your Development Environment

Before you can build React applications and use hooks, you need a working development environment. This involves:

1. **Installing Node.js and npm**  
Node.js is a runtime environment that lets you run JavaScript code outside of a browser. It’s essential for running the development tools and build processes that power modern JavaScript applications, including React.

npm (Node Package Manager) comes bundled with Node.js. It allows you to install third-party packages (like React itself) and manage project dependencies.

2. **Creating a React Application with Create React App**  
[Create React App](https://create-react-app.dev/) is a command-line tool that automates the setup of a new React project. It provides a ready-to-use structure, configures build tools (like Babel and Webpack) behind the scenes, and sets up a development server so you can start coding right away.

By the end of this lesson, you’ll have:

- Installed Node.js and npm on your computer.
- Used Create React App to scaffold a new React project.
- Verified that your environment is working by starting the development server and seeing your first React page.

This setup is foundational for all future React work, including learning and using React Hooks.

---

## 2. Step-by-Step Examples

### Step 1: Install Node.js and npm

#### a) Download Node.js

- **Go to the official Node.js website:** [https://nodejs.org/](https://nodejs.org/)
- You’ll see two versions: LTS (Long Term Support) and Current. For most users, **LTS is recommended** for stability.

#### b) Install Node.js

- Download the installer for your operating system (Windows, macOS, or Linux).
- Run the installer and follow the prompts. Accept the license agreement and default settings.

#### c) Verify Installation

- Open your terminal (Command Prompt, PowerShell, or Terminal app).
- Check the installed versions:
    ```bash
    node --version
    npm --version
    ```
  - You should see version numbers for both Node and npm.

---

### Step 2: Create a React Application Using Create React App

#### a) Open Your Terminal

Navigate to the folder where you want to create your project. For example:
```bash
cd Desktop
```

#### b) Run Create React App

- Use the following command to create a new React project (replace `my-app` with your project name):
    ```bash
    npx create-react-app my-app
    ```
- `npx` is a tool that comes with npm 5.2+ and lets you run packages without installing them globally.
- This command will create a new folder called `my-app` with all necessary files and dependencies.

#### c) Navigate Into Your Project Folder

```bash
cd my-app
```

#### d) Start the Development Server

```bash
npm start
```
- This will start the React development server.
- Your browser should automatically open at [http://localhost:3000](http://localhost:3000) and display the default React welcome page.

#### e) Explore the Project Structure

- Open the `my-app` folder in your code editor (e.g., Visual Studio Code).
- Key folders/files:
    - `src/`: Source code for your app.
    - `public/`: Static files like `index.html`.
    - `package.json`: Lists dependencies and project settings.

---

### Step 3: Confirm React Hooks Are Ready to Use

- Open `src/App.js` in your editor.  
- Try using the `useState` hook:

    ```javascript
    import React, { useState } from 'react';

    function App() {
      const [count, setCount] = useState(0);

      return (
        <div>
          <p>You clicked {count} times</p>
          <button onClick={() => setCount(count + 1)}>
            Click me
          </button>
        </div>
      );
    }

    export default App;
    ```

- Save the file. Your browser should automatically reload, and you’ll see a button that increments a counter when clicked.  
- Congratulations! You’re ready to start building with React and hooks.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Installing Node.js and npm on Your Computer
**Difficulty:** Beginner  
**Estimated Time:** 10-15 minutes  
**Objective:** Ensure Node.js and npm are correctly installed and accessible from the command line.

**Description:**  
Modern React development relies on Node.js and npm for package management and running development tools. In this exercise, you’ll download and install Node.js (which includes npm) and verify the installation by checking their versions. This is the foundation for all React projects.

**Instructions:**
1. Visit [https://nodejs.org/](https://nodejs.org/).
2. Download the recommended LTS version for your operating system.
3. Run the installer and follow the setup prompts.
4. Once installation is complete, open your terminal or command prompt.
5. Type `node --version` and press Enter.
6. Type `npm --version` and press Enter.

**Expected Outcome:**  
You should see version numbers printed for both Node.js and npm, e.g., `v18.16.0` and `9.5.1`. If so, Node.js and npm are installed correctly.

**Hints:**
- If you get an error like “command not found”, try restarting your terminal or double-checking your installation.
- Make sure you’re not in a restricted folder that requires admin access.

**Sample Solution/Approach:**
- [Download and install Node.js](https://nodejs.org/en/download/)
- Example output:
    ```
    $ node --version
    v18.16.0
    $ npm --version
    9.5.1
    ```

**Real-World Application:**  
Almost every modern JavaScript project, not just React, relies on Node.js and npm. Mastering this step enables you to work with a vast ecosystem of tools and packages.

**Extension Challenge:**  
Install a global npm package, such as `npm install -g serve`, and verify that it’s available by running `serve --help`.

---

### Exercise 2: Creating Your First React Application  
**Difficulty:** Beginner  
**Estimated Time:** 15-20 minutes  
**Objective:** Use Create React App to scaffold a new React project and run the development server.

**Description:**  
Create React App is a powerful tool that sets up a ready-to-use React project with a single command. In this exercise, you’ll use it to generate a project, start the development server, and open your new app in the browser.

**Instructions:**
1. Open your terminal and navigate to the folder where you want your project.
2. Run `npx create-react-app my-first-react-app` (replace `my-first-react-app` with your preferred name).
3. Wait for the installation to complete (it may take a few minutes).
4. Change into your project directory: `cd my-first-react-app`.
5. Start the development server: `npm start`.
6. Your browser should open automatically to [http://localhost:3000](http://localhost:3000). If not, open it manually.

**Expected Outcome:**  
You see the default React welcome page, with the spinning React logo and some starter text.

**Hints:**
- If you get an error about “npx: command not found”, ensure npm is installed and up to date.
- If the port is already in use, the terminal may ask if you want to run on another port—type `Y` to confirm.

**Sample Solution/Approach:**
```bash
npx create-react-app my-first-react-app
cd my-first-react-app
npm start
```

**Real-World Application:**  
Scaffolding projects quickly is a common task in both professional and personal development workflows. Many teams use Create React App to ensure consistency.

**Extension Challenge:**  
Change the project's welcome message by editing `src/App.js`, e.g., replace “Edit `src/App.js` and save to reload.” with your own greeting.

---

### Exercise 3: Exploring Your React Project’s Structure  
**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Understand the organization of a React project and identify where to write code.

**Description:**  
A React project contains several folders and files. Knowing what each part does helps you navigate and edit your project efficiently. In this exercise, you’ll explore the structure, identify key files, and make your first code change.

**Instructions:**
1. Open your React project folder (`my-first-react-app`) in your code editor (e.g., VS Code).
2. Locate and open the `src` folder, then open `App.js`.
3. Change the default text inside the `<header>` tag to something unique (e.g., “Welcome to My React App!”).
4. Save the file and observe the browser automatically updating to show your change.
5. Find and open `public/index.html`. Notice how it contains a `<div id="root"></div>`.
6. Open `src/index.js` and identify where the `App` component is rendered into the DOM.

**Expected Outcome:**  
You’ll see your custom message in the browser, and you’ll understand how React starts rendering your components.

**Hints:**
- If changes don’t appear, ensure the development server is running and you saved your files.
- The actual HTML page is in `public/index.html`, but React renders your app into the `root` div.

**Sample Solution/Approach:**
Edit `src/App.js`:
```javascript
function App() {
  return (
    <div className="App">
      <header className="App-header">
        <p>Welcome to My React App!</p>
      </header>
    </div>
  );
}
```

**Real-World Application:**  
Understanding project structure is essential for collaborating with teams, debugging, and extending applications.

**Extension Challenge:**  
Add a new file named `Welcome.js` in the `src` folder. Create a simple functional component and import it into `App.js`.

---

### Exercise 4: Testing React Hooks with `useState`  
**Difficulty:** Beginner  
**Estimated Time:** 20-25 minutes  
**Objective:** Use the `useState` hook to add interactive state to a functional component.

**Description:**  
React Hooks allow you to add state and interactivity to your functional components. In this exercise, you’ll modify the `App.js` file to include a counter that increases when a button is clicked, using the `useState` hook.

**Instructions:**
1. Open `src/App.js` in your project.
2. Import the `useState` hook:  
    ```javascript
    import React, { useState } from 'react';
    ```
3. Inside your `App` function, add a line to create state:
    ```javascript
    const [count, setCount] = useState(0);
    ```
4. Replace the main content with:
    ```javascript
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
    ```
5. Save the file and test the button in your browser.

**Expected Outcome:**  
A button labeled “Click me” appears. Each time you click it, the number in the paragraph increases by 1.

**Hints:**
- Make sure you import `useState` properly.
- State values can be named anything, but `count` and `setCount` are conventional for counters.

**Sample Solution/Approach:**
```javascript
import React, { useState } from 'react';

function App() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}

export default App;
```

**Real-World Application:**  
Interactive features like counters, form inputs, and toggles all rely on state. `useState` is the foundation for building dynamic UIs.

**Extension Challenge:**  
Add a “Reset” button that sets the counter back to zero.

---

## 4. Additional Resources for Further Learning

- **Official React Documentation:**  
  [https://reactjs.org/docs/getting-started.html](https://reactjs.org/docs/getting-started.html)
- **Create React App Documentation:**  
  [https://create-react-app.dev/docs/getting-started/](https://create-react-app.dev/docs/getting-started/)
- **React Hooks Overview:**  
  [https://reactjs.org/docs/hooks-overview.html](https://reactjs.org/docs/hooks-overview.html)
- **Node.js Documentation:**  
  [https://nodejs.org/en/docs/](https://nodejs.org/en/docs/)
- **FreeCodeCamp’s React Tutorials:**  
  [https://www.freecodecamp.org/news/react-beginner-handbook/](https://www.freecodecamp.org/news/react-beginner-handbook/)

---

## 5. Key Takeaways and Summary

- **Node.js and npm** are essential tools for modern JavaScript and React development. Installing them enables you to manage dependencies and run development servers.
- **Create React App** simplifies the process of starting new React projects, setting up all necessary tooling behind the scenes.
- The **React project structure** includes folders like `src` (where you write code) and `public`. Understanding this organization helps you navigate and modify your apps efficiently.
- **React Hooks** like `useState` let you add state and interactivity to functional components, making your UIs dynamic and engaging.
- You now have a working development environment and have created your first interactive React component using hooks.

**You are now ready to build and explore more advanced React features, components, and hooks!**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

React** is a popular open-source JavaScript library for building interactive user interfaces, especially single-page applications (SPAs). Developed by Facebook, React makes it easy to build and maintain complex UIs by breaking them down into reusable, self-contained components. React’s component-based architecture allows you to manage and display data efficiently, while keeping your code organized.

</details>

---

### 🎯 Exercise 3

<details>
<summary><strong>Click to view exercise details</strong></summary>

React Hooks** are special functions introduced in React 16.8 that allow you to use React features like state and lifecycle methods inside functional components. Previously, only class components could handle state and lifecycle logic. With hooks, you can write cleaner, more concise functional components and still manage state, side effects, context, and more.

</details>

---

### Exercise 4

📝 **Task:** 

---

### Exercise 5

📝 **Task:** Difficulty:** Beginner

---

### Exercise 6

📝 **Task:** Estimated Time:** 10-15 minutes

---

### Exercise 7

📝 **Task:** Objective:** Ensure Node.js and npm are correctly installed and accessible from the command line.

---

### Exercise 8

📝 **Task:** Description:**

---

### Exercise 9

📝 **Task:** Instructions:**

---

### Exercise 10

📝 **Task:** Expected Outcome:**

---

### Exercise 11

📝 **Task:** Hints:**

---

### Exercise 12

📝 **Task:** If you get an error like “command not found”, try restarting your terminal or double-checking your installation.

---

### Exercise 13

📝 **Task:** Make sure you’re not in a restricted folder that requires admin access.

---

### Exercise 14

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 15

📝 **Task:** [Download and install Node.js](https://nodejs.org/en/download/)

---

### Exercise 16

📝 **Task:** Example output:

---

### Exercise 17

📝 **Task:** Real-World Application:**

---

### Exercise 18

📝 **Task:** Extension Challenge:**

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** Difficulty:** Beginner

---

### Exercise 21

📝 **Task:** Estimated Time:** 15-20 minutes

---

### Exercise 22

📝 **Task:** Objective:** Use Create React App to scaffold a new React project and run the development server.

---

### Exercise 23

📝 **Task:** Description:**

---

### Exercise 24

📝 **Task:** Instructions:**

---

### Exercise 25

📝 **Task:** Expected Outcome:**

---

### Exercise 26

📝 **Task:** Hints:**

---

### Exercise 27

📝 **Task:** If you get an error about “npx: command not found”, ensure npm is installed and up to date.

---

### Exercise 28

📝 **Task:** If the port is already in use, the terminal may ask if you want to run on another port—type `Y` to confirm.

---

### Exercise 29

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 30

📝 **Task:** Real-World Application:**

---

### Exercise 31

📝 **Task:** Extension Challenge:**

---

### Exercise 32

📝 **Task:** 

---

### Exercise 33

📝 **Task:** Difficulty:** Beginner

---

### Exercise 34

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 35

📝 **Task:** Objective:** Understand the organization of a React project and identify where to write code.

---

### Exercise 36

📝 **Task:** Description:**

---

### Exercise 37

📝 **Task:** Instructions:**

---

### Exercise 38

📝 **Task:** Expected Outcome:**

---

### Exercise 39

📝 **Task:** Hints:**

---

### Exercise 40

📝 **Task:** If changes don’t appear, ensure the development server is running and you saved your files.

---

### Exercise 41

📝 **Task:** The actual HTML page is in `public/index.html`, but React renders your app into the `root` div.

---

### Exercise 42

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 43

📝 **Task:** Real-World Application:**

---

### Exercise 44

📝 **Task:** Extension Challenge:**

---

### Exercise 45

📝 **Task:** 

---

### Exercise 46

📝 **Task:** Difficulty:** Beginner

---

### Exercise 47

📝 **Task:** Estimated Time:** 20-25 minutes

---

### Exercise 48

📝 **Task:** Objective:** Use the `useState` hook to add interactive state to a functional component.

---

### Exercise 49

📝 **Task:** Description:**

---

### Exercise 50

📝 **Task:** Instructions:**

---

### Exercise 51

📝 **Task:** Expected Outcome:**

---

### Exercise 52

📝 **Task:** Hints:**

---

### Exercise 53

📝 **Task:** Make sure you import `useState` properly.

---

### Exercise 54

📝 **Task:** State values can be named anything, but `count` and `setCount` are conventional for counters.

---

### Exercise 55

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 56

📝 **Task:** Real-World Application:**

---

### Exercise 57

📝 **Task:** Extension Challenge:**

---

### Exercise 58

📝 **Task:** 

---

### Exercise 59

📝 **Task:** You are now ready to build and explore more advanced React features, components, and hooks!**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **Official React Documentation:**
- **Create React App Documentation:**
- **React Hooks Overview:**
- **Node.js Documentation:**
- **FreeCodeCamp’s React Tutorials:**
- 
- **Node.js and npm** are essential tools for modern JavaScript and React development. Installing them enables you to manage dependencies and run development servers.
- **Create React App** simplifies the process of starting new React projects, setting up all necessary tooling behind the scenes.
- The **React project structure** includes folders like `src` (where you write code) and `public`. Understanding this organization helps you navigate and modify your apps efficiently.
- **React Hooks** like `useState` let you add state and interactivity to functional components, making your UIs dynamic and engaging.
- You now have a working development environment and have created your first interactive React component using hooks.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
