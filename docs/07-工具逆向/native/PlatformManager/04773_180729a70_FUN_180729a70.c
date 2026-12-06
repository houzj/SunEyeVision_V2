
char * FUN_180729a70(char *param_1,int *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  char *pcVar4;
  char *pcVar5;
  uint uVar6;
  ulonglong uVar7;
  
  uVar7 = 0;
  if (*param_1 == 'u') {
    uVar3 = 4;
  }
  else {
    uVar3 = uVar7;
    if (*param_1 == 'U') {
      uVar3 = 8;
    }
  }
  iVar2 = (int)uVar3;
  cVar1 = func_0x00018072a870(param_1 + 1,uVar3,param_2,param_4,0);
  uVar6 = (uint)uVar7;
  if (cVar1 != '\0') {
    pcVar5 = param_1 + 1 + iVar2;
    if (((*param_2 - 0xd800U < 0x400) && (*pcVar5 == '\\')) && (pcVar5[1] == 'u')) {
      for (pcVar4 = pcVar5 + 2; pcVar4 < pcVar5 + 6; pcVar4 = pcVar4 + 1) {
        cVar1 = *pcVar4;
        if (cVar1 == '\0') {
          return pcVar5;
        }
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
        uVar6 = (int)uVar7 * 0x10 + iVar2;
        uVar7 = (ulonglong)uVar6;
      }
      if (uVar6 - 0xdc00 < 0x400) {
        pcVar5 = pcVar5 + 6;
        *param_2 = ((*param_2 + -0xd800) * 0x400 | uVar6 - 0xdc00) + 0x10000;
      }
    }
    return pcVar5;
  }
  return param_1;
}

