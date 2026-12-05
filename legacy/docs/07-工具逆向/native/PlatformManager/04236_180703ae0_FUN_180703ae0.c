
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180703ae0(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_188 [32];
  undefined1 auStack_168 [16];
  undefined8 uStack_158;
  undefined4 uStack_150;
  undefined8 uStack_148;
  undefined1 auStack_140 [56];
  undefined1 auStack_108 [224];
  ulonglong uStack_28;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  FUN_180706c70(auStack_108);
  cVar1 = func_0x0001806f6060(auStack_108,param_2,param_3);
  if (cVar1 == '\0') {
    auStack_168[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_140,2,&UNK_18076b9f0,0x13a);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ba40);
    func_0x0001806e5630(auStack_168,uVar2);
    FUN_1806e55d0(auStack_140);
  }
  else {
    uStack_158 = param_2;
    uStack_150 = param_3;
    FUN_180703d80(param_1 + 8,auStack_108,&uStack_158);
  }
  FUN_1807070b0(auStack_108);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_188);
  return;
}

