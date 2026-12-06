
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dc040(void)

{
  undefined8 uVar1;
  int in_R9D;
  undefined8 in_stack_00000028;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (in_R9D == 4) {
    FUN_1806f68c0(in_stack_00000028);
  }
  else if (in_R9D == 6) {
    FUN_1806f65e0();
  }
  else {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_1807655f8,0x186e);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180767870);
    uVar1 = FUN_1806e5670(uVar1,in_R9D);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

