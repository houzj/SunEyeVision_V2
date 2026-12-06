
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e3840(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined1 *puVar9;
  undefined1 auStack_1d8 [32];
  undefined1 *puStack_1b8;
  undefined *puStack_1b0;
  undefined1 *puStack_1a8;
  undefined1 auStack_198 [8];
  longlong *plStack_190;
  undefined8 uStack_188;
  undefined1 auStack_180 [8];
  longlong *plStack_178;
  undefined1 uStack_170;
  undefined7 uStack_16f;
  undefined8 uStack_160;
  ulonglong uStack_158;
  undefined1 uStack_150;
  undefined7 uStack_14f;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined1 uStack_130;
  undefined7 uStack_12f;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined1 uStack_110;
  undefined7 uStack_10f;
  undefined8 uStack_100;
  ulonglong uStack_f8;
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
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_188 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x13c8);
    FUN_18057a4b0(uVar6,2,&UNK_1807d86c0,&UNK_1807d86e0);
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  FUN_1805a8000(0x180879460,auStack_180);
  FUN_1805b7660();
  if (plStack_178 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_178 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_178)(plStack_178);
      LOCK();
      piVar2 = (int *)((longlong)plStack_178 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_178 + 8))(plStack_178);
      }
    }
  }
  uVar6 = FUN_1806ab720(&uStack_d0,&UNK_1807d86a0);
  uVar7 = FUN_180583670(&uStack_90,auStack_70,&UNK_1807c95b8);
  FUN_1805a1e80(&uStack_f0,uVar7,uVar6);
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  if (0xf < uStack_b8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
  }
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  uStack_d0 = 0;
  uVar6 = FUN_1806ab720(auStack_50,&UNK_1807cb7a0);
  uVar7 = FUN_180583670(&uStack_b0,auStack_70,&UNK_1807c95b8);
  FUN_1805a1e80(&uStack_130,uVar7,uVar6);
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
  }
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(auStack_50[0]);
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar8 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_198);
  FUN_1805b76f0(*puVar8,&uStack_110);
  if (plStack_190 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_190 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_190)(plStack_190);
      LOCK();
      piVar2 = (int *)((longlong)plStack_190 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_190 + 8))(plStack_190);
      }
    }
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar3 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_158 = 0xf;
  uStack_160 = 0;
  uStack_170 = 0;
  FUN_180577de0(&uStack_170,&UNK_1807c90ad,0);
  puStack_1a8 = &uStack_170;
  puStack_1b0 = (undefined *)CONCAT44(puStack_1b0._4_4_,uVar3);
  puStack_1b8 = &uStack_110;
  FUN_180670f30();
  uStack_138 = 0xf;
  uStack_140 = 0;
  uStack_150 = 0;
  FUN_180577de0(&uStack_150,&UNK_1807c90ad,0);
  puVar9 = &uStack_170;
  if (0xf < uStack_158) {
    puVar9 = (undefined1 *)CONCAT71(uStack_16f,uStack_170);
  }
  puStack_1b0 = (undefined *)CONCAT71(puStack_1b0._1_7_,1);
  puStack_1b8 = &uStack_150;
  iVar5 = FUN_1805de710(param_1,puVar9,uStack_160,uVar3);
  if ((iVar5 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
    uVar6 = FUN_18057a310();
    puStack_1b0 = &UNK_1807d59d8;
    puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x13db);
    FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807d86e0);
  }
  if (0xf < uStack_138) {
    __3_YAXPEAX_Z(CONCAT71(uStack_14f,uStack_150));
  }
  uStack_138 = 0xf;
  uStack_140 = 0;
  uStack_150 = 0;
  if (0xf < uStack_158) {
    __3_YAXPEAX_Z(CONCAT71(uStack_16f,uStack_170));
  }
  uStack_158 = 0xf;
  uStack_160 = 0;
  uStack_170 = 0;
  if (0xf < uStack_f8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_10f,uStack_110));
  }
  uStack_f8 = 0xf;
  uStack_100 = 0;
  uStack_110 = 0;
  if (0xf < uStack_118) {
    __3_YAXPEAX_Z(CONCAT71(uStack_12f,uStack_130));
  }
  uStack_118 = 0xf;
  uStack_120 = 0;
  uStack_130 = 0;
  if (0xf < uStack_d8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_ef,uStack_f0));
  }
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(auStack_70[0]);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_1d8);
  return;
}

