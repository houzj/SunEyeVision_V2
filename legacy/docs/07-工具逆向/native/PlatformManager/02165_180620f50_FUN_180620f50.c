
int FUN_180620f50(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,1,&UNK_1807e0370,&UNK_1807e03a0,0x10e1);
  }
  lVar5 = *param_2;
  if ((param_2[1] - lVar5 & 0xffffffffffffffe0U) == 0x60) {
    plVar6 = (longlong *)(lVar5 + 0x20);
    if (0xf < *(ulonglong *)(lVar5 + 0x38)) {
      plVar6 = (longlong *)*plVar6;
    }
    puVar7 = (undefined8 *)(lVar5 + 0x40);
    if (0xf < *(ulonglong *)(lVar5 + 0x58)) {
      puVar7 = (undefined8 *)*puVar7;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar3 = FUN_1805d92b0(0x180879580,plVar6,puVar7);
    if (iVar3 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x0001806210a5;
    }
  }
  else {
    iVar3 = -0x1ffffef7;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar5 = param_2[1];
      lVar1 = *param_2;
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807deda0,&UNK_1807e03a0,0x10e6,3,lVar5 - lVar1 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar3);
code_r0x0001806210a5:
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)(param_3 + lVar5) != '\0');
  *param_5 = lVar5;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,1,&UNK_1807e0340,&UNK_1807e03a0,0x10f3);
  }
  return iVar3;
}

