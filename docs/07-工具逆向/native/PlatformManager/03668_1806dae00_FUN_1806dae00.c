
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dae00(undefined8 param_1,undefined8 param_2,ulonglong param_3,int param_4,
                  undefined8 param_5)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_4 != 3) {
    if (param_4 == 0x10) {
      FUN_1806f65e0(param_5);
      goto code_r0x0001806daea8;
    }
    if (param_4 != 0x12) {
      auStack_58[0] = 0;
      uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_1807655f8,0x184c);
      uVar1 = FUN_1806e5700(uVar1,&UNK_180767820);
      uVar1 = FUN_1806e5670(uVar1,param_4);
      func_0x0001806e5630(auStack_58,uVar1);
      FUN_1806e55d0(auStack_48);
      goto code_r0x0001806daea8;
    }
    param_3 = (longlong)param_3 >> 0x3f ^ param_3 * 2;
  }
  FUN_1806f68c0(param_5,param_2,param_3);
code_r0x0001806daea8:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

