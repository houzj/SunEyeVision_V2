
undefined8 FUN_180014b24(longlong param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  char *pcVar2;
  undefined8 uVar3;
  
  pcVar2 = (char *)func_0x000180014748(*(undefined8 *)(param_1 + 0x58));
  iVar1 = func_0x000180014700(*(undefined8 *)(param_1 + 0x58));
  iVar1 = iVar1 + -1;
  if ((*pcVar2 == '\0') && (iVar1 <= *param_3)) {
    FUN_1800182c0(param_2,pcVar2 + 1,(longlong)iVar1);
    *param_3 = iVar1;
    uVar3 = 0;
  }
  else {
    uVar3 = 0xffffffff;
  }
  return uVar3;
}

