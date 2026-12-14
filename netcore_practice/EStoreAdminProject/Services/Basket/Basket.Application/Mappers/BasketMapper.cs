using Basket.Application.DTOs;
using Basket.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Mappers
{
    public static class BasketMapper
    {

        public static BasketCheckout ToDTOMapper(this CreateBasketCheckOutDTO createBasketCheckOutDTO)
        {
            BasketCheckout? basketCheckout = null;

            if (createBasketCheckOutDTO != null) 
            { 
                basketCheckout = new BasketCheckout();
                basketCheckout.UserName = createBasketCheckOutDTO.UserName;
                basketCheckout.CartItems = createBasketCheckOutDTO.ShoppingCarts.ToCartMapper();
            }
            return basketCheckout;

        }

        public static List<CartInformation> ToCartMapper(this List<CreateShoppingCartDTO> cartItemDTOs)
        {
            List<CartInformation> CartInformation = null;

            if (cartItemDTOs.Any())
            {
                CartInformation = new List<CartInformation>();
                foreach (var cartitem in cartItemDTOs)
                {
                    CartInformation.Add(new CartInformation()
                    {
                        productId = cartitem.ProductId,
                        productName = cartitem.ProductName,
                        productImage = cartitem.ImageFilePath,
                        productPrice = cartitem.Price,
                        productQuantity = cartitem.Quantity
                    }
                    );

                }
            }

            return CartInformation;
        }
        public static BasketCheckOutDTO ToMapper(this BasketCheckout basketCheckout)
        {
            BasketCheckOutDTO? basketCheckOutDTO = null;

            if (basketCheckout != null)
            {
                basketCheckOutDTO = new BasketCheckOutDTO(
                    basketCheckout.UserName,
                    basketCheckout.CartItems.ToListCartMapper()
            );
            }

            return basketCheckOutDTO;
        }

        public static List<CartItemDTO> ToListCartMapper(this List<CartInformation> cartItems)
        {
            List<CartItemDTO>? cartItemDTOs = null;
            if (cartItems != null)
            {
                cartItemDTOs = new List<CartItemDTO>();
                foreach (var cartitem in cartItems)
                {
                    CartItemDTO cartItemDTO = new CartItemDTO(
                        cartitem.productId,
                        cartitem.productName,
                        cartitem.productDescription,
                        cartitem.productImage,
                        cartitem.productPrice,
                        cartitem.productQuantity
                    );
                    cartItemDTOs.Add(cartItemDTO);
                }
            }
            return cartItemDTOs;
        }

    }
}
