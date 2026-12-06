
char * FUN_180104050(longlong param_1,byte *param_2,undefined8 param_3,int *param_4)

{
  int iVar1;
  undefined8 uVar2;
  char *pcVar3;
  
  while (((uint)(int)(char)*param_2 >> 7 & 1) == 0) {
    iVar1 = isspace((uint)*param_2);
    if (iVar1 == 0) break;
    if ((param_4 != (int *)0x0) && (*param_2 == 10)) {
      *param_4 = *param_4 + 1;
    }
    param_2 = param_2 + 1;
  }
  if (*param_2 == 0x2f) {
    *(undefined4 *)(param_1 + 0x68) = 2;
    param_2 = param_2 + 1;
  }
  uVar2 = FUN_180102110(param_1 + 0x18,param_2);
  if (*(longlong *)(param_1 + 0x20) == *(longlong *)(param_1 + 0x28)) {
    pcVar3 = (char *)0x0;
  }
  else {
    pcVar3 = (char *)FUN_180103da0(param_1,uVar2,param_4);
    if (((pcVar3 != (char *)0x0) && (*pcVar3 != '\0')) && (*(int *)(param_1 + 0x68) == 0)) {
      pcVar3 = (char *)FUN_180102c80(param_1,pcVar3,param_3,param_4);
    }
  }
  return pcVar3;
}

