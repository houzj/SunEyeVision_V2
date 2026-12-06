
int FUN_18061e0a0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined *puVar8;
  longlong *plVar9;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar11;
  undefined8 uVar10;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar12;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uVar10 = CONCAT44(uVar11,0xebe);
    FUN_18057a4b0(uVar3,2,&UNK_1807dfbb8,&UNK_1807dfb00,uVar10);
    uVar11 = (undefined4)((ulonglong)uVar10 >> 0x20);
  }
  lVar4 = *param_2;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0xa0) {
    plVar6 = (longlong *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      plVar6 = (longlong *)*plVar6;
    }
    plVar9 = (longlong *)(lVar4 + 0x40);
    if (0xf < *(ulonglong *)(lVar4 + 0x58)) {
      plVar9 = (longlong *)*plVar9;
    }
    plVar5 = (longlong *)(lVar4 + 0x60);
    if (0xf < *(ulonglong *)(lVar4 + 0x78)) {
      plVar5 = (longlong *)*plVar5;
    }
    plVar7 = (longlong *)(lVar4 + 0x80);
    if (0xf < *(ulonglong *)(lVar4 + 0x98)) {
      plVar7 = (longlong *)*plVar7;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar2 = FUN_1805d74f0(0x180879580,plVar6,plVar9,plVar5,plVar7);
    uVar11 = (undefined4)((ulonglong)plVar7 >> 0x20);
    if (iVar2 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018061e24a;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uVar10 = CONCAT44(uVar11,0xecc);
      puVar8 = &UNK_1807dfb78;
      goto code_r0x00018061e209;
    }
  }
  else {
    iVar2 = -0x1ffffef7;
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      plVar5 = (longlong *)(param_2[1] - *param_2 >> 5);
      uVar3 = FUN_18057a310();
      plVar6 = (longlong *)CONCAT44(uVar12,5);
      uVar10 = CONCAT44(uVar11,0xec3);
      puVar8 = &UNK_1807deda0;
code_r0x00018061e209:
      FUN_18057a4b0(uVar3,4,puVar8,&UNK_1807dfb00,uVar10,plVar6,plVar5);
      uVar11 = (undefined4)((ulonglong)uVar10 >> 0x20);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar2);
code_r0x00018061e24a:
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (*(char *)(param_3 + lVar4) != '\0');
  *param_5 = lVar4;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dfb50,&UNK_1807dfb00,CONCAT44(uVar11,0xed1));
  }
  return iVar2;
}

