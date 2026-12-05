
longlong FUN_18012d410(undefined8 param_1,char *param_2)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  
  lVar3 = -1;
  do {
    lVar3 = lVar3 + 1;
  } while (param_2[lVar3] != '\0');
  iVar1 = (int)lVar3;
  if (iVar1 != 0) {
    lVar3 = 0;
    if (0 < iVar1) {
      do {
        iVar2 = isdigit((int)param_2[lVar3]);
        if (iVar2 == 0) {
          if ((lVar3 != 0) || ((*param_2 - 0x2bU & 0xfd) != 0)) {
            return 0;
          }
          lVar3 = 1;
        }
        else {
          lVar3 = lVar3 + 1;
        }
      } while (lVar3 < iVar1);
    }
    return 1;
  }
  return lVar3;
}

