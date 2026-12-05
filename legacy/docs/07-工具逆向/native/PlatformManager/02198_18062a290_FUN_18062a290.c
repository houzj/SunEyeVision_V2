
int FUN_18062a290(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong in_stack_ffffffffffffffb0;
  undefined8 uVar12;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807e1ad8,&UNK_1807e1b00,0x16d1);
  }
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  if ((param_2[1] - *param_2 & 0xffffffffffffffe0U) == 0x40) {
    puStack_30 = (undefined8 *)0x0;
    puStack_28 = (undefined8 *)0x0;
    uStack_20 = 0;
    FUN_18058cf50(*param_2 + 0x20,&UNK_1807d5258,&puStack_30);
    puVar3 = puStack_28;
    puVar2 = puStack_30;
    lVar9 = (longlong)puStack_28 - (longlong)puStack_30 >> 5;
    if (lVar9 == 2) {
      puVar10 = puStack_30 + 4;
      if (0xf < (ulonglong)puStack_30[7]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      puVar11 = puStack_30;
      if (0xf < (ulonglong)puStack_30[3]) {
        puVar11 = (undefined8 *)*puStack_30;
      }
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      uVar5 = atoi(puVar10);
      uVar6 = atoi(puVar11);
      iVar7 = FUN_1805ecec0(0x180879580,uVar6,uVar5);
      puVar10 = puVar2;
      if (iVar7 == 0) {
        for (; uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20), puVar10 != puVar3
            ; puVar10 = puVar10 + 4) {
          if (0xf < (ulonglong)puVar10[3]) {
            __3_YAXPEAX_Z(*puVar10);
          }
          puVar10[3] = 0xf;
          puVar10[2] = 0;
          *(undefined1 *)puVar10 = 0;
        }
        __3_YAXPEAX_Z(puVar2);
        _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
        goto code_r0x00018062a577;
      }
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        FUN_18057a4b0(uVar8,4,&UNK_1807e1bd8,&UNK_1807e1b00,0x16e4);
      }
      for (; uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20), puVar10 != puVar3;
          puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        FUN_18057a4b0(uVar8,4,&UNK_1807e1c00,&UNK_1807e1b00,0x16dc,lVar9);
        in_stack_ffffffffffffffb0 = lVar9;
      }
      uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
      iVar7 = -0x1ffffef7;
      puVar10 = puVar2;
      if (puVar2 == (undefined8 *)0x0) goto code_r0x00018062a511;
      for (; puVar10 != puVar3; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
    }
    __3_YAXPEAX_Z(puVar2);
  }
  else {
    iVar7 = -0x1ffffef7;
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      lVar9 = param_2[1];
      lVar1 = *param_2;
      uVar8 = FUN_18057a310();
      uVar12 = CONCAT44(uVar5,2);
      FUN_18057a4b0(uVar8,4,&UNK_1807deda0,&UNK_1807e1b00,0x16d6,uVar12,lVar9 - lVar1 >> 5);
      uVar5 = (undefined4)((ulonglong)uVar12 >> 0x20);
    }
  }
code_r0x00018062a511:
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar7);
code_r0x00018062a577:
  lVar9 = -1;
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)(param_3 + lVar9) != '\0');
  *param_5 = lVar9;
  cVar4 = FUN_18057a5b0(1);
  if (cVar4 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,1,&UNK_1807e1ba8,&UNK_1807e1b00,0x16ea,CONCAT44(uVar5,iVar7));
  }
  return iVar7;
}

