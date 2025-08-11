Build a dotnet 9 console app. (c#)

Features:

- input parameters
    - Learning Topic
    - Skill Level
    - Language
    - Output Directory


Based on the parameters, the app should generate markdown files with the following content:
- a complete training path and materials on the topic with the skill level and in the selected language.

Use OpenRouter.ai API to get the content.
Use the best models available on OpenRouter.ai. Depending on the topic, use different models.

Use Context7 MCP for up to date documentation on openrouter.ai models.



## Improvements

### Improvement 1

Add generation statistics.
Generate a json that contains the following information:
- Total time taken to generate the training materials
- Total tokens used
- Total cost

Save the json in the output directory.


### Improvement 2

Use openrouter.ai api to get a list of available models with there description and price.
Based on the capability of the models and on the topic, select the best model to use. Use a reasoning model to determine the best model.

Also store the used prompts in the output directory. (json file with the prompts and the model used).

### Improvement 3

The generated exercises should be more elaborated and meaningfull. In the current version they are too simple, just a list of exercises.
Make them more elaborated and meaningfull. And they should relate to the content of the lesson.

### Improvement 4

To make the generation of the lessons quicker, can you generate them in parallel?

### Improvement 5

Add a parameter ton indicate the number of lessons to generate. Default value = 3.