
longlong FUN_1801025c0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  int iVar4;
  int iVar5;
  longlong lVar6;
  
  if (*(char *)(param_1 + 2) == '\0') {
    return param_1 + 1;
  }
  iVar5 = 0;
  iVar4 = 1;
  if (*(char *)(param_1 + 2) == 'x') {
    if ((*(char *)(param_1 + 3) != '\0') &&
       (pcVar3 = strchr((char *)(param_1 + 3),0x3b), pcVar3 != (char *)0x0)) {
      lVar6 = (longlong)pcVar3 - param_1;
      cVar1 = pcVar3[-1];
      while (cVar1 != 'x') {
        if ((byte)(cVar1 - 0x30U) < 10) {
          iVar2 = cVar1 + -0x30;
        }
        else if ((byte)(cVar1 + 0x9fU) < 6) {
          iVar2 = cVar1 + -0x57;
        }
        else {
          if (5 < (byte)(cVar1 + 0xbfU)) {
            return 0;
          }
          iVar2 = cVar1 + -0x37;
        }
        iVar5 = iVar5 + iVar2 * iVar4;
        iVar4 = iVar4 << 4;
        cVar1 = pcVar3[-2];
        pcVar3 = pcVar3 + -1;
      }
LAB_180102678:
      FUN_1801024b0(iVar5,param_2,param_3);
      return param_1 + 1 + lVar6;
    }
  }
  else if ((*(char *)(param_1 + 2) != '\0') &&
          (pcVar3 = strchr((char *)(param_1 + 2),0x3b), pcVar3 != (char *)0x0)) {
    lVar6 = (longlong)pcVar3 - param_1;
    cVar1 = pcVar3[-1];
    while (cVar1 != '#') {
      if (9 < (byte)(cVar1 - 0x30U)) {
        return 0;
      }
      iVar2 = (cVar1 + -0x30) * iVar4;
      iVar4 = iVar4 * 10;
      iVar5 = iVar5 + iVar2;
      cVar1 = pcVar3[-2];
      pcVar3 = pcVar3 + -1;
    }
    goto LAB_180102678;
  }
  return 0;
}

