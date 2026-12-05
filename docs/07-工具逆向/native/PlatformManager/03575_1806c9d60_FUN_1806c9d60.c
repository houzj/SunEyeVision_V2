
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c9d60(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined1 auStack_68 [8];
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  plVar1 = *(longlong **)(param_1 + 0x10);
  if (plVar1 == (longlong *)0x0) {
    auStack_68[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_58,1,&UNK_1807655f8,0xce6);
    uVar2 = FUN_1806e5640(uVar2,param_1 + 0x38);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807eca04);
    uVar2 = FUN_1806e5640(uVar2,param_2);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807e4830);
    uVar2 = FUN_1806e5640(uVar2,param_5);
    func_0x0001806e5630(auStack_68,uVar2);
    FUN_1806e55d0(auStack_58);
  }
  else {
    uStack_70 = param_5;
    uStack_78 = param_4;
    (**(code **)(*plVar1 + 0x10))(plVar1,param_1 + 0x38,param_2,param_3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

