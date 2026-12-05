
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f62e0(longlong param_1,char *param_2,longlong param_3,longlong param_4)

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
  longlong lVar10;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_358 [32];
  longlong *plStack_338;
  char *pcStack_330;
  char *pcStack_328;
  char *pcStack_318;
  char *pcStack_310;
  undefined8 uStack_308;
  undefined8 uStack_300;
  undefined8 uStack_2f8;
  longlong lStack_2f0;
  longlong lStack_2e8;
  longlong lStack_2e0;
  undefined8 uStack_2d8;
  undefined8 uStack_2d0;
  undefined8 uStack_2c8;
  undefined8 uStack_2c0;
  char cStack_2b8;
  undefined7 uStack_2b7;
  longlong lStack_2a8;
  ulonglong uStack_2a0;
  undefined1 uStack_298;
  undefined7 uStack_297;
  undefined8 uStack_288;
  ulonglong uStack_280;
  undefined8 auStack_278 [3];
  ulonglong uStack_260;
  undefined1 uStack_258;
  undefined1 auStack_257 [511];
  ulonglong uStack_58;
  
  uStack_2f8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_358;
  if ((param_3 == 0) || (param_4 == 0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,0x2534);
      FUN_18057a4b0(uVar5,4,&UNK_1807dbce8,&UNK_1807dbd10);
    }
    goto code_r0x0001805f6723;
  }
  pcStack_318 = (char *)0x0;
  pcStack_310 = (char *)0x0;
  lVar10 = 0;
  uStack_308 = 0;
  uStack_280 = 0xf;
  uStack_288 = 0;
  uStack_298 = 0;
  if (*param_2 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (param_2[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_298,param_2,lVar10);
  iVar3 = FUN_18058cf50(&uStack_298,&UNK_1807cc60c,&pcStack_318);
  if (0xf < uStack_280) {
    __3_YAXPEAX_Z(CONCAT71(uStack_297,uStack_298));
  }
  pcVar7 = pcStack_310;
  pcVar9 = pcStack_318;
  if ((iVar3 == 0) &&
     (((longlong)pcStack_310 - (longlong)pcStack_318 & 0xffffffffffffffe0U) == 0x40)) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      pcVar7 = pcVar9 + 0x20;
      if (0xf < *(ulonglong *)(pcVar9 + 0x38)) {
        pcVar7 = *(char **)pcVar7;
      }
      if (0xf < *(ulonglong *)(pcVar9 + 0x18)) {
        pcVar9 = *(char **)pcVar9;
      }
      uVar5 = FUN_18057a310();
      plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,0x253f);
      pcStack_330 = pcVar9;
      pcStack_328 = pcVar7;
      FUN_18057a4b0(uVar5,2,&UNK_1807dbdd0,&UNK_1807dbd10);
    }
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_2a0 = 0xf;
    lStack_2a8 = 0;
    cStack_2b8 = '\0';
    FUN_180577de0(&cStack_2b8,&UNK_1807c90ad,0);
    pcVar9 = pcStack_318;
    pcVar7 = pcStack_318 + 0x20;
    uVar5 = *(undefined8 *)(pcStack_318 + 0x30);
    if (0xf < *(ulonglong *)(pcStack_318 + 0x38)) {
      pcVar7 = *(char **)pcVar7;
    }
    pcVar8 = pcStack_318;
    if (0xf < *(ulonglong *)(pcStack_318 + 0x18)) {
      pcVar8 = *(char **)pcStack_318;
    }
    uVar4 = atoi(pcVar8);
    pcStack_330 = &cStack_2b8;
    plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,(int)uVar5);
    iVar3 = FUN_18066cd10(extraout_XMM0_Da,uVar1,uVar4,pcVar7);
    lVar10 = lStack_2a8;
    if ((iVar3 == 0) && (lStack_2a8 != 0)) {
      uStack_2d8 = 0;
      uStack_2d0 = 0;
      uStack_2c8 = 0;
      uStack_2c0 = 0;
      uStack_258 = 0;
      lStack_2f0 = param_3;
      lStack_2e8 = param_4;
      lStack_2e0 = param_4;
      func_0x000180746610(auStack_257,0,0x1ff);
      uStack_300 = 0x1ff;
      pcVar7 = &cStack_2b8;
      if (0xf < uStack_2a0) {
        pcVar7 = (char *)CONCAT71(uStack_2b7,cStack_2b8);
      }
      pcVar6 = *(code **)(param_1 + 0x7d518);
      if (pcVar6 == (code *)0x0) {
        if (*(longlong *)(param_1 + 0x7d510) != 0) {
          pcVar6 = (code *)GetProcAddress(*(longlong *)(param_1 + 0x7d510),&UNK_1807e3ba8);
        }
        *(code **)(param_1 + 0x7d518) = pcVar6;
        if (pcVar6 != (code *)0x0) goto code_r0x0001805f65a0;
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          pcVar7 = (char *)FUN_18063bb80(auStack_278);
          if (0xf < *(ulonglong *)(pcVar7 + 0x18)) {
            pcVar7 = *(char **)pcVar7;
          }
          uVar5 = FUN_18057a310();
          plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,99);
          pcStack_330 = pcVar7;
          FUN_18057a4b0(uVar5,4,&UNK_1807e3b88,&UNK_1807e3bc8);
          if (0xf < uStack_260) {
            __3_YAXPEAX_Z(auStack_278[0]);
          }
        }
        iVar3 = -0x1ffffff6;
      }
      else {
code_r0x0001805f65a0:
        plStack_338 = &lStack_2f0;
        iVar3 = (*pcVar6)(pcVar7,lVar10,&uStack_258,&uStack_300);
        if (iVar3 == 0) goto code_r0x0001805f6638;
      }
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        pcStack_330 = (char *)CONCAT44(pcStack_330._4_4_,iVar3);
        plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,0x2553);
        FUN_18057a4b0(uVar5,4,&UNK_1807dbd88,&UNK_1807dbd10);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,0x2546);
        FUN_18057a4b0(uVar5,4,&UNK_1807dbda8,&UNK_1807dbd10);
      }
    }
code_r0x0001805f6638:
    if (0xf < uStack_2a0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_2b7,cStack_2b8));
    }
    uStack_2a0 = 0xf;
    lStack_2a8 = 0;
    cStack_2b8 = '\0';
    pcVar7 = pcStack_310;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      plStack_338 = (longlong *)CONCAT44(plStack_338._4_4_,0x253c);
      pcStack_330 = param_2;
      FUN_18057a4b0(uVar5,4,&UNK_1807dbcd0,&UNK_1807dbd10);
    }
  }
  pcVar8 = pcVar9;
  if (pcVar9 != (char *)0x0) {
    for (; pcVar8 != pcVar7; pcVar8 = pcVar8 + 0x20) {
      if (0xf < *(ulonglong *)(pcVar8 + 0x18)) {
        __3_YAXPEAX_Z(*(undefined8 *)pcVar8);
      }
      pcVar8[0x18] = '\x0f';
      pcVar8[0x19] = '\0';
      pcVar8[0x1a] = '\0';
      pcVar8[0x1b] = '\0';
      pcVar8[0x1c] = '\0';
      pcVar8[0x1d] = '\0';
      pcVar8[0x1e] = '\0';
      pcVar8[0x1f] = '\0';
      pcVar8[0x10] = '\0';
      pcVar8[0x11] = '\0';
      pcVar8[0x12] = '\0';
      pcVar8[0x13] = '\0';
      pcVar8[0x14] = '\0';
      pcVar8[0x15] = '\0';
      pcVar8[0x16] = '\0';
      pcVar8[0x17] = '\0';
      *pcVar8 = '\0';
    }
    __3_YAXPEAX_Z(pcVar9);
  }
code_r0x0001805f6723:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_358);
  return;
}

