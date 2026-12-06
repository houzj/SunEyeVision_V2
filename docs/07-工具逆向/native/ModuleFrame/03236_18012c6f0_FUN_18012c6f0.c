
longlong FUN_18012c6f0(undefined8 param_1,char *param_2)

{
  bool bVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (param_2[lVar4] != '\0');
  iVar2 = (int)lVar4;
  if (iVar2 == 0) {
    return lVar4;
  }
  bVar1 = false;
  lVar4 = 0;
  if (0 < iVar2) {
    do {
      iVar3 = isdigit((int)param_2[lVar4]);
      if (iVar3 == 0) {
        if ((lVar4 != 0) || ((*param_2 - 0x2bU & 0xfd) != 0)) {
          if ((bVar1) || (param_2[lVar4] != '.')) {
            return 0;
          }
          bVar1 = true;
          goto LAB_18012c767;
        }
        lVar4 = 1;
      }
      else {
LAB_18012c767:
        lVar4 = lVar4 + 1;
      }
    } while (lVar4 < iVar2);
  }
  return 1;
}

