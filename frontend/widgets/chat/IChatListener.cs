// A widget that shows chat. Main hands each one the source of messages.
public interface IChatListener
{
	void Listen(IChatSource source);
}
