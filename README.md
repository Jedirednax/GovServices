# Gov Services

Currently This is a memory only applicatoin
## Compile
(Advanced Users)
THe aplication uses Windows Forms. To compile, any C3 compiler should work.
It can be done through the command line, or a Editor LIke VScode OR Visual Studio.
First
+ DOwnload Zip FIle.
+ Extract contenst.

FOr command Line(Advanced Users):
+ open the folder location in a command prompt.
+ check if the required compiler is install, if not install it(csc).
+ Build and compile the file.

For VS Code (Advanced Users):
+ Opne the project and install aproptite C# comiler Like CMAke.
+ You can then find hte run menu, at the top and configure that to point to your folder location.

For Visual Studio (Advanced Users):
+ Open visual studio and either build ctrl+b then  or run it with f5.
## RUN
Once the application has been comiled or installed.
run FRom command Line(Advanced Users).
+ Find the Progame.exe(Either from your compile or From the Extracted Zip).
+ Open the file location in a Cmommand prompt and ENter Program.exe.
Run From Editor(Intermediate Users):
+ Open the file location and use the command or short cut (f5) to run the opend files(Program.cs).
Run From Shortcut/ app Icon(All Users)
+ Click the Icon (GovService) or exe file.

## Use
The app will preset a main menu to teh user with there options:
+ Report Issues
+ View Events
+ View Service Status



Once the User selects a menu, a pop Form will request the required information.
(Required) Location: In the from of a text box.
(Required) Category: In the form of a combo box.
(Required) Description In the form of a rich text box.
(Optional) A file or Image: A file Dailog.

If any information is missing or needed the user, will be prompted with a Messagin statign what is required.
ANd will not add the report.
If the report has been added, a counter will go up. and the user will be prompted with the contents of
the nrely entered report.
They will then be returned to the main menu where they can add a new report or close the app.


THe user 
can selct Events, THis will take them to the display page.
Here the user can search by ticking hte dateboxes, and selecting acategory.
(Acategory is required to search).
This will then produce a popup showing the results from the search.



Change LOG 1.1:
 + Added option to add new Categories
 + Added File handling
 + Added EventAnouncment
 + Added EventAnouncment Searching
 + Added View Todays Event
 + Added Search History

Change Log 1.2:
 + Added Service Report
 + Added BinarySerach Tree

FeedBackCHangeLog
 + Created new storgage Helper
 + update data structures used for Handlonig reports
 + Fixed missing search Feature


TODO
+ Service REquest
+ BinaryTree to store ServiceRequest
+ + Service REquest Status
  + Title
  + Date
  + type
  + location
  + GUID


  Implimintation Report
+ Complition Report
+ Recomendation Report



# Implimintation
 + AVL tree
 + THe use if the AVL tress is there is a lmited number of service erquests, with typiclay non repeationg types and values allowing for the use of a tree as they best suit Uniqu once off instances.
 + It also allows for ease of searhcing
 + Graph
 + The use of graph for displaying the REquests is useful as he request ha a set of dependencies that are stored an it the tree. To use the grapgh to likn to is requred values improves teh  speed it takes to find thm.
# Completed Prpject