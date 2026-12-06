
bool FUN_1801bc0f0(longlong param_1)

{
  char cVar1;
  
  cVar1 = FUN_1801b38d0(param_1 + 0x60);
  if (cVar1 == '\0') {
    return false;
  }
  cVar1 = FUN_1801df590(param_1 + 8);
  return cVar1 != '\0';
}

