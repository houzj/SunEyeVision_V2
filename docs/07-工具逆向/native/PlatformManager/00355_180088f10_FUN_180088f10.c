
void FUN_180088f10(undefined8 param_1,short *param_2,int param_3,int param_4,int param_5)

{
  undefined1 uVar1;
  undefined *puVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 *puVar10;
  undefined8 *puVar11;
  double dVar12;
  undefined *apuStack_2a0 [4];
  undefined *puStack_280;
  undefined8 uStack_278;
  undefined8 uStack_270;
  undefined *puStack_268;
  undefined8 uStack_260;
  undefined *puStack_258;
  undefined4 uStack_24c;
  undefined8 uStack_248;
  undefined8 uStack_240;
  undefined *puStack_238;
  undefined8 uStack_230;
  undefined *puStack_228;
  undefined4 uStack_21c;
  undefined8 uStack_218;
  undefined8 uStack_210;
  undefined *puStack_208;
  undefined8 uStack_200;
  undefined8 uStack_1f8;
  undefined *puStack_1f0;
  undefined8 uStack_1e8;
  undefined8 uStack_1e0;
  undefined8 uStack_1d8;
  undefined *puStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined *puStack_1b0;
  undefined8 uStack_1a8;
  undefined *puStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined *puStack_178;
  undefined4 uStack_16c;
  undefined4 uStack_168;
  undefined4 uStack_164;
  undefined8 uStack_160;
  undefined1 *puStack_158;
  undefined1 *puStack_150;
  undefined1 auStack_148 [48];
  undefined1 auStack_118 [48];
  undefined1 auStack_e8 [32];
  undefined8 uStack_c8;
  short *psStack_c0;
  int iStack_b4;
  int iStack_b0;
  int iStack_ac;
  ulonglong uStack_a8;
  short *psStack_a0;
  undefined1 *puStack_98;
  ulonglong uStack_90;
  ulonglong uStack_88;
  short *psStack_80;
  undefined1 *puStack_78;
  ulonglong uStack_70;
  ulonglong uStack_68;
  short *psStack_60;
  undefined1 *puStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  short *psStack_40;
  undefined1 *puStack_38;
  ulonglong uStack_30;
  
  puStack_150 = auStack_e8;
  puStack_158 = auStack_118;
  iStack_ac = param_5;
  uStack_160 = 0x21;
  uStack_164 = 0;
  apuStack_2a0[0] = &UNK_180088f9b;
  uStack_c8 = param_1;
  psStack_c0 = param_2;
  iStack_b4 = param_3;
  iStack_b0 = param_4;
  func_0x000180746610(puStack_150,0,0x11);
  apuStack_2a0[0] = &UNK_180088fbc;
  func_0x000180746610(puStack_158,uStack_164,uStack_160);
  psStack_a0 = psStack_c0 + 2;
  uStack_90 = 8;
  puStack_98 = puStack_150;
  for (uStack_a8 = 0; uStack_a8 < uStack_90; uStack_a8 = uStack_a8 + 1) {
    apuStack_2a0[0] = &UNK_180089045;
    uStack_168 = func_0x000180746616(puStack_98 + uStack_a8 * 2,&UNK_1807c4227,
                                     *(undefined1 *)((longlong)psStack_a0 + uStack_a8));
  }
  puStack_78 = auStack_118;
  psStack_80 = psStack_c0 + 6;
  uStack_70 = 0x10;
  for (uStack_88 = 0; uStack_88 < uStack_70; uStack_88 = uStack_88 + 1) {
    apuStack_2a0[0] = &UNK_1800890eb;
    uStack_16c = func_0x000180746616(puStack_78 + uStack_88 * 2,&UNK_1807c4227,
                                     *(undefined1 *)((longlong)psStack_80 + uStack_88));
  }
  puVar11 = &uStack_278;
  if ((*psStack_c0 != 2) && (puVar11 = &uStack_278, *psStack_c0 != 3)) {
    puStack_178 = &UNK_1807c4029;
    apuStack_2a0[0] = &UNK_180089153;
    uStack_180 = FUN_180001cb0((double)iStack_b4);
    uStack_188 = 0x10;
    puStack_280 = &UNK_18008916e;
    lVar4 = FUN_180746640();
    lVar4 = -lVar4;
    lVar8 = lVar4 + -0x278;
    *(undefined **)((longlong)apuStack_2a0 + lVar4) = &UNK_180089187;
    uVar5 = func_0x000180090170(&UNK_1807c4017,(longlong)&uStack_278 + lVar4);
    uVar3 = uStack_c8;
    uVar7 = uStack_180;
    *(undefined **)((longlong)apuStack_2a0 + lVar4) = &UNK_1800891a2;
    FUN_180001c38(uVar3,uVar5,uVar7);
    dVar12 = (double)iStack_b0;
    *(undefined **)((longlong)apuStack_2a0 + lVar4) = &UNK_1800891bb;
    uStack_190 = FUN_180001cb0(dVar12);
    uVar7 = uStack_188;
    *(undefined **)((longlong)&puStack_280 + lVar4) = &UNK_1800891cf;
    lVar6 = FUN_180746640(uVar7);
    lVar6 = -lVar6;
    *(undefined **)((longlong)apuStack_2a0 + lVar6 + lVar4) = &UNK_1800891e8;
    uVar5 = func_0x000180090170(&UNK_1807c4020,(longlong)&uStack_278 + lVar6 + lVar4);
    uVar3 = uStack_c8;
    uVar7 = uStack_190;
    *(undefined **)((longlong)apuStack_2a0 + lVar6 + lVar4) = &UNK_180089203;
    FUN_180001c38(uVar3,uVar5,uVar7);
    dVar12 = (double)iStack_ac;
    *(undefined **)((longlong)apuStack_2a0 + lVar6 + lVar4) = &UNK_18008921c;
    uStack_198 = FUN_180001cb0(dVar12);
    uVar7 = uStack_188;
    *(undefined **)((longlong)&puStack_280 + lVar6 + lVar4) = &UNK_180089230;
    lVar4 = FUN_180746640(uVar7);
    puVar2 = puStack_178;
    lVar4 = -lVar4;
    puVar11 = (undefined8 *)((longlong)&uStack_278 + lVar4 + lVar6 + lVar8 + 0x278);
    *(undefined **)((longlong)apuStack_2a0 + lVar4 + lVar6 + lVar8 + 0x278) = &UNK_180089249;
    uVar5 = func_0x000180090170(puVar2,(longlong)&uStack_278 + lVar4 + lVar6 + lVar8 + 0x278);
    uVar3 = uStack_c8;
    uVar7 = uStack_198;
    *(undefined **)((longlong)apuStack_2a0 + lVar4 + lVar6 + lVar8 + 0x278) = &UNK_180089264;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  puStack_1a0 = &UNK_1807c3f5b;
  *(undefined **)((longlong)puVar11 + -0x28) = &UNK_180089286;
  uStack_1a8 = FUN_180001ce4(auStack_e8);
  *(undefined **)((longlong)puVar11 + -8) = &UNK_18008929d;
  lVar4 = FUN_180746640(0x10);
  puVar2 = puStack_1a0;
  lVar4 = -lVar4;
  *(undefined **)((longlong)puVar11 + lVar4 + -0x28) = &UNK_1800892b3;
  uVar5 = func_0x000180090170(puVar2,(longlong)puVar11 + lVar4);
  uVar3 = uStack_c8;
  uVar7 = uStack_1a8;
  *(undefined **)((longlong)puVar11 + lVar4 + -0x28) = &UNK_1800892ce;
  FUN_180001c38(uVar3,uVar5,uVar7);
  if (*psStack_c0 == 0) {
    puStack_1b0 = &UNK_1807c3f68;
    uStack_1b8 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_180089305;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_18008931e;
    uVar7 = func_0x000180090170(&UNK_1807c3f6b,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089326;
    uStack_1c0 = FUN_180001ce4(uVar7);
    uVar7 = uStack_1b8;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_18008933a;
    lVar8 = FUN_180746640(uVar7);
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089353;
    uVar5 = func_0x000180090170(&UNK_1807c3f71,
                                (undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_1c0;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_18008936e;
    FUN_180001c38(uVar3,uVar5,uVar7);
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_18008937a;
    uStack_1c8 = FUN_180001ce4(auStack_118);
    uVar7 = uStack_1b8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -8) = &UNK_18008938e;
    lVar9 = FUN_180746640(uVar7);
    puVar2 = puStack_1b0;
    lVar9 = -lVar9;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800893a4;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)
                                       ((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_1c8;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800893bf;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  else if (*psStack_c0 == 1) {
    puStack_1d0 = &UNK_1807c3f68;
    uStack_1d8 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_1800893f9;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089412;
    uVar7 = func_0x000180090170(&UNK_1807c3f83,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_18008941a;
    uStack_1e0 = FUN_180001ce4(uVar7);
    uVar7 = uStack_1d8;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_18008942e;
    lVar8 = FUN_180746640(uVar7);
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089447;
    uVar5 = func_0x000180090170(&UNK_1807c3f71,
                                (undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_1e0;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089462;
    FUN_180001c38(uVar3,uVar5,uVar7);
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_18008946e;
    uStack_1e8 = FUN_180001ce4(auStack_118);
    uVar7 = uStack_1d8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -8) = &UNK_180089482;
    lVar9 = FUN_180746640(uVar7);
    puVar2 = puStack_1d0;
    lVar9 = -lVar9;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089498;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)
                                       ((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_1e8;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800894b3;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  else if (*psStack_c0 == 2) {
    puStack_1f0 = &UNK_1807c3f71;
    uStack_1f8 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_1800894ed;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089506;
    uVar7 = func_0x000180090170(&UNK_1807c3f92,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_18008950e;
    uStack_200 = FUN_180001ce4(uVar7);
    uVar7 = uStack_1f8;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_180089522;
    lVar8 = FUN_180746640(uVar7);
    puVar2 = puStack_1f0;
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089538;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_200;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089553;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  else if (*psStack_c0 == 4) {
    puStack_208 = &UNK_1807c3f71;
    uStack_210 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_18008958d;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_1800895a6;
    uVar7 = func_0x000180090170(&UNK_1807c3fd1,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_1800895ae;
    uStack_218 = FUN_180001ce4(uVar7);
    uVar7 = uStack_210;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_1800895c2;
    lVar8 = FUN_180746640(uVar7);
    puVar2 = puStack_208;
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800895d8;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_218;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800895f3;
    FUN_180001c38(uVar3,uVar5,uVar7);
    puStack_58 = auStack_148;
    psStack_60 = psStack_c0 + 6;
    uStack_50 = 0x10;
    for (uStack_68 = 0; uStack_68 < uStack_50; uStack_68 = uStack_68 + 1) {
      uVar1 = *(undefined1 *)((longlong)psStack_60 + uStack_68);
      puVar10 = puStack_58 + uStack_68 * 2;
      *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_18008967c;
      uStack_21c = func_0x000180746616(puVar10,&UNK_1807c4227,uVar1);
    }
    puStack_228 = &UNK_1807c3fac;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800896b8;
    uStack_230 = FUN_180001ce4(auStack_148);
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -8) = &UNK_1800896cf;
    lVar9 = FUN_180746640(0x10);
    puVar2 = puStack_228;
    lVar9 = -lVar9;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800896e5;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)
                                       ((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_230;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089700;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  else if (*psStack_c0 == 5) {
    puStack_238 = &UNK_1807c3f71;
    uStack_240 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_18008973a;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089753;
    uVar7 = func_0x000180090170(&UNK_1807c3fd7,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_18008975b;
    uStack_248 = FUN_180001ce4(uVar7);
    uVar7 = uStack_240;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_18008976f;
    lVar8 = FUN_180746640(uVar7);
    puVar2 = puStack_238;
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089785;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_248;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800897a0;
    FUN_180001c38(uVar3,uVar5,uVar7);
    puStack_38 = auStack_148;
    psStack_40 = psStack_c0 + 6;
    uStack_30 = 0x10;
    for (uStack_48 = 0; uStack_48 < uStack_30; uStack_48 = uStack_48 + 1) {
      uVar1 = *(undefined1 *)((longlong)psStack_40 + uStack_48);
      puVar10 = puStack_38 + uStack_48 * 2;
      *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089829;
      uStack_24c = func_0x000180746616(puVar10,&UNK_1807c4227,uVar1);
    }
    puStack_258 = &UNK_1807c3fac;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089865;
    uStack_260 = FUN_180001ce4(auStack_148);
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -8) = &UNK_18008987c;
    lVar9 = FUN_180746640(0x10);
    puVar2 = puStack_258;
    lVar9 = -lVar9;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089892;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)
                                       ((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_260;
    *(undefined **)((longlong)puVar11 + lVar9 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_1800898ad;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  else if (*psStack_c0 == 3) {
    puStack_268 = &UNK_1807c3f71;
    uStack_270 = 0x10;
    *(undefined **)((longlong)puVar11 + lVar4 + -8) = &UNK_1800898e7;
    lVar6 = FUN_180746640();
    lVar6 = -lVar6;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089900;
    uVar7 = func_0x000180090170(&UNK_1807c3fb6,(undefined1 *)((longlong)puVar11 + lVar6 + lVar4));
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -0x28) = &UNK_180089908;
    uStack_278 = FUN_180001ce4(uVar7);
    uVar7 = uStack_270;
    *(undefined **)((longlong)puVar11 + lVar6 + lVar4 + -8) = &UNK_18008991c;
    lVar8 = FUN_180746640(uVar7);
    puVar2 = puStack_268;
    lVar8 = -lVar8;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_180089932;
    uVar5 = func_0x000180090170(puVar2,(undefined1 *)((longlong)puVar11 + lVar8 + lVar6 + lVar4));
    uVar3 = uStack_c8;
    uVar7 = uStack_278;
    *(undefined **)((longlong)puVar11 + lVar8 + lVar6 + lVar4 + -0x28) = &UNK_18008994d;
    FUN_180001c38(uVar3,uVar5,uVar7);
  }
  return;
}

