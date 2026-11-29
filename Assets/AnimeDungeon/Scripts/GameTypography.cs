using UnityEngine;
namespace AnimeDungeon {
public class GameTypography:ScriptableObject {
 public Font body,emphasis,heading;
 static GameTypography cached;
 public static GameTypography Current=>cached?cached:cached=Resources.Load<GameTypography>("UI/Typography");
 public static Font Body=>Current&&Current.body?Current.body:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
 public static Font Choose(int size,bool bold)=>Current?(bold&&Current.emphasis?Current.emphasis:Current.body?Current.body:Body):Body;
}
}
