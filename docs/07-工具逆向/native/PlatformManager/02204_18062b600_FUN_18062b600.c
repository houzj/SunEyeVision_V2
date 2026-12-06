
int FUN_18062b600(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807e1e68,&UNK_1807e1e90,0x1794);
  }
  lVar7 = *param_2;
  if ((param_2[1] - lVar7 & 0xffffffffffffffe0U) == 0x40) {
    puVar6 = (undefined8 *)(lVar7 + 0x20);
    if (0xf < *(ulonglong *)(lVar7 + 0x38)) {
      puVar6 = (undefined8 *)*puVar6;
    }
    uVar3 = atoi(puVar6);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar4 = FUN_1805ee170(0x180879580,uVar3);
    if (iVar4 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018062b785;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e1fb0,&UNK_1807e1e90,0x179f);
    }
  }
  else {
    iVar4 = -0x1ffffef7;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar7 = param_2[1];
      lVar1 = *param_2;
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807deda0,&UNK_1807e1e90,0x1799,2,lVar7 - lVar1 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar4);
code_r0x00018062b785:
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)(param_3 + lVar7) != '\0');
  *param_5 = lVar7;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,1,&UNK_1807e1f80,&UNK_1807e1e90,0x17a5,iVar4);
  }
  return iVar4;
}

