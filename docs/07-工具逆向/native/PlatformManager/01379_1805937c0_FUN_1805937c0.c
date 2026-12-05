
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805937c0(undefined8 param_1,int param_2,short *param_3)

{
  short sVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  short *psVar7;
  short ****ppppsVar8;
  undefined2 *puVar9;
  undefined1 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  short *psStack_a0;
  undefined8 *puStack_98;
  undefined4 uStack_90;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined1 uStack_7f;
  undefined6 uStack_7e;
  undefined8 uStack_70;
  ulonglong uStack_68;
  short ***apppsStack_60 [3];
  ulonglong uStack_48;
  undefined2 uStack_40;
  undefined6 uStack_3e;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_a8 = 0x20e;
    FUN_18057a4b0(uVar5,2,&UNK_1807cbab0,&UNK_1807cbbc8);
  }
  if (*(longlong *)(param_3 + 8) == 0) goto code_r0x000180593ca7;
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      psVar7 = param_3;
      if (7 < *(ulonglong *)(param_3 + 0xc)) {
        psVar7 = *(short **)param_3;
      }
      psStack_a0 = (short *)FUN_1806ab720(&uStack_80,psVar7);
      if (0xf < *(ulonglong *)(psStack_a0 + 0xc)) {
        psStack_a0 = *(short **)psStack_a0;
      }
      uVar5 = FUN_18057a310();
      uStack_a8 = 0x216;
      FUN_18057a4b0(uVar5,1,&UNK_1807cbbb0,&UNK_1807cbbc8);
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80)));
      }
    }
    if (7 < *(ulonglong *)(param_3 + 0xc)) {
      param_3 = *(short **)param_3;
    }
    FUN_18058da20(param_3);
  }
  else {
    uVar5 = FUN_18058fe50(param_3,&UNK_1807cba98);
    FUN_1805818d0(param_3,apppsStack_60,0,uVar5);
    ppppsVar8 = apppsStack_60;
    if (7 < uStack_48) {
      ppppsVar8 = (short ****)apppsStack_60[0];
    }
    FUN_18058da20(ppppsVar8);
    cVar2 = FUN_18057a5b0(1);
    if (cVar2 != '\0') {
      ppppsVar8 = apppsStack_60;
      if (7 < uStack_48) {
        ppppsVar8 = (short ****)apppsStack_60[0];
      }
      psStack_a0 = (short *)FUN_1806ab720(&uStack_80,ppppsVar8);
      if (0xf < *(ulonglong *)(psStack_a0 + 0xc)) {
        psStack_a0 = *(short **)psStack_a0;
      }
      uVar5 = FUN_18057a310();
      uStack_a8 = 0x220;
      FUN_18057a4b0(uVar5,1,&UNK_1807cbc28,&UNK_1807cbbc8);
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80)));
      }
    }
    ppppsVar8 = apppsStack_60;
    if (7 < uStack_48) {
      ppppsVar8 = (short ****)apppsStack_60[0];
    }
    uStack_68 = 7;
    uStack_70 = 0;
    uStack_80 = 0;
    uStack_7f = 0;
    lVar11 = -1;
    lVar12 = 0;
    if (*(short *)ppppsVar8 != 0) {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (*(short *)((longlong)ppppsVar8 + lVar12 * 2) != 0);
    }
    FUN_180582c10(&uStack_80,ppppsVar8,lVar12);
    psVar7 = param_3;
    if (7 < *(ulonglong *)(param_3 + 0xc)) {
      psVar7 = *(short **)param_3;
    }
    uStack_28 = 7;
    uStack_30 = 0;
    uStack_40 = 0;
    sVar1 = *psVar7;
    lVar12 = 0;
    while (sVar1 != 0) {
      lVar11 = lVar11 + 1;
      lVar12 = lVar11;
      sVar1 = psVar7[lVar11];
    }
    FUN_180582c10(&uStack_40,psVar7,lVar12);
    puVar10 = &uStack_80;
    if (7 < uStack_68) {
      puVar10 = (undefined1 *)CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80));
    }
    puVar9 = &uStack_40;
    if (7 < uStack_28) {
      puVar9 = (undefined2 *)CONCAT62(uStack_3e,uStack_40);
    }
    iVar3 = _wrename(puVar9,puVar10);
    if (7 < uStack_28) {
      __3_YAXPEAX_Z(CONCAT62(uStack_3e,uStack_40));
    }
    uStack_28 = 7;
    uStack_30 = 0;
    uStack_40 = 0;
    if (7 < uStack_68) {
      __3_YAXPEAX_Z(CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80)));
    }
    if (iVar3 != 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        ppppsVar8 = apppsStack_60;
        if (7 < uStack_48) {
          ppppsVar8 = (short ****)apppsStack_60[0];
        }
        puVar6 = (undefined8 *)FUN_1806ab720(&uStack_40,ppppsVar8);
        psVar7 = param_3;
        if (7 < *(ulonglong *)(param_3 + 0xc)) {
          psVar7 = *(short **)param_3;
        }
        psVar7 = (short *)FUN_1806ab720(&uStack_80,psVar7);
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        if (0xf < *(ulonglong *)(psVar7 + 0xc)) {
          psVar7 = *(short **)psVar7;
        }
        uVar4 = GetLastError();
        uVar5 = FUN_18057a310();
        uStack_a8 = 0x225;
        psStack_a0 = psVar7;
        puStack_98 = puVar6;
        uStack_90 = uVar4;
        FUN_18057a4b0(uVar5,4,&UNK_1807cbbf0,&UNK_1807cbbc8);
        if (0xf < uStack_68) {
          __3_YAXPEAX_Z(CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80)));
        }
        uStack_68 = 0xf;
        uStack_70 = 0;
        uStack_80 = 0;
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(CONCAT62(uStack_3e,uStack_40));
        }
      }
      ppppsVar8 = apppsStack_60;
      if (7 < uStack_48) {
        ppppsVar8 = (short ****)apppsStack_60[0];
      }
      psVar7 = param_3;
      if (7 < *(ulonglong *)(param_3 + 0xc)) {
        psVar7 = *(short **)param_3;
      }
      cVar2 = FUN_18058e730(psVar7,ppppsVar8);
      if (cVar2 == '\0') {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          ppppsVar8 = apppsStack_60;
          if (7 < uStack_48) {
            ppppsVar8 = (short ****)apppsStack_60[0];
          }
          puVar6 = (undefined8 *)FUN_1806ab720(&uStack_80,ppppsVar8);
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          if (7 < *(ulonglong *)(param_3 + 0xc)) {
            param_3 = *(short **)param_3;
          }
          uVar4 = GetLastError();
          uVar5 = FUN_18057a310();
          uStack_a8 = 0x22b;
          psStack_a0 = param_3;
          puStack_98 = puVar6;
          uStack_90 = uVar4;
          FUN_18057a4b0(uVar5,4,&UNK_1807cbc68,&UNK_1807cbbc8);
code_r0x000180593c4e:
          if (0xf < uStack_68) {
            __3_YAXPEAX_Z(CONCAT62(uStack_7e,CONCAT11(uStack_7f,uStack_80)));
          }
        }
      }
      else {
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          ppppsVar8 = apppsStack_60;
          if (7 < uStack_48) {
            ppppsVar8 = (short ****)apppsStack_60[0];
          }
          puVar6 = (undefined8 *)FUN_1806ab720(&uStack_80,ppppsVar8);
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          if (7 < *(ulonglong *)(param_3 + 0xc)) {
            param_3 = *(short **)param_3;
          }
          uVar5 = FUN_18057a310();
          uStack_a8 = 0x22f;
          psStack_a0 = param_3;
          puStack_98 = puVar6;
          FUN_18057a4b0(uVar5,2,&UNK_1807cbb88,&UNK_1807cbbc8);
          goto code_r0x000180593c4e;
        }
      }
    }
    if (7 < uStack_48) {
      __3_YAXPEAX_Z(apppsStack_60[0]);
    }
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_a8 = 0x239;
    FUN_18057a4b0(uVar5,2,&UNK_1807cbb78,&UNK_1807cbbc8);
  }
code_r0x000180593ca7:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_c8);
  return;
}

