
undefined8 FUN_18003bb10(longlong param_1,char *param_2,char *param_3,int param_4)

{
  int iVar1;
  
  if (((param_2 != (char *)0x0) && (param_3 != (char *)0x0)) && (0 < param_4)) {
    iVar1 = _stricmp(param_2,"OutputForEnd");
    if (iVar1 == 0) {
      iVar1 = atoi(param_3);
      *(int *)(param_1 + 0x10) = iVar1;
      return 0;
    }
    return 0xe000030d;
  }
  return 0xe0000001;
}

