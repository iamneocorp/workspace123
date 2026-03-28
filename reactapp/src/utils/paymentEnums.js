// Payment Enum Mappings
// These match the backend C# enums

// PaymentMethod enum (0-4)
export const PaymentMethod = {
    CREDIT_CARD: 0,
    DEBIT_CARD: 1,
    UPI: 2,
    WALLET: 3,
    CASH_ON_DELIVERY: 4,
};

// PaymentStatus enum (0-3)
export const PaymentStatus = {
    PENDING: 0,
    COMPLETED: 1,
    FAILED: 2,
    REFUNDED: 3,
};

// Helper functions to get payment method names
export const getPaymentMethodName = (method) => {
    const methodNames = {
        0: 'CREDIT_CARD',
        1: 'DEBIT_CARD',
        2: 'UPI',
        3: 'WALLET',
        4: 'CASH_ON_DELIVERY',
    };
    return methodNames[method] || `UNKNOWN (${method})`;
};

// Helper functions to get payment method display labels
export const getPaymentMethodLabel = (method) => {
    const methodLabels = {
        0: '💳 Credit Card',
        1: '💳 Debit Card',
        2: '📱 UPI',
        3: '👛 Digital Wallet',
        4: '💵 Cash on Delivery',
    };
    return methodLabels[method] || 'Unknown Method';
};

// Helper functions to get payment status names
export const getPaymentStatusName = (status) => {
    const statusNames = {
        0: 'PENDING',
        1: 'COMPLETED',
        2: 'FAILED',
        3: 'REFUNDED',
    };
    return statusNames[status] || `UNKNOWN (${status})`;
};

// Helper functions to get payment status badge classes
export const getPaymentStatusBadgeClass = (status) => {
    const statusClasses = {
        0: 'badge-warning',   // PENDING
        1: 'badge-success',   // COMPLETED
        2: 'badge-danger',    // FAILED
        3: 'badge-info',      // REFUNDED
    };
    return statusClasses[status] || 'badge-secondary';
};

// Payment methods array for forms
export const paymentMethodOptions = [
    { value: 0, name: 'CREDIT_CARD', label: '💳 Credit Card', icon: '💳' },
    { value: 1, name: 'DEBIT_CARD', label: '💳 Debit Card', icon: '💳' },
    { value: 2, name: 'UPI', label: '📱 UPI', icon: '📱' },
    { value: 3, name: 'WALLET', label: '👛 Digital Wallet', icon: '👛' },
    { value: 4, name: 'CASH_ON_DELIVERY', label: '💵 Cash on Delivery', icon: '💵' },
];
