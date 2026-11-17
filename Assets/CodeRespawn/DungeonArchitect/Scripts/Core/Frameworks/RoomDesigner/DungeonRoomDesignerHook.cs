//$ Copyright 2015-25, Code Respawn Technologies Pvt Ltd - All Rights Reserved $//
using System.Linq;
using UnityEngine;
using DungeonArchitect.Utils;

namespace DungeonArchitect.RoomDesigner
{
    public class DungeonRoomDesignerHook : DungeonEventListener
    {

        public override void OnPostDungeonLayoutBuild(Dungeon dungeon, DungeonModel model)
        {
            var rooms = CompatUtils.FindObjectsByType<DungeonRoomDesigner>().Where(p => p.dungeon == dungeon).ToList();
            rooms.ForEach(r => r.GenerateLayout());
        }

        public override void OnDungeonMarkersEmitted(Dungeon dungeon, DungeonModel model, LevelMarkerList markers)
        {
            var rooms = CompatUtils.FindObjectsByType<DungeonRoomDesigner>().Where(p => p.dungeon == dungeon).ToList();
            rooms.ForEach(r => r.EmitMarkers(markers));
        }
    }
}
