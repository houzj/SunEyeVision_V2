
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e3c60(longlong param_1)

{
  char cVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined2 *puVar12;
  undefined1 auStack_828 [32];
  undefined8 uStack_808;
  undefined8 *puStack_800;
  undefined8 uStack_7f8;
  undefined8 *puStack_7f0;
  undefined2 *puStack_7e8;
  longlong *plStack_7e0;
  undefined8 *puStack_7d8;
  undefined4 uStack_7d0;
  uint uStack_7c8;
  uint uStack_7c0;
  undefined8 *puStack_7b8;
  undefined4 uStack_7b0;
  undefined4 uStack_7ac;
  uint uStack_7a8;
  undefined8 uStack_7a0;
  undefined8 uStack_798;
  undefined8 uStack_790;
  undefined8 uStack_788;
  longlong lStack_778;
  undefined1 auStack_770 [52];
  undefined4 uStack_73c;
  undefined2 uStack_738;
  undefined1 uStack_708;
  undefined1 uStack_707;
  undefined6 uStack_706;
  undefined8 uStack_6f8;
  ulonglong uStack_6f0;
  undefined2 uStack_6e8;
  undefined6 uStack_6e6;
  undefined8 uStack_6d8;
  ulonglong uStack_6d0;
  undefined1 uStack_6c8;
  undefined1 uStack_6c7;
  undefined6 uStack_6c6;
  undefined8 uStack_6b8;
  ulonglong uStack_6b0;
  undefined2 uStack_6a8;
  undefined6 uStack_6a6;
  undefined8 uStack_698;
  ulonglong uStack_690;
  undefined8 auStack_688 [3];
  ulonglong uStack_670;
  undefined2 uStack_668;
  undefined1 auStack_666 [526];
  undefined2 uStack_458;
  undefined1 auStack_456 [526];
  undefined2 uStack_248;
  undefined1 auStack_246 [526];
  ulonglong uStack_38;
  
  uStack_788 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_828;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_808 = CONCAT44(uStack_808._4_4_,0x1422);
    FUN_18057a4b0(uVar5,2,&UNK_1807d87a8,&UNK_1807d8730);
  }
  plVar7 = (longlong *)(param_1 + 0x7d520);
  plVar11 = plVar7;
  if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
    plVar11 = (longlong *)*plVar7;
  }
  cVar2 = FUN_18058ecb0(plVar11,*(undefined4 *)(param_1 + 0x7d478));
  if (cVar2 != '\0') {
    if (7 < *(ulonglong *)(param_1 + 0x7d538)) {
      plVar7 = (longlong *)*plVar7;
    }
    FUN_18058eb10(plVar7,*(undefined4 *)(param_1 + 0x7d478));
  }
  *(undefined4 *)(param_1 + 0x7d478) = 0xffffffff;
  uStack_690 = 7;
  uStack_698 = 0;
  uStack_6a8 = 0;
  iVar3 = FUN_18058c800(&uStack_6a8);
  if (iVar3 == 0) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    cVar2 = cRam00000001808f6ce4;
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    uStack_7ac = uRam000000018097672c;
    uStack_7b0 = uRam0000000180976730;
    uStack_6d0 = 7;
    uStack_6d8 = 0;
    uStack_6e8 = 0;
    FUN_180582c10(&uStack_6e8,&UNK_1807c92c0,0);
    iVar3 = FUN_1805d3310(param_1,&uStack_6e8);
    if (iVar3 == 0) {
      puStack_7b8 = (undefined8 *)0x0;
      uStack_458 = 0;
      func_0x000180746610(auStack_456,0,0x206);
      uStack_668 = 0;
      func_0x000180746610(auStack_666,0,0x206);
      uStack_248 = 0;
      func_0x000180746610(auStack_246,0,0x206);
      lStack_778._0_4_ = 0;
      func_0x000180746610(auStack_770,0,0x60);
      uStack_7a0 = 0;
      uStack_798 = 0;
      uStack_790 = 0;
      puVar12 = &uStack_6e8;
      if (7 < uStack_6d0) {
        puVar12 = (undefined2 *)CONCAT62(uStack_6e6,uStack_6e8);
      }
      _snwprintf(&uStack_668,0x207,&UNK_1807d8758,puVar12);
      plVar7 = (longlong *)(param_1 + 0x7d438);
      if (0xf < *(ulonglong *)(param_1 + 0x7d450)) {
        plVar7 = (longlong *)*plVar7;
      }
      puVar6 = (undefined8 *)FUN_1806ab460(&uStack_708,plVar7);
      if (7 < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      _snwprintf(&uStack_248,0x207,&UNK_1807d8758,puVar6);
      if (7 < uStack_6f0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_706,CONCAT11(uStack_707,uStack_708)));
      }
      plVar7 = (longlong *)FUN_1806ab460(&uStack_708,&UNK_1807d56fc);
      puVar6 = (undefined8 *)FUN_1806ab460(&uStack_6c8,param_1 + 0x7d271);
      if ((uRam00000001809767c4 & 1) == 0) {
        uRam00000001809767c4 = uRam00000001809767c4 | 1;
        FUN_1806a07f0();
        FUN_180745c88(&UNK_18075f4b0);
      }
      uStack_7a8 = (uint)bRam0000000180976880;
      if (7 < (ulonglong)plVar7[3]) {
        plVar7 = (longlong *)*plVar7;
      }
      puVar12 = &uStack_6a8;
      if (7 < uStack_690) {
        puVar12 = (undefined2 *)CONCAT62(uStack_6a6,uStack_6a8);
      }
      GetCurrentProcessId();
      if (7 < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      cVar1 = *(char *)(param_1 + 0x7d431);
      uVar4 = GetCurrentProcessId();
      uStack_7c0 = uStack_7a8;
      uStack_7c8 = (uint)(cVar2 != '\0');
      uStack_7d0 = uStack_7ac;
      puStack_7d8 = (undefined8 *)CONCAT44(puStack_7d8._4_4_,uStack_7b0);
      puStack_7f0 = (undefined8 *)CONCAT44(puStack_7f0._4_4_,*(undefined4 *)(param_1 + 0x7d508));
      uStack_7f8 = (undefined8 *)((ulonglong)uStack_7f8._4_4_ << 0x20);
      puStack_800 = (undefined8 *)CONCAT44(puStack_800._4_4_,(uint)(cVar1 != '\0'));
      uStack_808 = CONCAT44(uStack_808._4_4_,uVar4);
      puStack_7e8 = puVar12;
      plStack_7e0 = plVar7;
      _snwprintf(&uStack_458,0x207,&UNK_1807d88a0,puVar6);
      if (7 < uStack_6b0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_6c6,CONCAT11(uStack_6c7,uStack_6c8)));
      }
      uStack_6b0 = 7;
      uStack_6b8 = 0;
      uStack_6c8 = 0;
      uStack_6c7 = 0;
      if (7 < uStack_6f0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_706,CONCAT11(uStack_707,uStack_708)));
      }
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        puVar6 = (undefined8 *)FUN_1806ab720(auStack_688,&uStack_668);
        puVar8 = (undefined8 *)FUN_1806ab720(&uStack_708,&uStack_458);
        puVar9 = (undefined8 *)FUN_1806ab720(&uStack_6c8,&uStack_248);
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        if (0xf < (ulonglong)puVar9[3]) {
          puVar9 = (undefined8 *)*puVar9;
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uStack_808 = CONCAT44(uStack_808._4_4_,0x145a);
        puStack_800 = puVar9;
        uStack_7f8 = puVar8;
        puStack_7f0 = puVar6;
        FUN_18057a4b0(0x180879360,2,&UNK_1807d8858,&UNK_1807d8730);
        if (0xf < uStack_6b0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_6c6,CONCAT11(uStack_6c7,uStack_6c8)));
        }
        uStack_6b0 = 0xf;
        uStack_6b8 = 0;
        uStack_6c8 = 0;
        if (0xf < uStack_6f0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_706,CONCAT11(uStack_707,uStack_708)));
        }
        uStack_6f0 = 0xf;
        uStack_6f8 = 0;
        uStack_708 = 0;
        if (0xf < uStack_670) {
          __3_YAXPEAX_Z(auStack_688[0]);
        }
      }
      func_0x000180746610(&lStack_778,0,0x68);
      uStack_7a0 = 0;
      uStack_798 = 0;
      uStack_790 = 0;
      plVar7 = (longlong *)(param_1 + 0x7d458);
      if (0xf < *(ulonglong *)(param_1 + 0x7d470)) {
        plVar7 = (longlong *)*plVar7;
      }
      puVar6 = (undefined8 *)FUN_1806ab460(&uStack_708,plVar7);
      if (7 < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      lVar10 = FUN_18058f890(puVar6);
      if (7 < uStack_6f0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_706,CONCAT11(uStack_707,uStack_708)));
      }
      uStack_6f0 = 7;
      uStack_6f8 = 0;
      uStack_708 = 0;
      uStack_707 = 0;
      if (lVar10 == 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_808 = CONCAT44(uStack_808._4_4_,0x146d);
          FUN_18057a4b0(uVar5,4,&UNK_1807d8818,&UNK_1807d8730);
        }
      }
      else {
        iVar3 = CreateEnvironmentBlock(&puStack_7b8,lVar10,0);
        if (iVar3 == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar4 = GetLastError();
            uVar5 = FUN_18057a310();
            puStack_800 = (undefined8 *)CONCAT44(puStack_800._4_4_,uVar4);
            uStack_808 = CONCAT44(uStack_808._4_4_,0x1475);
            FUN_18057a4b0(uVar5,4,&UNK_1807d87d0,&UNK_1807d8730);
          }
        }
        else {
          lStack_778._0_4_ = 0x68;
          uStack_738 = 0;
          uStack_73c = 1;
          puStack_7d8 = &uStack_7a0;
          plStack_7e0 = &lStack_778;
          puStack_7e8 = &uStack_668;
          puStack_7f0 = puStack_7b8;
          uStack_7f8 = (undefined8 *)CONCAT44(uStack_7f8._4_4_,0x428);
          puStack_800 = (undefined8 *)((ulonglong)puStack_800 & 0xffffffff00000000);
          uStack_808 = 0;
          iVar3 = CreateProcessAsUserW(lVar10,&uStack_248,&uStack_458,0);
          if (iVar3 == 0) {
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar4 = GetLastError();
              uVar5 = FUN_18057a310();
              puStack_800 = (undefined8 *)CONCAT44(puStack_800._4_4_,uVar4);
              uStack_808 = CONCAT44(uStack_808._4_4_,0x1481);
              FUN_18057a4b0(uVar5,4,&UNK_1807d8a30,&UNK_1807d8730);
            }
          }
          else {
            *(undefined4 *)(param_1 + 0x7d478) = (undefined4)uStack_790;
            cVar2 = FUN_18057a5b0(2);
            if (cVar2 != '\0') {
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                uRam0000000180879368 = 0;
                uRam0000000180879370 = 0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              puStack_800 = (undefined8 *)
                            CONCAT44(puStack_800._4_4_,*(undefined4 *)(param_1 + 0x7d478));
              uStack_808 = CONCAT44(uStack_808._4_4_,0x1488);
              FUN_18057a4b0(0x180879360,2,&UNK_1807d8a08,&UNK_1807d8730);
            }
            CloseHandle(uStack_798);
            CloseHandle(uStack_7a0);
          }
        }
      }
      if (puStack_7b8 != (undefined8 *)0x0) {
        DestroyEnvironmentBlock();
        puStack_7b8 = (undefined8 *)0x0;
      }
      if (lVar10 != 0) {
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_808 = CONCAT44(uStack_808._4_4_,0x1497);
          FUN_18057a4b0(uVar5,2,&UNK_1807d89e8,&UNK_1807d8730);
        }
        CloseHandle(lVar10);
      }
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_808 = CONCAT44(uStack_808._4_4_,0x14b9);
        FUN_18057a4b0(uVar5,2,&UNK_1807d89c8,&UNK_1807d8730);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        puStack_800 = (undefined8 *)CONCAT44(puStack_800._4_4_,iVar3);
        uStack_808 = CONCAT44(uStack_808._4_4_,0x143d);
        FUN_18057a4b0(uVar5,4,&UNK_1807d8760,&UNK_1807d8730);
      }
    }
    if (7 < uStack_6d0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_6e6,uStack_6e8));
    }
    uStack_6d0 = 7;
    uStack_6d8 = 0;
    uStack_6e8 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_808 = CONCAT44(uStack_808._4_4_,0x142f);
      FUN_18057a4b0(uVar5,4,&UNK_1807d8780,&UNK_1807d8730);
    }
  }
  if (7 < uStack_690) {
    __3_YAXPEAX_Z(CONCAT62(uStack_6a6,uStack_6a8));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_828);
  return;
}

