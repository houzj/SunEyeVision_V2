
int FUN_1805fdcd0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  
  iVar3 = 0;
  iVar4 = 0;
  do {
    cVar2 = func_0x0001805d2dc0(param_2);
    iVar3 = iVar3 * 0x10 + (int)cVar2;
    if ((byte)(cVar2 - 0x30U) < 10) {
      iVar3 = iVar3 + -0x30;
    }
    else if ((byte)(cVar2 + 0xbfU) < 6) {
      iVar3 = iVar3 + -0x37;
    }
    else if ((byte)(cVar2 + 0x9fU) < 6) {
      iVar3 = iVar3 + -0x57;
    }
    else {
      *(undefined4 *)(param_1 + 0x30) = 8;
      *(undefined8 *)(param_1 + 0x38) = param_3;
      if (*(int *)(param_1 + 0x30) != 0) {
        return 0;
      }
    }
    plVar1 = (longlong *)*param_2;
    if (*plVar1 != plVar1[2]) {
      *plVar1 = *plVar1 + 1;
    }
    iVar4 = iVar4 + 1;
  } while (iVar4 < 4);
  return iVar3;
}

