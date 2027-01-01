using UnityEngine;
namespace ARCampusNavigation { public class DestinationButton:MonoBehaviour { public string destinationName; public CampusNavigationManager navigation; public void Navigate(){navigation.SelectDestination(destinationName);} } }
