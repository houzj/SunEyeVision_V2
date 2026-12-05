
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e7120(longlong param_1,int param_2,byte *param_3,byte *param_4)

{
  longlong *plVar1;
  int *piVar2;
  byte bVar3;
  byte bVar4;
  undefined4 uVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  undefined1 auStack_f8 [32];
  undefined1 *puStack_d8;
  undefined *puStack_d0;
  uint uStack_c8;
  uint uStack_c0;
  undefined4 uStack_b8;
  undefined1 auStack_a8 [8];
  longlong *plStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  if ((param_2 - 0x18a88U < 4000) || (param_2 - 110000U < 10000)) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar8 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_a8);
    uVar9 = (**(code **)(*(longlong *)*puVar8 + 0x60))();
    cVar6 = FUN_1806982f0(uVar9,param_2);
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_a0)(plStack_a0);
        LOCK();
        piVar2 = (int *)((longlong)plStack_a0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_a0 + 8))(plStack_a0);
        }
      }
    }
  }
  else {
    cVar6 = FUN_1806982f0(param_1 + 0x7d490);
  }
  if (cVar6 == '\0') {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_d0 = (undefined *)CONCAT44(puStack_d0._4_4_,param_2);
      puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x188a);
      FUN_18057a4b0(uVar9,4,&UNK_1807d95a8,&UNK_1807d95c8);
    }
    goto code_r0x0001805e73f9;
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar5 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  FUN_180679a00();
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  puVar10 = &uStack_70;
  if (0xf < uStack_58) {
    puVar10 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
  }
  puStack_d0 = (undefined *)CONCAT71(puStack_d0._1_7_,1);
  puStack_d8 = &uStack_90;
  iVar7 = FUN_1805de710(param_1,puVar10,uStack_60,uVar5);
  if (iVar7 == 0) {
    iVar7 = FUN_18067a070();
    if (iVar7 == 0) {
      cVar6 = FUN_18057a5b0(2);
      if (cVar6 != '\0') {
        bVar3 = *param_4;
        bVar4 = *param_3;
        uVar9 = FUN_18057a310();
        uStack_b8 = 0;
        uStack_c0 = (uint)bVar3;
        uStack_c8 = (uint)bVar4;
        puStack_d0 = (undefined *)CONCAT44(puStack_d0._4_4_,param_2);
        puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1899);
        FUN_18057a4b0(uVar9,2,&UNK_1807d96b0,&UNK_1807d95c8);
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_d0 = &UNK_1807d9588;
        puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1897);
        goto code_r0x0001805e7357;
      }
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_d0 = &UNK_1807d59d8;
      puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1894);
code_r0x0001805e7357:
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807d95c8);
    }
  }
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
code_r0x0001805e73f9:
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_f8);
  return;
}

