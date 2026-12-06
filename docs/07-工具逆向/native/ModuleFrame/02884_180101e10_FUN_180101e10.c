
byte * FUN_180101e10(byte *param_1,int *param_2)

{
  int iVar1;
  
  while( true ) {
    if (((uint)(int)(char)*param_1 >> 7 & 1) != 0) {
      return param_1;
    }
    iVar1 = isspace((uint)*param_1);
    if (iVar1 == 0) break;
    if ((param_2 != (int *)0x0) && (*param_1 == 10)) {
      *param_2 = *param_2 + 1;
    }
    param_1 = param_1 + 1;
  }
  return param_1;
}

