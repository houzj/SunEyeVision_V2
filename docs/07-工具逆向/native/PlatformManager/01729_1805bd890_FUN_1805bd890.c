
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bd890(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  char *pcVar9;
  undefined8 ****ppppuVar10;
  undefined1 *puVar11;
  char *pcVar12;
  longlong *plVar13;
  undefined *puVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar15;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined1 auStack_278 [32];
  longlong *plStack_258;
  undefined8 *puStack_250;
  undefined8 uStack_248;
  longlong lStack_238;
  undefined8 uStack_230;
  longlong *plStack_228;
  undefined8 uStack_220;
  longlong *plStack_218;
  undefined8 uStack_210;
  longlong *plStack_208;
  undefined8 uStack_200;
  longlong *aplStack_1f8 [2];
  undefined8 uStack_1e8;
  undefined1 uStack_1e0;
  undefined7 uStack_1df;
  undefined8 uStack_1d0;
  ulonglong uStack_1c8;
  undefined1 uStack_1c0;
  undefined7 uStack_1bf;
  undefined8 uStack_1b0;
  ulonglong uStack_1a8;
  undefined8 ***apppuStack_1a0 [2];
  longlong lStack_190;
  ulonglong uStack_188;
  undefined8 auStack_180 [3];
  ulonglong uStack_168;
  undefined8 auStack_160 [3];
  ulonglong uStack_148;
  undefined8 auStack_140 [3];
  ulonglong uStack_128;
  undefined8 auStack_120 [3];
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined8 auStack_e0 [3];
  ulonglong uStack_c8;
  undefined8 auStack_c0 [3];
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_1e8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_278;
  lStack_238 = param_1;
  uStack_230 = param_2;
  cVar5 = FUN_18057a5b0(2);
  uVar15 = extraout_XMM0_Da;
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x8cc);
    uVar15 = FUN_18057a4b0(uVar7,2,&UNK_1807d1230,&UNK_1807d1298);
  }
  FUN_1805b7660(uVar15,apppuStack_1a0);
  uStack_1a8 = 0xf;
  uStack_1b0 = 0;
  uStack_1c0 = 0;
  if (lStack_190 == 0) {
code_r0x0001805bda54:
    FUN_180577de0(&uStack_1c0,&UNK_1807c95a8,0xc);
    FUN_180581e20(&uStack_1c0,&UNK_1807c95b8,1);
  }
  else {
    ppppuVar10 = apppuStack_1a0;
    if (0xf < uStack_188) {
      ppppuVar10 = (undefined8 ****)apppuStack_1a0[0];
    }
    pcVar12 = (char *)((longlong)ppppuVar10 + lStack_190 + -1);
    while (lVar8 = memchr(&UNK_1807c9448,(int)*pcVar12,2), lVar8 == 0) {
      pcVar9 = (char *)func_0x000180577f10(apppuStack_1a0);
      if (pcVar12 == pcVar9) goto code_r0x0001805bda54;
      pcVar12 = pcVar12 + -1;
    }
    ppppuVar10 = apppuStack_1a0;
    if (0xf < uStack_188) {
      ppppuVar10 = (undefined8 ****)apppuStack_1a0[0];
    }
    if ((longlong)pcVar12 - (longlong)ppppuVar10 == -1) goto code_r0x0001805bda54;
    uVar7 = FUN_1805815f0(apppuStack_1a0,auStack_e0,((longlong)pcVar12 - (longlong)ppppuVar10) + 1,
                          0xffffffffffffffff);
    puVar11 = (undefined1 *)FUN_180583260(&uStack_100,uVar7,&UNK_1807c95b8);
    if (&uStack_1c0 != puVar11) {
      if (0xf < uStack_1a8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_1bf,uStack_1c0));
      }
      uStack_1a8 = 0xf;
      uStack_1b0 = 0;
      uStack_1c0 = 0;
      FUN_180581c90(&uStack_1c0,puVar11);
    }
    if (0xf < uStack_e8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_ff,uStack_100));
    }
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    if (0xf < uStack_c8) {
      __3_YAXPEAX_Z(auStack_e0[0]);
    }
  }
  FUN_180581e20(&uStack_1c0,&UNK_1807cd1f0,0xb);
  uVar15 = FUN_180581e20(&uStack_1c0,&UNK_1807c95b8,1);
  uStack_1c8 = 0xf;
  uStack_1d0 = 0;
  uStack_1e0 = 0;
  plStack_228 = (longlong *)0x0;
  uStack_220 = 0;
  plStack_228 = (longlong *)FUN_18058c5d0(uVar15,0,0);
  uStack_200 = 0;
  plStack_208 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da_00,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar15 = FUN_180699da0(0x1808f6a10,&plStack_208);
  plVar1 = plStack_208;
  for (plVar3 = (longlong *)*plStack_208; plVar3 != plVar1; plVar3 = (longlong *)*plVar3) {
    (**(code **)(*(longlong *)plVar3[2] + 0x38))((longlong *)plVar3[2],auStack_120);
    iVar6 = FUN_1806b7f40(plVar3[2],param_3);
    if (iVar6 != 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x8ea);
        FUN_18057a4b0(0x180879360,4,&UNK_1807cd420,&UNK_1807d1298);
      }
code_r0x0001805bdd30:
      if (0xf < uStack_108) {
        __3_YAXPEAX_Z(auStack_120[0]);
      }
      goto code_r0x0001805be43b;
    }
    puVar11 = (undefined1 *)FUN_1805a1f70(auStack_80,&uStack_1c0,auStack_120);
    if (&uStack_1e0 != puVar11) {
      if (0xf < uStack_1c8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_1df,uStack_1e0));
      }
      uStack_1c8 = 0xf;
      uStack_1d0 = 0;
      uStack_1e0 = 0;
      FUN_180581c90(&uStack_1e0,puVar11);
    }
    if (0xf < uStack_68) {
      __3_YAXPEAX_Z(auStack_80[0]);
    }
    uVar7 = param_3[2];
    plVar13 = (longlong *)(lStack_238 + 0x30);
    if (0xf < *(ulonglong *)(lStack_238 + 0x48)) {
      plVar13 = (longlong *)*plVar13;
    }
    puVar11 = &uStack_1e0;
    if (0xf < uStack_1c8) {
      puVar11 = (undefined1 *)CONCAT71(uStack_1df,uStack_1e0);
    }
    puStack_250 = (undefined8 *)func_0x000180577f10(param_3);
    plStack_258 = plVar13;
    uStack_248 = uVar7;
    iVar6 = FUN_180595f80(extraout_XMM0_Da_01,uStack_230,puVar11);
    if (iVar6 != 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar15 = (**(code **)(*(longlong *)plVar3[2] + 0x58))();
        uVar7 = FUN_18057a310();
        puStack_250 = (undefined8 *)CONCAT44(puStack_250._4_4_,uVar15);
        plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x8f3);
        FUN_18057a4b0(uVar7,4,&UNK_1807d1258,&UNK_1807d1298);
      }
      goto code_r0x0001805bdd30;
    }
    iVar6 = (**(code **)(*(longlong *)plVar3[2] + 0x68))();
    uVar15 = extraout_XMM0_Da_02;
    if (iVar6 == 0x14) {
      uVar15 = (**(code **)(*(longlong *)plVar3[2] + 0x150))((longlong *)plVar3[2],&plStack_228);
    }
    if (0xf < uStack_108) {
      uVar15 = __3_YAXPEAX_Z(auStack_120[0]);
    }
  }
  uStack_210 = 0;
  plStack_218 = (longlong *)FUN_18058c5d0(uVar15,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_218);
  plVar1 = plStack_218;
  for (plVar3 = (longlong *)*plStack_218; plVar3 != plVar1; plVar3 = (longlong *)*plVar3) {
    (**(code **)(*(longlong *)plVar3[2] + 0x38))((longlong *)plVar3[2],auStack_160);
    iVar6 = FUN_1806b7f40(plVar3[2],param_3);
    if (iVar6 != 0) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plVar3 = plRam0000000180879370;
      lVar8 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
      }
      else {
        iVar6 = *(int *)(lVar8 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        if (iVar6 < 5) {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x907);
          FUN_18057a4b0(0x180879360,4,&UNK_1807cd420,&UNK_1807d1298);
        }
      }
code_r0x0001805be065:
      if (0xf < uStack_148) {
        __3_YAXPEAX_Z(auStack_160[0]);
      }
      goto code_r0x0001805be430;
    }
    puVar11 = (undefined1 *)FUN_1805a1f70(auStack_c0,&uStack_1c0,auStack_160);
    if (&uStack_1e0 != puVar11) {
      if (0xf < uStack_1c8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_1df,uStack_1e0));
      }
      uStack_1c8 = 0xf;
      uStack_1d0 = 0;
      uStack_1e0 = 0;
      FUN_180581c90(&uStack_1e0,puVar11);
    }
    if (0xf < uStack_a8) {
      __3_YAXPEAX_Z(auStack_c0[0]);
    }
    uVar7 = param_3[2];
    plVar13 = (longlong *)(lStack_238 + 0x30);
    if (0xf < *(ulonglong *)(lStack_238 + 0x48)) {
      plVar13 = (longlong *)*plVar13;
    }
    puVar11 = &uStack_1e0;
    if (0xf < uStack_1c8) {
      puVar11 = (undefined1 *)CONCAT71(uStack_1df,uStack_1e0);
    }
    puStack_250 = (undefined8 *)func_0x000180577f10(param_3);
    plStack_258 = plVar13;
    uStack_248 = uVar7;
    iVar6 = FUN_180595f80(extraout_XMM0_Da_03,uStack_230,puVar11);
    if (iVar6 != 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar15 = (**(code **)(*(longlong *)plVar3[2] + 0xf0))();
        uVar7 = FUN_18057a310();
        puStack_250 = (undefined8 *)CONCAT44(puStack_250._4_4_,uVar15);
        plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x911);
        FUN_18057a4b0(uVar7,4,&UNK_1807d1320,&UNK_1807d1298);
      }
      goto code_r0x0001805be065;
    }
    (**(code **)(*(longlong *)plVar3[2] + 0x150))((longlong *)plVar3[2],&plStack_228);
    if (0xf < uStack_148) {
      __3_YAXPEAX_Z(auStack_160[0]);
    }
  }
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    uRam0000000180976958 = 0;
    FUN_180745c88(FUN_18075fac0);
  }
  FUN_1806b0e80(0x180976948,aplStack_1f8);
  uVar7 = uStack_230;
  lVar8 = lStack_238;
  if (aplStack_1f8[0] == (longlong *)0x0) {
code_r0x0001805be247:
    plVar1 = plStack_228;
    for (plVar3 = (longlong *)*plStack_228; plVar3 != plVar1; plVar3 = (longlong *)*plVar3) {
      (**(code **)(*(longlong *)plVar3[2] + 0x38))((longlong *)plVar3[2],auStack_180);
      iVar6 = FUN_1806b7f40(plVar3[2],param_3);
      if (iVar6 != 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x937);
          FUN_18057a4b0(uVar7,4,&UNK_1807cd420,&UNK_1807d1298);
        }
code_r0x0001805be3db:
        if (0xf < uStack_168) {
          __3_YAXPEAX_Z(auStack_180[0]);
        }
        goto code_r0x0001805be426;
      }
      puVar11 = (undefined1 *)FUN_1805a1f70(auStack_60,&uStack_1c0,auStack_180);
      if (&uStack_1e0 != puVar11) {
        if (0xf < uStack_1c8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1df,uStack_1e0));
        }
        uStack_1c8 = 0xf;
        uStack_1d0 = 0;
        uStack_1e0 = 0;
        FUN_180581c90(&uStack_1e0,puVar11);
      }
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(auStack_60[0]);
      }
      uVar4 = param_3[2];
      plVar13 = (longlong *)(lVar8 + 0x30);
      if (0xf < *(ulonglong *)(lVar8 + 0x48)) {
        plVar13 = (longlong *)*plVar13;
      }
      puVar11 = &uStack_1e0;
      if (0xf < uStack_1c8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_1df,uStack_1e0);
      }
      puStack_250 = (undefined8 *)func_0x000180577f10(param_3);
      plStack_258 = plVar13;
      uStack_248 = uVar4;
      iVar6 = FUN_180595f80(extraout_XMM0_Da_04,uVar7,puVar11);
      if (iVar6 != 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar15 = (**(code **)(*(longlong *)plVar3[2] + 0x58))();
          uVar7 = FUN_18057a310();
          puStack_250 = (undefined8 *)CONCAT44(puStack_250._4_4_,uVar15);
          plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x940);
          FUN_18057a4b0(uVar7,4,&UNK_1807d12c8,&UNK_1807d1298);
        }
        goto code_r0x0001805be3db;
      }
      if (0xf < uStack_168) {
        __3_YAXPEAX_Z(auStack_180[0]);
      }
      lVar8 = lStack_238;
    }
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x945);
      FUN_18057a4b0(uVar7,2,&UNK_1807d12f8,&UNK_1807d1298);
    }
  }
  else {
    (**(code **)(*aplStack_1f8[0] + 0x38))(aplStack_1f8[0],auStack_140);
    iVar6 = FUN_1806b7f40(aplStack_1f8[0],param_3);
    if (iVar6 == 0) {
      puVar11 = (undefined1 *)FUN_1805a1f70(auStack_a0,&uStack_1c0,auStack_140);
      if (&uStack_1e0 != puVar11) {
        if (0xf < uStack_1c8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1df,uStack_1e0));
        }
        uStack_1c8 = 0xf;
        uStack_1d0 = 0;
        uStack_1e0 = 0;
        FUN_180581c90(&uStack_1e0,puVar11);
      }
      if (0xf < uStack_88) {
        __3_YAXPEAX_Z(auStack_a0[0]);
      }
      uVar7 = uStack_230;
      lVar8 = lStack_238;
      uStack_248 = param_3[2];
      puStack_250 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puStack_250 = (undefined8 *)*param_3;
      }
      plStack_258 = (longlong *)(lStack_238 + 0x30);
      if (0xf < *(ulonglong *)(lStack_238 + 0x48)) {
        plStack_258 = (longlong *)*plStack_258;
      }
      puVar11 = &uStack_1e0;
      if (0xf < uStack_1c8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_1df,uStack_1e0);
      }
      iVar6 = FUN_180595f80(puStack_250,uStack_230,puVar11);
      if (iVar6 == 0) {
        if (0xf < uStack_128) {
          __3_YAXPEAX_Z(auStack_140[0]);
        }
        goto code_r0x0001805be247;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x92b);
        puVar14 = &UNK_1807d1350;
        goto code_r0x0001805be1fb;
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        plStack_258 = (longlong *)CONCAT44(plStack_258._4_4_,0x921);
        puVar14 = &UNK_1807cd420;
code_r0x0001805be1fb:
        FUN_18057a4b0(uVar7,4,puVar14,&UNK_1807d1298);
      }
    }
    if (0xf < uStack_128) {
      __3_YAXPEAX_Z(auStack_140[0]);
    }
  }
code_r0x0001805be426:
  FUN_1805819f0(aplStack_1f8);
code_r0x0001805be430:
  FUN_18058c520(&plStack_218);
code_r0x0001805be43b:
  FUN_18058c520(&plStack_208);
  FUN_18058c520(&plStack_228);
  FUN_180577d70(&uStack_1e0);
  FUN_180577d70(&uStack_1c0);
  FUN_180577d70(apppuStack_1a0);
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_278);
  return;
}

