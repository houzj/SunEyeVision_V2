
undefined8 FUN_1801d8790(char *param_1,ulonglong param_2,ulonglong *param_3)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    param_1 = *(char **)param_1;
  }
  iVar5 = 10;
  if (*param_1 == '0') {
    if ((param_1[1] + 0xa8U & 0xdf) == 0) {
      iVar5 = 0x10;
      param_1 = param_1 + 2;
    }
    else {
      iVar5 = 8;
    }
  }
  cVar1 = *param_1;
  uVar4 = 0;
  while( true ) {
    if (cVar1 == '\0') {
      *param_3 = uVar4;
      return 1;
    }
    if ((byte)(cVar1 - 0x30U) < 10) {
      iVar2 = cVar1 + -0x30;
    }
    else if ((byte)(cVar1 + 0x9fU) < 0x1a) {
      iVar2 = cVar1 + -0x57;
    }
    else {
      if (0x19 < (byte)(cVar1 + 0xbfU)) {
        return 0;
      }
      iVar2 = cVar1 + -0x37;
    }
    if ((((iVar2 < 0) || (iVar5 <= iVar2)) || (uVar3 = (ulonglong)iVar2, param_2 < uVar3)) ||
       ((param_2 - uVar3) / (ulonglong)(longlong)iVar5 < uVar4)) break;
    param_1 = param_1 + 1;
    uVar4 = uVar4 * (longlong)iVar5 + uVar3;
    cVar1 = *param_1;
  }
  return 0;
}

