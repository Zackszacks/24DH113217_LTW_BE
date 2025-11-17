using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.ViewModel
{
    public class CartService
    {
        private readonly HttpSessionStateBase session;

        public CartService(HttpSessionStateBase session)
        {
            this.session = session;
        }

        public Cart GetCart()
        {
            var cart = (Cart)session["cart"];
            if (cart == null)
            {
                cart = new Cart();
                session["cart"] = cart;
            }
            return cart;
        }

        public void ClearCart()
        {
            session["cart"] = null;
        }
    }
}