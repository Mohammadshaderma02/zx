import React from 'react';
import {
  Card,
  CardContent,
  Typography,
  Box,
  Avatar,
} from '@mui/material';
import { styled } from '@mui/material/styles';

// Styled MUI components
const StyledCard = styled(Card)({
  border: '1px solid #EFECEC',
  borderRadius: '12px',
  boxShadow: 'none',
  backgroundColor: '#FFF',
  flex: 1,
});

const StyledCardContent = styled(CardContent)({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
  padding: '15px 22px 15px 26px',
});

const TextContainer = styled(Box)({
  display: 'flex',
  flexDirection: 'column',
  alignItems: 'flex-start',
  gap: '4px',
});

const LabelText = styled(Typography)({
  fontFamily: 'Zain, Helvetica, Arial, sans-serif',
  fontWeight: 400,
  color: '#000000',
  fontSize: '14px',
  lineHeight: '20px',
});

const ValueText = styled(Typography)({
  fontFamily: 'Zain, Helvetica, Arial, sans-serif',
  fontWeight: 700,
  color: '#000000',
  fontSize: '25px',
  lineHeight: '32.5px',
});

const IconContainer = styled(Avatar)({
  width: '57px',
  height: '57px',
  backgroundColor: 'transparent',
});

// Component
const CompletedProfilesCard = ({ count = 4, label = 'Completed profiles' }) => {
  return (
    <StyledCard>
      <StyledCardContent>
        <TextContainer>
          <LabelText>{label}</LabelText>
          <ValueText>{count}</ValueText>
        </TextContainer>
        <IconContainer variant="square">
          <img
            src="https://c.animaapp.com/mdu9erczwFIcoJ/img/check-circle.png"
            alt="Check icon"
            style={{ width: '100%', height: '100%' }}
          />
        </IconContainer>
      </StyledCardContent>
    </StyledCard>
  );
};

export default CompletedProfilesCard;
