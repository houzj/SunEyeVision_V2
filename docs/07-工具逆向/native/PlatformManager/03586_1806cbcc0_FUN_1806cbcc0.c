
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806cbcc0(undefined8 *param_1,longlong param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_128 [32];
  longlong *plStack_108;
  longlong *plStack_100;
  undefined8 uStack_f8;
  undefined1 auStack_e8 [208];
  ulonglong uStack_18;
  
  uStack_f8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  func_0x000180149b20(*param_1);
  FUN_1806e2ae0(param_1[4] + 0x18,&plStack_108,*(undefined8 *)(param_2 + 0x18));
  lVar2 = 0;
  if (plStack_108 != plStack_100) {
    do {
      lVar2 = lVar2 + 1;
      plStack_108 = (longlong *)*plStack_108;
    } while (plStack_108 != plStack_100);
    if (lVar2 != 0) goto code_r0x0001806cbd8b;
  }
  uVar1 = FUN_1806c6ed0(auStack_e8,param_1,param_1[4],param_1[2]);
  lVar2 = FUN_1806cb900(uVar1,param_2);
  FUN_1806c79b0(auStack_e8);
  if (lVar2 == 0) {
    FUN_1806c4050(param_1[4] + 0x18,&plStack_108,*(undefined8 *)(param_2 + 0x18),
                  uRam000000018085cdcc);
  }
code_r0x0001806cbd8b:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_128);
  return;
}

