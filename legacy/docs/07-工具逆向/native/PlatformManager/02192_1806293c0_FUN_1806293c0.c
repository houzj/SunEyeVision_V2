
int FUN_1806293c0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807e1740,&UNK_1807e1760,0x163c);
  }
  lVar7 = *param_2;
  if ((param_2[1] - lVar7 & 0xffffffffffffffe0U) == 0x60) {
    plVar8 = (longlong *)(lVar7 + 0x40);
    if (0xf < *(ulonglong *)(lVar7 + 0x58)) {
      plVar8 = (longlong *)*plVar8;
    }
    puVar9 = (undefined8 *)(lVar7 + 0x20);
    if (0xf < *(ulonglong *)(lVar7 + 0x38)) {
      puVar9 = (undefined8 *)*puVar9;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar3 = atoi(plVar8);
    uVar4 = atoi(puVar9);
    iVar5 = FUN_1805eb4f0(0x180879580,uVar4,uVar3);
    if (iVar5 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018062952b;
    }
  }
  else {
    iVar5 = -0x1ffffef7;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar7 = param_2[1];
      lVar1 = *param_2;
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807deda0,&UNK_1807e1760,0x1641,3,lVar7 - lVar1 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar5);
code_r0x00018062952b:
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)(param_3 + lVar7) != '\0');
  *param_5 = lVar7;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807e1718,&UNK_1807e1760,0x1645,iVar5);
  }
  return iVar5;
}

