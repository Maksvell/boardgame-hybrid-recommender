import { ShoppingCart } from '@mui/icons-material';
import { Badge, IconButton } from '@mui/material';
import { useSelector } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { RootState } from '../../store/store';

const CartButton = () => {
  const navigate = useNavigate();
  const { items } = useSelector((state: RootState) => state.cart);
  const { isAuthenticated } = useSelector((state: RootState) => state.auth);

  const totalItems = items.reduce((sum, item) => sum + item.count, 0);

  const handleClick = () => {
    if (isAuthenticated) {
      navigate('/cart');
    } else {
      navigate('/login');
    }
  };

  return (
    <IconButton 
      color="primary" 
      onClick={handleClick}
      sx={{ ml: 2 }}
    >
      <Badge badgeContent={totalItems} color="error">
        <ShoppingCart />
      </Badge>
    </IconButton>
  );
};

export default CartButton;