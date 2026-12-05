
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bc470(int *param_1,int *param_2)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  if (param_2 == param_1) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180762b80,0x476);
    uStack_54 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807c58f0);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  if (*param_2 != 0) {
    FUN_1806bd140(param_1,*param_1 + *param_2);
    func_0x000180746604(*(longlong *)(param_1 + 2) + ((longlong)*param_1 + 2) * 4,
                        *(longlong *)(param_2 + 2) + 8,(longlong)*param_2 << 2);
    *param_1 = *param_1 + *param_2;
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

