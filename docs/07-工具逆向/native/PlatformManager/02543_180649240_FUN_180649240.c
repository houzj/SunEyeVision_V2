
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180649240(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined4 *puVar4;
  undefined1 auStack_2d8 [32];
  undefined8 uStack_2b8;
  undefined1 auStack_2b0 [56];
  undefined1 auStack_278 [32];
  undefined1 auStack_258 [32];
  undefined *puStack_238;
  undefined1 *puStack_230;
  longlong lStack_228;
  undefined8 uStack_220;
  undefined1 auStack_218 [512];
  ulonglong uStack_18;
  
  uStack_2b8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_2d8;
  lStack_228 = 0;
  puStack_238 = &UNK_1807c9060;
  puStack_230 = auStack_218;
  uStack_220 = 500;
  (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
            (*(longlong **)(param_1 + 0x10),param_2,&puStack_238);
  *(longlong *)(param_1 + 0x50) = *(longlong *)(param_1 + 0x50) + lStack_228;
  if (*(ulonglong *)(param_1 + 0x40) < *(ulonglong *)(param_1 + 0x50)) {
    FUN_180649e60(param_1);
    *(longlong *)(param_1 + 0x50) = lStack_228;
  }
  lVar1 = lStack_228;
  lVar2 = fwrite(puStack_230,1,lStack_228,*(undefined8 *)(param_1 + 0x60));
  if (lVar2 != lVar1) {
    uVar3 = FUN_18063cf50(auStack_258,param_1 + 0x68);
    uVar3 = FUN_180596dd0(auStack_278,&UNK_1807e3e10,uVar3);
    puVar4 = (undefined4 *)_errno();
    FUN_18063ca70(auStack_2b0,uVar3,*puVar4);
    func_0x0001807464e2(auStack_2b0,&UNK_18084e428);
  }
  puStack_238 = &UNK_1807c9060;
  if (puStack_230 != auStack_218) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_2d8);
  return;
}

