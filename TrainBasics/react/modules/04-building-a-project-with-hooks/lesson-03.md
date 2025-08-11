# Lesson 03: Adding Navigation and Routing

**Module:** Building a Project with Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Implement navigation in your React app
- Understand how to handle routing in a SPA

## 📚 Lesson Content

## Module: Building a Project with Hooks
### Lesson: Adding Navigation and Routing
#### Topic: React Hooks
#### Skill Level: Beginner
#### Language: English

### Learning Objectives:
- Implement navigation in your React app
- Understand how to handle routing in a Single Page Application (SPA)

---

### 1. Comprehensive Explanation of the Concepts

In modern web development, creating seamless, fast, and responsive web applications is paramount. Single Page Applications (SPAs) achieve this by loading a single HTML page and dynamically updating that page as the user interacts with the app. React, a popular JavaScript library for building user interfaces, enables the construction of such SPAs.

**Navigation and Routing in SPAs**: 
Navigation refers to the methods in the application that allow users to move across different parts of the application. Routing is the mechanism that handles the user's requests to different parts of the application and serves the correct content. In React, this is often handled by a library called `React Router`.

**React Router**:
`React Router` is a standard library for routing in React. It enables the navigation among views of various components in a React Application, allows changing the browser URL, and keeps UI in sync with the URL.

**Hooks in React**:
React Hooks are functions that let you hook into React state and lifecycle features from function components. Hooks do not work inside classes — they let you use React without classes. The most relevant hooks for routing are `useState` and `useEffect`.

### 2. Step-by-Step Examples with Code

**Setting up Routing using React Router**:
To add navigation and routing to a React application, you need to use `React Router`. Below are the steps to set it up:

1. **Installation**:
   First, you need to add `React Router` to your project. In your project directory, run:
   ```bash
   npm install react-router-dom
   ```

2. **Basic Routing Setup**:
   Here is how you can set up basic routing in your application:
   ```jsx
   import React from 'react';
   import { BrowserRouter as Router, Route, Switch } from 'react-router-dom';
   import Home from './components/Home';
   import About from './components/About';

   function App() {
     return (
       <Router>
         <Switch>
           <Route exact path="/" component={Home} />
           <Route path="/about" component={About} />
         </Switch>
       </Router>
     );
   }

   export default App;
   ```

   In this setup, `Router` wraps the entire application, and `Switch` is used to render only the first route that matches the location. `Route` is used to declare the path and the component that should be rendered.

### 3. Hands-on Exercises

- **Exercise 1: Basic Routing** (Easy)
  - Create a new React application and add `react-router-dom` to your project.
  - Set up three routes: Home, About, and Contact. Create simple components for each and test the routing.

- **Exercise 2: Nested Routing** (Medium)
  - Inside your About component, create two sub-routes: Team and Company. Set up nested routes and make sure navigation between these works seamlessly.

- **Exercise 3: Redirects** (Challenging)
  - Implement a login flow where accessing the Profile page redirects to a Login page if the user is not authenticated.

### 4. Additional Resources for Further Learning

- [React Router Documentation](https://reactrouter.com/)
- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [FreeCodeCamp: Learn React Router in 5 Minutes](https://www.freecodecamp.org/news/react-router-in-5-minutes/)

### 5. Key Takeaways and Summary

In this lesson, we covered how to implement navigation and handle routing in a SPA using React and React Router. We explored the setup of basic routing and how React Hooks can be utilized in functional components for managing state and side effects related to routing changes. Understanding these concepts will help you build more interactive and user-friendly web applications.

Remember, routing is a fundamental aspect of SPA development, and mastering it will significantly enhance the user experience of your applications.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Navigation and Routing in SPAs**:

### Exercise 2

React Router**:

### Exercise 3

Hooks in React**:

### Exercise 4

Setting up Routing using React Router**:

### Exercise 5

**Exercise 1: Basic Routing** (Easy)

### Exercise 6

Create a new React application and add `react-router-dom` to your project.

### Exercise 7

Set up three routes: Home, About, and Contact. Create simple components for each and test the routing.

### Exercise 8

**Exercise 2: Nested Routing** (Medium)

### Exercise 9

Inside your About component, create two sub-routes: Team and Company. Set up nested routes and make sure navigation between these works seamlessly.

### Exercise 10

**Exercise 3: Redirects** (Challenging)

### Exercise 11

Implement a login flow where accessing the Profile page redirects to a Login page if the user is not authenticated.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Router Documentation](https://reactrouter.com/)
- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [FreeCodeCamp: Learn React Router in 5 Minutes](https://www.freecodecamp.org/news/react-router-in-5-minutes/)

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
