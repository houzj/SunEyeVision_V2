
int FUN_180629860(ulonglong param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  ulonglong uStackX_8;
  
  uStackX_8 = param_1;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807e1880,&UNK_1807e18b0,0x166a);
  }
  uStackX_8 = uStackX_8 & 0xffffffff00000000;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar2 = FUN_1805eb700(0x180879580,&uStackX_8);
  if (iVar2 == 0) {
    _snprintf(param_2,param_3 + -1,&UNK_1807e1990,&UNK_1807d7774,(undefined4)uStackX_8);
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807e1850,&UNK_1807e18b0,0x1672,iVar2);
    }
    _snprintf(param_2,param_3 + -1,&UNK_1807d7c04,iVar2);
  }
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)(param_2 + lVar4) != '\0');
  *param_4 = lVar4;
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,1,&UNK_1807e1960,&UNK_1807e18b0,0x167e,iVar2);
  }
  return iVar2;
}

