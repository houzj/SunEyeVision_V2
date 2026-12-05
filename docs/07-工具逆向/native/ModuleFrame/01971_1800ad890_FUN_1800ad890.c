
undefined8 FUN_1800ad890(longlong param_1,char *param_2,char *param_3,int param_4)

{
  int iVar1;
  
  if (((param_2 == (char *)0x0) || (param_3 == (char *)0x0)) || (param_4 < 1)) {
    return 0xe0000001;
  }
  iVar1 = _stricmp(param_2,"LoopTimeGap");
  if (iVar1 == 0) {
    iVar1 = atoi(param_3);
    *(int *)(param_1 + 0x168) = iVar1;
    return 0;
  }
  iVar1 = _stricmp(param_2,"DataType");
  if (iVar1 == 0) {
    iVar1 = atoi(param_3);
    *(int *)(param_1 + 0x1b0) = iVar1;
    return 0;
  }
  iVar1 = _stricmp(param_2,"CmpType");
  if (iVar1 == 0) {
    iVar1 = atoi(param_3);
    *(int *)(param_1 + 0x1b4) = iVar1;
    return 0;
  }
  iVar1 = _stricmp(param_2,"EnableBreak");
  if (iVar1 == 0) {
    iVar1 = _stricmp(param_3,"true");
    *(bool *)(param_1 + 0x1b8) = iVar1 == 0;
    return 0;
  }
  return 0xe000030d;
}

