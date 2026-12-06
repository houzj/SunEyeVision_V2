
int FUN_18062b940(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 *puVar7;
  
  lVar6 = *param_2;
  if ((param_2[1] - lVar6 & 0xffffffffffffffe0U) == 0x40) {
    puVar7 = (undefined8 *)(lVar6 + 0x20);
    if (0xf < *(ulonglong *)(lVar6 + 0x38)) {
      puVar7 = (undefined8 *)*puVar7;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar3 = atoi(puVar7);
    iVar4 = FUN_1805ee7a0(0x180879580,uVar3);
    if (iVar4 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018062ba8f;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e2038,&UNK_1807e2060,0x17c7);
    }
  }
  else {
    iVar4 = -0x1ffffef7;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar6 = param_2[1];
      lVar1 = *param_2;
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807deda0,&UNK_1807e2060,0x17c2,2,lVar6 - lVar1 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar4);
code_r0x00018062ba8f:
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)(param_3 + lVar6) != '\0');
  *param_5 = lVar6;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,1,&UNK_1807e2008,&UNK_1807e2060,0x17cd);
  }
  return iVar4;
}

