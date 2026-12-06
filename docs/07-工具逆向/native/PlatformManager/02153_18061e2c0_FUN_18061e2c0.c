
int FUN_18061e2c0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined *puVar7;
  longlong *plVar8;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar10;
  undefined8 uVar9;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar11;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uVar9 = CONCAT44(uVar10,0xedd);
    FUN_18057a4b0(uVar3,2,&UNK_1807dfc40,&UNK_1807dfb28,uVar9);
    uVar10 = (undefined4)((ulonglong)uVar9 >> 0x20);
  }
  lVar4 = *param_2;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0xa0) {
    plVar8 = (longlong *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      plVar8 = (longlong *)*plVar8;
    }
    plVar5 = (longlong *)(lVar4 + 0x60);
    if (0xf < *(ulonglong *)(lVar4 + 0x78)) {
      plVar5 = (longlong *)*plVar5;
    }
    plVar6 = (longlong *)(lVar4 + 0x80);
    if (0xf < *(ulonglong *)(lVar4 + 0x98)) {
      plVar6 = (longlong *)*plVar6;
    }
    uVar10 = (undefined4)((ulonglong)plVar6 >> 0x20);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar2 = FUN_1805d78e0(0x180879580);
    if (iVar2 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018061e464;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uVar9 = CONCAT44(uVar10,0xeea);
      puVar7 = &UNK_1807dfc08;
      goto code_r0x00018061e423;
    }
  }
  else {
    iVar2 = -0x1ffffef7;
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      plVar5 = (longlong *)(param_2[1] - *param_2 >> 5);
      uVar3 = FUN_18057a310();
      plVar8 = (longlong *)CONCAT44(uVar11,5);
      uVar9 = CONCAT44(uVar10,0xee1);
      puVar7 = &UNK_1807deda0;
code_r0x00018061e423:
      FUN_18057a4b0(uVar3,4,puVar7,&UNK_1807dfb28,uVar9,plVar8,plVar5);
      uVar10 = (undefined4)((ulonglong)uVar9 >> 0x20);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar2);
code_r0x00018061e464:
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)(param_3 + lVar4) != '\0');
  *param_5 = lVar4;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dfbe0,&UNK_1807dfb28,CONCAT44(uVar10,0xeef));
  }
  return iVar2;
}

