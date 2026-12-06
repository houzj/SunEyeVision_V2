
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180593130(undefined8 param_1,undefined8 *param_2,short *param_3)

{
  char cVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  short *psVar6;
  undefined8 *puVar7;
  undefined2 *puVar8;
  undefined2 *puVar9;
  short ****ppppsVar10;
  longlong lVar11;
  ulonglong uVar12;
  undefined1 auStack_138 [32];
  undefined4 uStack_118;
  undefined8 *puStack_110;
  undefined8 *puStack_108;
  ulonglong uStack_100;
  int iStack_f8;
  undefined8 uStack_e8;
  short sStack_e0;
  undefined6 uStack_de;
  ulonglong uStack_d0;
  ulonglong uStack_c8;
  undefined2 uStack_c0;
  undefined6 uStack_be;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  short ***apppsStack_a0 [3];
  ulonglong uStack_88;
  undefined2 uStack_80;
  undefined6 uStack_7e;
  undefined8 uStack_70;
  ulonglong uStack_68;
  short sStack_60;
  undefined6 uStack_5e;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_118 = 0x1b2;
    FUN_18057a4b0(uVar4,1,&UNK_1807cbab0,&UNK_1807cba50);
  }
  puVar7 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar7 = (undefined8 *)*param_2;
  }
  FUN_1806ab460(apppsStack_a0,puVar7);
  uStack_48 = 7;
  lVar5 = 0;
  uStack_50 = 0;
  sStack_60 = 0;
  ppppsVar10 = apppsStack_a0;
  if (7 < uStack_88) {
    ppppsVar10 = (short ****)apppsStack_a0[0];
  }
  FUN_18058d1f0(&uStack_c0,ppppsVar10);
  puVar8 = &uStack_c0;
  if (7 < uStack_a8) {
    puVar8 = (undefined2 *)CONCAT62(uStack_be,uStack_c0);
  }
  iVar2 = _waccess(puVar8,0);
  uVar12 = 7;
  if (iVar2 == -1) {
    if (7 < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
    }
    if (param_3 != &sStack_60) {
      FUN_180582500(param_3,&sStack_60,0,0xffffffffffffffff);
      uVar12 = uStack_48;
    }
  }
  else {
    if (7 < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
    }
    iVar2 = 0;
    FUN_180583420(&sStack_e0,apppsStack_a0);
    psVar6 = &sStack_e0;
    if (7 < uStack_c8) {
      psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
    }
    FUN_18058d1f0(&uStack_c0,psVar6);
    puVar8 = &uStack_c0;
    if (7 < uStack_a8) {
      puVar8 = (undefined2 *)CONCAT62(uStack_be,uStack_c0);
    }
    iVar3 = _waccess(puVar8,0);
    if (iVar3 == -1) {
      if (7 < uStack_a8) {
        __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
      }
    }
    else {
      if (7 < uStack_a8) {
        __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
      }
      psVar6 = &sStack_e0;
      if (7 < uStack_c8) {
        psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
      }
      FUN_18058da20(psVar6);
    }
    psVar6 = &sStack_e0;
    if (7 < uStack_c8) {
      psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
    }
    uStack_a8 = 7;
    uStack_b0 = 0;
    uStack_c0 = 0;
    if (*psVar6 != 0) {
      lVar11 = -1;
      do {
        lVar11 = lVar11 + 1;
      } while (psVar6[lVar11] != 0);
    }
    FUN_180582c10(&uStack_c0);
    ppppsVar10 = apppsStack_a0;
    if (7 < uStack_88) {
      ppppsVar10 = (short ****)apppsStack_a0[0];
    }
    uStack_68 = 7;
    uStack_70 = 0;
    uStack_80 = 0;
    if (*(short *)ppppsVar10 != 0) {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (*(short *)((longlong)ppppsVar10 + lVar5 * 2) != 0);
    }
    FUN_180582c10(&uStack_80,ppppsVar10,lVar5);
    puVar8 = &uStack_c0;
    if (7 < uStack_a8) {
      puVar8 = (undefined2 *)CONCAT62(uStack_be,uStack_c0);
    }
    puVar9 = &uStack_80;
    if (7 < uStack_68) {
      puVar9 = (undefined2 *)CONCAT62(uStack_7e,uStack_80);
    }
    iVar3 = _wrename(puVar9,puVar8);
    if (7 < uStack_68) {
      __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
    }
    uStack_68 = 7;
    uStack_70 = 0;
    uStack_80 = 0;
    if (7 < uStack_a8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
    }
    if (iVar3 != 0) {
      iVar2 = GetLastError();
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        psVar6 = &sStack_e0;
        if (7 < uStack_c8) {
          psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
        }
        puStack_108 = (undefined8 *)FUN_1806ab720(&uStack_c0,psVar6);
        uStack_100 = uStack_d0;
        if (0xf < (ulonglong)puStack_108[3]) {
          puStack_108 = (undefined8 *)*puStack_108;
        }
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        uVar4 = FUN_18057a310();
        uStack_118 = 0x1c7;
        puStack_110 = puVar7;
        iStack_f8 = iVar2;
        FUN_18057a4b0(uVar4,4,&UNK_1807cbae0,&UNK_1807cba50);
        if (0xf < uStack_a8) {
          __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
        }
      }
      if ((iVar2 == 3) && (0x104 < uStack_d0)) {
        lVar5 = FUN_18058fe50(apppsStack_a0,&UNK_1807c9348);
        if (lVar5 == -1) {
          cVar1 = FUN_18057a5b0(3);
          if (cVar1 != '\0') {
            uVar4 = FUN_18057a310();
            uStack_118 = 0x1d4;
            FUN_18057a4b0(uVar4,3,&UNK_1807cbb50,&UNK_1807cba50);
          }
        }
        else {
          psVar6 = (short *)FUN_1805818d0(apppsStack_a0,&uStack_c0,0,lVar5);
          if (&sStack_e0 != psVar6) {
            if (7 < uStack_c8) {
              __3_YAXPEAX_Z(CONCAT62(uStack_de,sStack_e0));
            }
            uStack_c8 = 7;
            uStack_d0 = 0;
            sStack_e0 = 0;
            FUN_180582320(&sStack_e0,psVar6);
          }
          if (7 < uStack_a8) {
            __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
          }
          cVar1 = FUN_18057a5b0(2);
          if (cVar1 != '\0') {
            psVar6 = &sStack_e0;
            if (7 < uStack_c8) {
              psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
            }
            puVar7 = (undefined8 *)FUN_1806ab720(&uStack_c0,psVar6);
            if (0xf < (ulonglong)puVar7[3]) {
              puVar7 = (undefined8 *)*puVar7;
            }
            uVar4 = FUN_18057a310();
            uStack_118 = 0x1d0;
            puStack_110 = puVar7;
            FUN_18057a4b0(uVar4,2,&UNK_1807cbac0,&UNK_1807cba50);
            if (0xf < uStack_a8) {
              __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
            }
          }
        }
      }
      psVar6 = &sStack_e0;
      if (7 < uStack_c8) {
        psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
      }
      ppppsVar10 = apppsStack_a0;
      if (7 < uStack_88) {
        ppppsVar10 = (short ****)apppsStack_a0[0];
      }
      cVar1 = FUN_18058e730(ppppsVar10,psVar6);
      if (cVar1 == '\0') {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_118 = 0x1e0;
          FUN_18057a4b0(uVar4,4,&UNK_1807cbb28,&UNK_1807cba50);
        }
        cVar1 = FUN_18058fa00(iVar2);
        if (cVar1 == '\0') {
          if (iVar2 == 0x20) {
            cVar1 = FUN_18057a5b0(2);
            if (cVar1 != '\0') {
              uVar4 = FUN_18057a310();
              puStack_110 = (undefined8 *)CONCAT44(puStack_110._4_4_,0x20);
              uStack_118 = 0x7b9;
              FUN_18057a4b0(uVar4,2,&UNK_1807cae40,&UNK_1807cae20);
            }
            iVar2 = -0x1ffffdf6;
          }
          else {
            iVar2 = -0x1ffffdf2;
          }
        }
        else {
          iVar2 = -0x1ffffdf4;
        }
      }
      else {
        cVar1 = FUN_18057a5b0(2);
        if (cVar1 != '\0') {
          psVar6 = &sStack_e0;
          if (7 < uStack_c8) {
            psVar6 = (short *)CONCAT62(uStack_de,sStack_e0);
          }
          puVar7 = (undefined8 *)FUN_1806ab720(&uStack_c0,psVar6);
          if (0xf < (ulonglong)puVar7[3]) {
            puVar7 = (undefined8 *)*puVar7;
          }
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          uVar4 = FUN_18057a310();
          uStack_118 = 499;
          puStack_110 = param_2;
          puStack_108 = puVar7;
          FUN_18057a4b0(uVar4,2,&UNK_1807cbb88,&UNK_1807cba50);
          if (0xf < uStack_a8) {
            __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
          }
        }
        iVar2 = 0;
      }
    }
    cVar1 = FUN_18057a5b0(1);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_118 = 0x202;
      FUN_18057a4b0(uVar4,1,&UNK_1807cbb78,&UNK_1807cba50);
    }
    if ((iVar2 == 0) && (param_3 != &sStack_e0)) {
      FUN_180582500(param_3,&sStack_e0,0,0xffffffffffffffff);
    }
    if (7 < uStack_c8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_de,sStack_e0));
    }
    uStack_c8 = 7;
    uStack_d0 = 0;
    sStack_e0 = 0;
  }
  if (7 < uVar12) {
    __3_YAXPEAX_Z(CONCAT62(uStack_5e,sStack_60));
  }
  if (7 < uStack_88) {
    __3_YAXPEAX_Z(apppsStack_a0[0]);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_138);
  return;
}

