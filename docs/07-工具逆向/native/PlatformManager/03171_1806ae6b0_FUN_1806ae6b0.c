
undefined4 FUN_1806ae6b0(char param_1)

{
  int iVar1;
  
  iVar1 = isspace(param_1);
  if (((iVar1 == 0) && (param_1 != '\n')) && (param_1 != '\r')) {
    return 0;
  }
  return 1;
}

