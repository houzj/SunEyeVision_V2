
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180656700(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 *puStack_80;
  undefined8 *puStack_78;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined8 auStack_58 [2];
  undefined8 uStack_48;
  ulonglong uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  ulonglong uStack_28;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    puVar7 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar7 = (undefined8 *)*param_2;
    }
    uVar6 = FUN_18057a310();
    puStack_80 = (undefined8 *)CONCAT44(puStack_80._4_4_,*(undefined4 *)(param_1 + 0x50));
    uStack_88 = 0x32b;
    puStack_78 = puVar7;
    FUN_18057a4b0(uVar6,2,&UNK_1807e51b8,&UNK_1807e5190);
  }
  lVar1 = param_1 + 0x1d8;
  lStack_68 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  iVar5 = FUN_1806564a0(param_1,param_2);
  if (iVar5 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar6 = FUN_18057a310();
      uStack_88 = 0x332;
      puStack_80 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807e51e0,&UNK_1807e5190);
    }
  }
  else {
    uStack_40 = 0xf;
    uStack_48 = 0;
    auStack_58[0]._0_1_ = 0;
    uStack_38 = 0;
    uStack_30 = 0;
    uStack_38 = FUN_180596c10();
    uStack_48 = 0;
    puVar7 = auStack_58;
    if (0xf < uStack_40) {
      puVar7 = (undefined8 *)CONCAT71(auStack_58[0]._1_7_,(undefined1)auStack_58[0]);
    }
    *(undefined1 *)puVar7 = 0;
    FUN_1805966b0(&uStack_38);
    if (auStack_58 != param_2) {
      FUN_180577f30(auStack_58,param_2,0,0xffffffffffffffff);
    }
    lVar2 = *(longlong *)(param_1 + 0x200);
    lVar8 = FUN_1805a3ce0();
    if (*(longlong *)(param_1 + 0x208) == 0x3fffffffffffffe) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    *(longlong *)(param_1 + 0x208) = *(longlong *)(param_1 + 0x208) + 1;
    *(longlong *)(lVar2 + 8) = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    FUN_1805966b0(&uStack_38);
    __3_YAXPEAX_Z(uStack_38);
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(auStack_58[0]._1_7_,(undefined1)auStack_58[0]));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    auStack_58[0]._0_1_ = 0;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

