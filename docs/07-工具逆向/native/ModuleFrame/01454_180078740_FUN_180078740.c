
int FUN_180078740(longlong param_1,longlong *param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  int iVar3;
  
  iVar2 = 0;
  iVar3 = iVar2;
  do {
    cVar1 = *(char *)*param_2;
    iVar2 = iVar2 * 0x10 + (int)cVar1;
    if ((byte)(cVar1 - 0x30U) < 10) {
      iVar2 = iVar2 + -0x30;
    }
    else if ((byte)(cVar1 + 0xbfU) < 6) {
      iVar2 = iVar2 + -0x37;
    }
    else if ((byte)(cVar1 + 0x9fU) < 6) {
      iVar2 = iVar2 + -0x57;
    }
    else {
      *(undefined4 *)(param_1 + 0x30) = 8;
      *(undefined8 *)(param_1 + 0x38) = param_3;
      if (*(int *)(param_1 + 0x30) != 0) {
        return 0;
      }
    }
    *param_2 = *param_2 + 1;
    iVar3 = iVar3 + 1;
  } while (iVar3 < 4);
  return iVar2;
}

