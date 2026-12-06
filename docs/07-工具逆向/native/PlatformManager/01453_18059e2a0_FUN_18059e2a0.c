
/* WARNING: Removing unreachable block (ram,0x00018059e347) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18059e2a0(longlong param_1,undefined8 param_2,longlong *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  char *pcVar8;
  undefined8 *****pppppuVar9;
  undefined1 *puVar10;
  char *pcVar11;
  undefined *puVar12;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar13;
  undefined1 auStack_138 [32];
  longlong lStack_118;
  undefined *puStack_110;
  undefined8 uStack_108;
  undefined8 uStack_f8;
  undefined1 uStack_f0;
  undefined7 uStack_ef;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined8 ****appppuStack_90 [2];
  longlong lStack_80;
  ulonglong uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_f8 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  cVar4 = FUN_18057a5b0();
  uVar13 = extraout_XMM0_Da;
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    lStack_118 = CONCAT44(lStack_118._4_4_,0x443);
    uVar13 = FUN_18057a4b0(uVar6,2,&UNK_1807cd3d8,&UNK_1807cd380);
  }
  FUN_18059ead0(uVar13,appppuStack_90);
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  if (lStack_80 != 0) {
    pppppuVar9 = appppuStack_90;
    if (0xf < uStack_78) {
      pppppuVar9 = (undefined8 *****)appppuStack_90[0];
    }
    pcVar11 = (char *)((longlong)pppppuVar9 + lStack_80 + -1);
    while (lVar7 = memchr(&UNK_1807c9448,(int)*pcVar11,2), lVar7 == 0) {
      pcVar8 = (char *)func_0x000180577f10(appppuStack_90);
      if (pcVar11 == pcVar8) goto code_r0x00018059e45a;
      pcVar11 = pcVar11 + -1;
    }
    pppppuVar9 = appppuStack_90;
    if (0xf < uStack_78) {
      pppppuVar9 = (undefined8 *****)appppuStack_90[0];
    }
    if ((longlong)pcVar11 - (longlong)pppppuVar9 != -1) {
      uVar6 = FUN_1805815f0(appppuStack_90,auStack_70,((longlong)pcVar11 - (longlong)pppppuVar9) + 1
                            ,0xffffffffffffffff);
      puVar10 = (undefined1 *)FUN_180583260(&uStack_b0,uVar6,&UNK_1807c95b8);
      if (&uStack_f0 != puVar10) {
        if (0xf < uStack_d8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_ef,uStack_f0));
        }
        uStack_d8 = 0xf;
        uStack_e0 = 0;
        uStack_f0 = 0;
        FUN_180581c90(&uStack_f0,puVar10);
      }
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(auStack_70[0]);
      }
      goto code_r0x00018059e488;
    }
  }
code_r0x00018059e45a:
  FUN_180577de0(&uStack_f0,&UNK_1807cd3c8,9);
  FUN_180581e20(&uStack_f0,&UNK_1807c95b8,1);
code_r0x00018059e488:
  FUN_180581e20(&uStack_f0,&UNK_1807cd1f0,0xb);
  FUN_180581e20(&uStack_f0,&UNK_1807c95b8,1);
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  uStack_d0 = 0;
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  puVar1 = (undefined8 *)*param_3;
  puVar2 = (undefined8 *)*puVar1;
  do {
    if (puVar2 == puVar1) {
code_r0x00018059e707:
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      if (0xf < uStack_b8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
      }
      uStack_b8 = 0xf;
      uStack_c0 = 0;
      uStack_d0 = 0;
      if (0xf < uStack_d8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_ef,uStack_f0));
      }
      uStack_d8 = 0xf;
      uStack_e0 = 0;
      uStack_f0 = 0;
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(appppuStack_90[0]);
      }
      FUN_180745b60(uStack_30 ^ (ulonglong)auStack_138);
      return;
    }
    plVar3 = (longlong *)puVar2[2];
    if (plVar3 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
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
        puStack_110 = &UNK_1807cd2d8;
        lStack_118 = CONCAT44(lStack_118._4_4_,0x45b);
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807cd380);
      }
      goto code_r0x00018059e707;
    }
    (**(code **)(*plVar3 + 0x38))(plVar3,auStack_70);
    iVar5 = FUN_1806b7f40(puVar2[2],&uStack_b0);
    if (iVar5 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        lStack_118 = CONCAT44(lStack_118._4_4_,0x460);
        puVar12 = &UNK_1807cd420;
code_r0x00018059e635:
        FUN_18057a4b0(uVar6,4,puVar12,&UNK_1807cd380);
      }
code_r0x00018059e64a:
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(auStack_70[0]);
      }
      goto code_r0x00018059e707;
    }
    puVar10 = (undefined1 *)FUN_1805a1f70(auStack_50,&uStack_f0,auStack_70);
    if (&uStack_d0 != puVar10) {
      if (0xf < uStack_b8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
      }
      uStack_b8 = 0xf;
      uStack_c0 = 0;
      uStack_d0 = 0;
      FUN_180581c90(&uStack_d0,puVar10);
    }
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(auStack_50[0]);
    }
    puStack_110 = &uStack_b0;
    if (0xf < uStack_98) {
      puStack_110 = (undefined *)CONCAT71(uStack_af,uStack_b0);
    }
    lStack_118 = param_1 + 0x30;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      lStack_118 = *(longlong *)lStack_118;
    }
    puVar10 = &uStack_d0;
    if (0xf < uStack_b8) {
      puVar10 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
    }
    uStack_108 = uStack_a0;
    iVar5 = FUN_180595f80(lStack_118,param_2,puVar10);
    if (iVar5 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        lStack_118 = CONCAT44(lStack_118._4_4_,0x469);
        puVar12 = &UNK_1807cd3f8;
        goto code_r0x00018059e635;
      }
      goto code_r0x00018059e64a;
    }
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(auStack_70[0]);
    }
    puVar2 = (undefined8 *)*puVar2;
  } while( true );
}

