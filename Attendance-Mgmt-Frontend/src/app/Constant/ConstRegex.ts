export const RegexPatterns = {
    noOnlySpaces: /^(?!\s+$).*$/,
    name:/^[a-zA-Z\s]+$/,
    phoneNumber:/^[0-9]{10}$/,
    password:/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/
  };