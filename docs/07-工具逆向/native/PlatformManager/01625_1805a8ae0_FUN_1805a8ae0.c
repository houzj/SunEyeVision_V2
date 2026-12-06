
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a8ae0(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 *puStack_80;
  undefined4 uStack_78;
  undefined4 uStack_70;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined8 auStack_50 [2];
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar4 = FUN_18057a5b0(4);
  if (cVar4 != '\0') {
    puVar7 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      puVar7 = (undefined8 *)*param_4;
    }
    uVar5 = FUN_18057a310();
    uStack_88 = 0x1fc;
    puStack_80 = puVar7;
    uStack_78 = param_2;
    uStack_70 = param_3;
    FUN_18057a4b0(uVar5,4,&UNK_1807ce4b8,&UNK_1807ce3f8);
  }
  lVar1 = param_1 + 0xc0;
  lStack_68 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  auStack_50[0]._0_1_ = 0;
  uStack_58 = 0xffffffff;
  uStack_54 = 0;
  FUN_180577de0(auStack_50,&UNK_1807c90ad,0);
  uStack_58 = param_2;
  uStack_54 = param_3;
  if (auStack_50 != param_4) {
    FUN_180577f30(auStack_50,param_4,0,0xffffffffffffffff);
  }
  lVar2 = *(longlong *)(param_1 + 0xe8);
  lVar6 = FUN_1805a9d20();
  if (*(longlong *)(param_1 + 0xf0) != 0x492492492492491) {
    *(longlong *)(param_1 + 0xf0) = *(longlong *)(param_1 + 0xf0) + 1;
    *(longlong *)(lVar2 + 8) = lVar6;
    **(longlong **)(lVar6 + 8) = lVar6;
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(CONCAT71(auStack_50[0]._1_7_,(undefined1)auStack_50[0]));
    }
    uStack_38 = 0xf;
    uStack_40 = 0;
    auStack_50[0]._0_1_ = 0;
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
    return;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

