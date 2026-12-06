
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c73f0(longlong *param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  longlong *plStack_58;
  undefined1 auStack_50 [56];
  ulonglong uStack_18;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_64 = 0;
  *param_1 = param_2;
  plStack_58 = param_1;
  FUN_18071a930(param_1 + 3);
  if (*param_1 == 0) {
    auStack_68[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_50,3,&UNK_1807655f8,0x15a0);
    uStack_64 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_180766ea0);
    func_0x0001806e5630(auStack_68,uVar1);
    FUN_1806e55d0(auStack_50);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

