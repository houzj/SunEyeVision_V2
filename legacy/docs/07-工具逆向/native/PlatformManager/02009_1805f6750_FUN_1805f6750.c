
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f6750(longlong param_1,char *param_2,longlong param_3,char *param_4,undefined8 *param_5
                  )

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  code *pcVar6;
  char *pcVar7;
  char *pcVar8;
  char *pcVar9;
  char *pcVar10;
  longlong lVar11;
  longlong *plVar12;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_378 [32];
  longlong *plStack_358;
  char *pcStack_350;
  char *pcStack_348;
  char *pcStack_340;
  char *pcStack_338;
  char *pcStack_328;
  char *pcStack_320;
  undefined8 uStack_318;
  undefined8 *puStack_310;
  undefined8 uStack_308;
  undefined8 uStack_300;
  longlong lStack_2f8;
  char *pcStack_2f0;
  char *pcStack_2e8;
  undefined8 uStack_2e0;
  undefined8 uStack_2d8;
  undefined8 uStack_2d0;
  undefined8 uStack_2c8;
  longlong alStack_2c0 [2];
  longlong lStack_2b0;
  ulonglong uStack_2a8;
  undefined1 uStack_2a0;
  undefined7 uStack_29f;
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined8 auStack_280 [3];
  ulonglong uStack_268;
  undefined1 uStack_258;
  undefined1 auStack_257 [511];
  ulonglong uStack_58;
  
  uStack_300 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_378;
  puStack_310 = param_5;
  if ((param_3 == 0) || (param_4 == (char *)0x0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x255d);
      FUN_18057a4b0(uVar5,4,&UNK_1807dbce8,&UNK_1807d7fa8);
    }
    goto code_r0x0001805f6c60;
  }
  pcStack_328 = (char *)0x0;
  pcStack_320 = (char *)0x0;
  lVar11 = 0;
  uStack_318 = 0;
  uStack_288 = 0xf;
  uStack_290 = 0;
  uStack_2a0 = 0;
  if (*param_2 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (param_2[lVar11] != '\0');
  }
  FUN_180577de0(&uStack_2a0,param_2,lVar11);
  iVar3 = FUN_18058cf50(&uStack_2a0,&UNK_1807cc60c,&pcStack_328);
  if (0xf < uStack_288) {
    __3_YAXPEAX_Z(CONCAT71(uStack_29f,uStack_2a0));
  }
  pcVar9 = pcStack_320;
  pcVar10 = pcStack_328;
  if ((iVar3 == 0) &&
     (((longlong)pcStack_320 - (longlong)pcStack_328 & 0xffffffffffffffe0U) == 0x40)) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      pcVar9 = pcVar10 + 0x20;
      if (0xf < *(ulonglong *)(pcVar10 + 0x38)) {
        pcVar9 = *(char **)pcVar9;
      }
      if (0xf < *(ulonglong *)(pcVar10 + 0x18)) {
        pcVar10 = *(char **)pcVar10;
      }
      uVar5 = FUN_18057a310();
      plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x2568);
      pcStack_350 = pcVar10;
      pcStack_348 = pcVar9;
      FUN_18057a4b0(uVar5,2,&UNK_1807dbdd0,&UNK_1807d7fa8);
    }
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_2a8 = 0xf;
    lStack_2b0 = 0;
    alStack_2c0[0]._0_1_ = 0;
    FUN_180577de0(alStack_2c0,&UNK_1807c90ad,0);
    pcVar10 = pcStack_328;
    pcVar9 = pcStack_328 + 0x20;
    pcVar7 = pcVar9;
    if (0xf < *(ulonglong *)(pcStack_328 + 0x38)) {
      pcVar7 = *(char **)pcVar9;
    }
    pcVar8 = pcStack_328;
    if (0xf < *(ulonglong *)(pcStack_328 + 0x18)) {
      pcVar8 = *(char **)pcStack_328;
    }
    uVar4 = atoi(pcVar8);
    plStack_358 = alStack_2c0;
    iVar3 = FUN_18066d4e0(extraout_XMM0_Da,uVar1,uVar4,pcVar7);
    lVar11 = lStack_2b0;
    if ((iVar3 == 0) && (lStack_2b0 != 0)) {
      uStack_2e0 = 0;
      uStack_2d8 = 0;
      uStack_2d0 = 0;
      uStack_2c8 = 0;
      uStack_258 = 0;
      lStack_2f8 = param_3;
      pcStack_2f0 = param_4;
      pcStack_2e8 = param_4;
      func_0x000180746610(auStack_257,0,0x1ff);
      uStack_308 = 0x1ff;
      plVar12 = alStack_2c0;
      if (0xf < uStack_2a8) {
        plVar12 = (longlong *)CONCAT71(alStack_2c0[0]._1_7_,(undefined1)alStack_2c0[0]);
      }
      pcVar6 = *(code **)(param_1 + 0x7d518);
      if (pcVar6 == (code *)0x0) {
        if (*(longlong *)(param_1 + 0x7d510) != 0) {
          pcVar6 = (code *)GetProcAddress(*(longlong *)(param_1 + 0x7d510),&UNK_1807e3ba8);
        }
        *(code **)(param_1 + 0x7d518) = pcVar6;
        if (pcVar6 != (code *)0x0) goto code_r0x0001805f6a17;
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          pcVar7 = (char *)FUN_18063bb80(auStack_280);
          if (0xf < *(ulonglong *)(pcVar7 + 0x18)) {
            pcVar7 = *(char **)pcVar7;
          }
          uVar5 = FUN_18057a310();
          plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,99);
          pcStack_350 = pcVar7;
          FUN_18057a4b0(uVar5,4,&UNK_1807e3b88,&UNK_1807e3bc8);
          if (0xf < uStack_268) {
            __3_YAXPEAX_Z(auStack_280[0]);
          }
        }
        iVar3 = -0x1ffffff6;
code_r0x0001805f6a84:
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18057a310();
          pcStack_350 = (char *)CONCAT44(pcStack_350._4_4_,iVar3);
          plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x2580);
          FUN_18057a4b0(uVar5,4,&UNK_1807dbd88,&UNK_1807d7fa8);
        }
      }
      else {
code_r0x0001805f6a17:
        plStack_358 = &lStack_2f8;
        iVar3 = (*pcVar6)(plVar12,lVar11,&uStack_258,&uStack_308);
        if (iVar3 == -0x1fffffee) {
          cVar2 = FUN_18057a5b0(3);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            pcStack_348 = pcStack_2f0;
            plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x257c);
            pcStack_350 = param_4;
            FUN_18057a4b0(uVar5,3,&UNK_1807dbe88,&UNK_1807d7fa8);
          }
        }
        else if (iVar3 != 0) goto code_r0x0001805f6a84;
      }
      cVar2 = FUN_18057a5b0(1);
      if (cVar2 != '\0') {
        if (0xf < *(ulonglong *)(pcVar10 + 0x38)) {
          pcVar9 = *(char **)pcVar9;
        }
        pcVar7 = pcVar10;
        if (0xf < *(ulonglong *)(pcVar10 + 0x18)) {
          pcVar7 = *(char **)pcVar10;
        }
        uVar5 = FUN_18057a310();
        pcStack_338 = pcStack_2f0;
        plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x2582);
        pcStack_350 = pcVar7;
        pcStack_348 = pcVar9;
        pcStack_340 = param_4;
        FUN_18057a4b0(uVar5,1,&UNK_1807dbe50,&UNK_1807d7fa8);
      }
      *puStack_310 = pcStack_2f0;
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x256e);
        FUN_18057a4b0(uVar5,4,&UNK_1807dbd60,&UNK_1807d7fa8);
      }
    }
    if (0xf < uStack_2a8) {
      __3_YAXPEAX_Z(CONCAT71(alStack_2c0[0]._1_7_,(undefined1)alStack_2c0[0]));
    }
    uStack_2a8 = 0xf;
    lStack_2b0 = 0;
    alStack_2c0[0]._0_1_ = 0;
    pcVar9 = pcStack_320;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      plStack_358 = (longlong *)CONCAT44(plStack_358._4_4_,0x2565);
      pcStack_350 = param_2;
      FUN_18057a4b0(uVar5,4,&UNK_1807dbcd0,&UNK_1807d7fa8);
    }
  }
  pcVar7 = pcVar10;
  if (pcVar10 != (char *)0x0) {
    for (; pcVar7 != pcVar9; pcVar7 = pcVar7 + 0x20) {
      if (0xf < *(ulonglong *)(pcVar7 + 0x18)) {
        __3_YAXPEAX_Z(*(undefined8 *)pcVar7);
      }
      pcVar7[0x18] = '\x0f';
      pcVar7[0x19] = '\0';
      pcVar7[0x1a] = '\0';
      pcVar7[0x1b] = '\0';
      pcVar7[0x1c] = '\0';
      pcVar7[0x1d] = '\0';
      pcVar7[0x1e] = '\0';
      pcVar7[0x1f] = '\0';
      pcVar7[0x10] = '\0';
      pcVar7[0x11] = '\0';
      pcVar7[0x12] = '\0';
      pcVar7[0x13] = '\0';
      pcVar7[0x14] = '\0';
      pcVar7[0x15] = '\0';
      pcVar7[0x16] = '\0';
      pcVar7[0x17] = '\0';
      *pcVar7 = '\0';
    }
    __3_YAXPEAX_Z(pcVar10);
  }
code_r0x0001805f6c60:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_378);
  return;
}

