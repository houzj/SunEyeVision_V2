
undefined8 FUN_1801d8c40(char *param_1,int param_2,int *param_3)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  
  *param_3 = 0;
  if (param_2 != 0) {
    pcVar3 = param_1 + param_2;
    while( true ) {
      if (pcVar3 <= param_1) {
        return 1;
      }
      cVar1 = *param_1;
      if (cVar1 == '\0') break;
      if ((byte)(cVar1 - 0x30U) < 10) {
        iVar2 = cVar1 + -0x30;
      }
      else if ((byte)(cVar1 + 0x9fU) < 0x1a) {
        iVar2 = cVar1 + -0x57;
      }
      else if ((byte)(cVar1 + 0xbfU) < 0x1a) {
        iVar2 = cVar1 + -0x37;
      }
      else {
        iVar2 = -1;
      }
      param_1 = param_1 + 1;
      *param_3 = *param_3 * 0x10 + iVar2;
    }
  }
  return 0;
}

