
/* WARNING: Removing unreachable block (ram,0x00018057ef69) */
/* WARNING: Removing unreachable block (ram,0x00018057efee) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057edd0(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined2 *puVar5;
  short *psVar6;
  undefined2 *puVar7;
  undefined8 ****ppppuVar8;
  longlong lVar9;
  longlong lVar10;
  short *psVar11;
  undefined *puVar12;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  longlong lStack_b0;
  undefined8 uStack_a8;
  undefined2 uStack_a0;
  undefined6 uStack_9e;
  longlong lStack_90;
  ulonglong uStack_88;
  undefined2 uStack_80;
  undefined6 uStack_7e;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 ***apppuStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_b8 = 0xcc1;
      FUN_18057a4b0(uVar4,4,&UNK_1807c9520,&UNK_1807c9a88);
    }
    goto code_r0x00018057f1d8;
  }
  uStack_68 = 7;
  uStack_70 = 0;
  uStack_80 = 0;
  FUN_180582c10(&uStack_80,&UNK_1807c92c0,0);
  puVar5 = (undefined2 *)FUN_18057b460();
  if (&uStack_80 != puVar5) {
    if (7 < uStack_68) {
      __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
    }
    uStack_68 = 7;
    uStack_70 = 0;
    uStack_80 = 0;
    FUN_180582320(&uStack_80,puVar5);
  }
  if (7 < uStack_48) {
    __3_YAXPEAX_Z(apppuStack_60[0]);
  }
  puVar5 = &uStack_80;
  if (7 < uStack_68) {
    puVar5 = (undefined2 *)CONCAT62(uStack_7e,uStack_80);
  }
  iVar3 = _waccess(puVar5,0);
  if (iVar3 != -1) {
    FUN_18057a7e0();
    ppppuVar8 = apppuStack_60;
    if (7 < uStack_48) {
      ppppuVar8 = (undefined8 ****)apppuStack_60[0];
    }
    iVar3 = _wremove(ppppuVar8);
    if (iVar3 == -1) {
      _errno();
    }
    if (7 < uStack_48) {
      __3_YAXPEAX_Z(apppuStack_60[0]);
    }
  }
  uStack_88 = 7;
  lStack_90 = 0;
  uStack_a0 = 0;
  FUN_180582500(&uStack_a0,&uStack_80,0,0xffffffffffffffff);
  uVar1 = uStack_88;
  lVar10 = lStack_90;
  puVar5 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
  if (lStack_90 != 0) {
    puVar7 = &uStack_a0;
    if (7 < uStack_88) {
      puVar7 = puVar5;
    }
    psVar11 = puVar7 + lStack_90 + -1;
    while( true ) {
      lVar9 = 1;
      psVar6 = (short *)&UNK_1807c92bc;
      do {
        if (*psVar6 == *psVar11) {
          puVar7 = &uStack_a0;
          if (7 < uVar1) {
            puVar7 = puVar5;
          }
          lVar9 = (longlong)psVar11 - (longlong)puVar7 >> 1;
          goto code_r0x00018057efda;
        }
        psVar6 = psVar6 + 1;
        lVar9 = lVar9 + -1;
      } while (lVar9 != 0);
      psVar6 = (short *)func_0x0001805818c0();
      if (psVar11 == psVar6) break;
      psVar11 = psVar11 + -1;
    }
  }
  lVar9 = -1;
code_r0x00018057efda:
  if (lVar9 == -1) {
    if (lVar10 != 0) {
      puVar7 = &uStack_a0;
      if (7 < uVar1) {
        puVar7 = puVar5;
      }
      psVar11 = puVar7 + lVar10 + -1;
      while( true ) {
        lVar10 = 1;
        psVar6 = (short *)&UNK_1807c92f0;
        do {
          if (*psVar6 == *psVar11) {
            puVar7 = &uStack_a0;
            if (7 < uVar1) {
              puVar7 = puVar5;
            }
            lVar9 = (longlong)psVar11 - (longlong)puVar7 >> 1;
            goto code_r0x00018057f05a;
          }
          psVar6 = psVar6 + 1;
          lVar10 = lVar10 + -1;
        } while (lVar10 != 0);
        psVar6 = (short *)func_0x0001805818c0(&uStack_a0);
        if (psVar11 == psVar6) break;
        psVar11 = psVar11 + -1;
      }
    }
    lVar9 = -1;
code_r0x00018057f05a:
    if (lVar9 != -1) goto code_r0x00018057f0a0;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_b8 = 0xce1;
      lStack_b0 = param_2;
      FUN_18057a4b0(uVar4,4,&UNK_1807c9548,&UNK_1807c9a88);
    }
  }
  else {
code_r0x00018057f0a0:
    puVar5 = (undefined2 *)FUN_1805818d0(&uStack_a0,apppuStack_60,0,lVar9 + 1);
    if (&uStack_a0 != puVar5) {
      if (7 < uStack_88) {
        __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
      }
      uStack_88 = 7;
      lStack_90 = 0;
      uStack_a0 = 0;
      FUN_180582320(&uStack_a0,puVar5);
    }
    if (7 < uStack_48) {
      __3_YAXPEAX_Z(apppuStack_60[0]);
    }
    puVar5 = &uStack_a0;
    if (7 < uStack_88) {
      puVar5 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
    }
    iVar3 = _waccess(puVar5,0);
    if ((iVar3 == -1) && (cVar2 = FUN_18057cdb0(param_1,&uStack_a0), cVar2 == '\0')) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_b8 = 0xcea;
        puVar12 = &UNK_1807c9578;
code_r0x00018057f18b:
        FUN_18057a4b0(uVar4,4,puVar12,&UNK_1807c9a88);
      }
    }
    else {
      puVar5 = &uStack_80;
      if (7 < uStack_68) {
        puVar5 = (undefined2 *)CONCAT62(uStack_7e,uStack_80);
      }
      lVar10 = func_0x0001807392b0(puVar5,0);
      if ((lVar10 == 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
        uVar4 = FUN_18057a310();
        uStack_b8 = 0xcf2;
        puVar12 = &UNK_1807c9aa8;
        goto code_r0x00018057f18b;
      }
    }
  }
  if (7 < uStack_88) {
    __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
  }
  uStack_88 = 7;
  lStack_90 = 0;
  uStack_a0 = 0;
  if (7 < uStack_68) {
    __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
  }
code_r0x00018057f1d8:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

