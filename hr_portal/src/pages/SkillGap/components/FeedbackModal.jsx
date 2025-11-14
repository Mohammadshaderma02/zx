// components/FeedbackModal.js
import React, { useState } from 'react';
import {
  Dialog,
  DialogContent,
  Typography,
  TextField,
  Button,
  Box,
} from '@mui/material';

const FeedbackModal = ({ open, onClose, onSubmit }) => {
  const [feedback, setFeedback] = useState('');

  const handleSubmit = () => {
    if (feedback.trim()) {
      onSubmit(feedback);
      setFeedback('');
      onClose();
    }
  };

  const handleCancel = () => {
    setFeedback('');
    onClose();
  };

  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth="sm"
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: '12px',
          padding: 2,
        },
      }}
    >
      <DialogContent sx={{ p: 3 }}>
        <Typography
          variant="h5"
          sx={{
            fontWeight: 'bold',
             mb: 3,
          }}
        >
          Feedback
        </Typography>

        <TextField
          multiline
          rows={8}
          fullWidth
          placeholder="Write your feedback here"
          value={feedback}
          onChange={(e) => setFeedback(e.target.value)}
          sx={{
            mb: 3,
            '& .MuiOutlinedInput-root': {
              borderRadius: '8px',
              backgroundColor: '#fafafa',
              '& fieldset': {
                borderColor: '#e0e0e0',
              },
              '&:hover fieldset': {
                borderColor: '#06424D',
              },
              '&.Mui-focused fieldset': {
                borderColor: '#06424D',
              },
            },
            '& .MuiInputBase-input::placeholder': {
              color: '#999',
              opacity: 1,
            },
          }}
        />

        <Box sx={{ display: 'flex', gap: 2 }}>
          <Button
            variant="outlined"
            onClick={handleCancel}
            fullWidth
            sx={{
              borderColor: '#e0e0e0',
              color: '#666',
              borderRadius: '8px',
              py: 1.5,
              textTransform: 'none',
              fontWeight: 500,
              '&:hover': {
                borderColor: '#999',
                backgroundColor: '#f5f5f5',
              },
            }}
          >
            Cancel
          </Button>
          <Button
            variant="contained"
            onClick={handleSubmit}
            fullWidth
            disabled={!feedback.trim()}
            sx={{
              backgroundColor: '#06424D',
              borderRadius: '8px',
              py: 1.5,
              textTransform: 'none',
              fontWeight: 500,
              '&:hover': {
                backgroundColor: '#054a57',
              },
              '&:disabled': {
                backgroundColor: '#cccccc',
              },
            }}
          >
            Submit
          </Button>
        </Box>
      </DialogContent>
    </Dialog>
  );
};

export default FeedbackModal;