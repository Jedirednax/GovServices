# Gov Services

Currently This is a memory only application
## Compile
(Advanced Users)
The application uses Windows Forms. To compile, any C3 compiler should work.
It can be done through the command line, or a Editor Like VScode OR Visual Studio.
First
+ Download Zip File.
+ Extract contents.

For command Line(Advanced Users):
+ open the folder location in a command prompt.
+ check if the required compiler is install, if not install it(csc).
+ Build and compile the file.

For VS Code (Advanced Users):
+ Open the project and install appropriate C# compiler Like CMake.
+ You can then find the run menu, at the top and configure that to point to your folder location.

For Visual Studio (Advanced Users):
+ Open visual studio and either build ctrl + b then  or run it with f5.
## RUN
Once the application has been compiled or installed.
run From command Line(Advanced Users).
+ Find the Progame.exe(Either from your compile or From the Extracted Zip).
+ Open the file location in a Command prompt and Enter Program.exe.
Run From Editor(Intermediate Users):
+ Open the file location and use the command or short cut (f5) to run the opened files(Program.cs).
Run From Shortcut/ app Icon(All Users)
+ Click the Icon (GovService) or exe file.

## Use
The app will present a main menu to the user with there options:
+ Report Issues
+ View Events
+ View Service Status



Once the User selects a menu, a pop Form will request the required information.
(Required) Location: In the from of a text box.
(Required) Category: In the form of a combo box.
(Required) Description In the form of a rich text box.
(Optional) A file or Image: A file Dialog.

If any information is missing or needed the user, will be prompted with a Messaging stating what is required.
And will not add the report.
If the report has been added, a counter will go up. and the user will be prompted with the contents of
the newly entered report.
They will then be returned to the main menu where they can add a new report or close the app.


The user 
can select Events, This will take them to the display page.
Here the user can search by ticking the databoxes, and selecting a category.
(A category is required to search).
This will then produce a popup showing the results from the search.

To use the Service request Status Page.
The use will be Shown a (for now a random List of 30ish Service requests.)
TO view a service request. Find its GUID, and enter it into the Search box and click the button.
A popup will the show the details of that Request.

Change LOG 1.1:
 + Added option to add new Categories
 + Added File handling
 + Added EventAnouncment
 + Added EventAnouncment Searching
 + Added View Todays Event
 + Added Search History

Change Log 1.2:
 + Added Service Report
 + Added Binary Serach Tree
 + Added Graph to display Service Requests
Feed Back Change Log
 + Created new storage Helper
 + update data structures used for Handling reports
 + Fixed missing search Feature



# Implementation
 + AVL tree
 + The Use of a avl tree mean there is a set limit on how long a vale can be searched for. Which is defined by the Height of the tree.
 + This means if a user wants t search for a value they do not have to Seath the whole tree by instead only half at a time.
 + improving the time it takes to find a node.

 + Graph
 + The use of graph for displaying the Requests is useful as he request ha a set of dependencies that are stored an it the tree. To use the graph to link to is required values improves the  speed it takes to find them.
 + One a single request is found it is displayed with its dependences.

