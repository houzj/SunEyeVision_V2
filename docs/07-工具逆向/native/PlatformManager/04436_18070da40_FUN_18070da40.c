
bool FUN_18070da40(longlong param_1)

{
  char cVar1;
  
  cVar1 = FUN_1807050e0(param_1 + 0x30);
  if (cVar1 == '\0') {
    return false;
  }
  cVar1 = FUN_1807317f0(param_1 + 8);
  return cVar1 != '\0';
}

