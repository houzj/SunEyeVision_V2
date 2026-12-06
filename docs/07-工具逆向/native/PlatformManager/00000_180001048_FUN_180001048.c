
uint FUN_180001048(char *param_1,char *param_2)

{
  char cVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  
  if (param_1 == (char *)0x0) {
    uVar2 = (uint)(param_2 != (char *)0x0);
  }
  else if (param_2 == (char *)0x0) {
    uVar2 = 1;
  }
  else {
    cVar1 = *param_1;
    while( true ) {
      iVar3 = func_0x0001807460b8((int)cVar1);
      iVar4 = func_0x0001807460b8((int)*param_2);
      if (iVar3 != iVar4) break;
      if (*param_1 == '\0') {
        return 0;
      }
      param_1 = param_1 + 1;
      param_2 = param_2 + 1;
      cVar1 = *param_1;
    }
    iVar3 = func_0x0001807460b8(*param_1);
    iVar4 = func_0x0001807460b8(*param_2);
    uVar2 = iVar3 - iVar4;
  }
  return uVar2;
}

