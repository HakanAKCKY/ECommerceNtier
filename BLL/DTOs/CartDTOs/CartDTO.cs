namespace BLL.DTOs.CartDTOs
{
    public class CartDTO
    {

        public Dictionary<int,CartItemDTO> _myCart = new Dictionary<int, CartItemDTO> ();

        public void AddItem(CartItemDTO cartItemDTO)
        {
            if(_myCart.ContainsKey(cartItemDTO.ProductId))
            {
                _myCart[cartItemDTO.ProductId].Quantity++;
            }
            else
            {
                _myCart.Add(cartItemDTO.ProductId, cartItemDTO);
            }
        }

        //UpdateQuantity
    }
}
