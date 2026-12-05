
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806295a0(undefined8 param_1,longlong param_2,ulonglong param_3,ulonglong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined8 ***pppuVar8;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  ulonglong uStack_b0;
  ulonglong uStack_a8;
  undefined1 auStack_98 [8];
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [8];
  longlong *plStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  longlong lStack_60;
  ulonglong uStack_58;
  undefined8 **appuStack_50 [2];
  longlong lStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x164c);
    FUN_18057a4b0(uVar4,2,&UNK_1807e17f0,&UNK_1807e1820);
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar5 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_80);
  FUN_1805b76f0(*puVar5,appuStack_50);
  uVar6 = 0xffffffffffffffff;
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_78 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar2 = (int *)((longlong)plStack_78 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_78 + 8))(plStack_78);
      }
    }
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar5 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_98);
  FUN_1805b7730(*puVar5,&uStack_70);
  if (plStack_90 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_90 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_90)(plStack_90);
      LOCK();
      piVar2 = (int *)((longlong)plStack_90 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_90 + 8))(plStack_90);
      }
    }
  }
  uVar7 = lStack_40 + 5 + lStack_60;
  if (param_3 < uVar7) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x1656);
      uStack_b0 = param_3;
      uStack_a8 = uVar7;
      FUN_18057a4b0(uVar4,4,&UNK_1807e17c0,&UNK_1807e1820);
    }
    *param_4 = uVar7;
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
    }
    uStack_58 = 0xf;
    lStack_60 = 0;
    uStack_70 = 0;
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(appuStack_50[0]);
    }
  }
  else {
    puStack_b8 = &uStack_70;
    if (0xf < uStack_58) {
      puStack_b8 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
    }
    pppuVar8 = appuStack_50;
    if (0xf < uStack_38) {
      pppuVar8 = (undefined8 ***)appuStack_50[0];
    }
    _snprintf(param_2,param_3 - 1,&UNK_1807e17b0,pppuVar8);
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
    }
    uStack_58 = 0xf;
    lStack_60 = 0;
    uStack_70 = 0;
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(appuStack_50[0]);
    }
    do {
      uVar6 = uVar6 + 1;
    } while (*(char *)(param_2 + uVar6) != '\0');
    *param_4 = uVar6;
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_b0 = uStack_b0 & 0xffffffff00000000;
      puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x1663);
      FUN_18057a4b0(uVar4,2,&UNK_1807e18d8,&UNK_1807e1820);
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_d8);
  return;
}

