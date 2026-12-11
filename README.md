Name: David Montes-Vilanova
WSU ID: 11876023

# FINAL EXAM
## IMPLEMENTED

#3. Create Board - Boards are created using a board factory.
The board factory is called by the Application Controller, which is triggered by the UI.

#4. Create Card - Cards are created using a card factory.
The card factory is called by the Application Controller, which is triggered by the UI.

#5. Edit a Card - Cards are edited by passing a `Card Details` record to the CardEdit method. 
This allows cards to be updated dynamically based on the input of the card's required details.

#6. Assign a Card - Cards are assigned very simply. As a part of the card edit screen, cards can also be assigned a member that is a part of the team. (A team is a group of members that are a part of a board).

#7. Move a Card - In the edit card screen, the card can be moved to the immediate next step (if allowed), or moved back to any previous step in the board it is a part of.

#9. Watch a Card - The creator and assingee of a card are automatically watching it. Watchers are subscribers to the card's events that alert when certain properties are changed.

#10. Stop watching a Card - When the member stops watching a card, they unsubscribe from the card's event. 

#13. Undo/Redo - Undo/Redo function almost identically to the way it works in the spreadsheet application. When certain actions are preformed, they are saved in a undo or redo stack. (undo feeds redo). Each member has their own undo/redo state. (A member's actions don't populate another member's undo/redo state).

#14. Manage members - Members can be removed and added to teams/the board. This populated the member's own board collection with the board they have been added to.

#15. View activity history - Supported actions are stored on the board as history and can be viewed by the owner of the board.

## NOT IMPLEMENTED

#1. Register/create an account

#2. Login

#8. Add a dependency

#11. View my tasks

#12. Search cards