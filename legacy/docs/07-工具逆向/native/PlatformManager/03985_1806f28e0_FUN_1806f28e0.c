
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f28e0(undefined4 param_1,longlong param_2,longlong *param_3,longlong param_4)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  if (param_2 == 0) {
    uVar2 = (**(code **)(*plVar1 + 0x10))(plVar1,param_3);
    FUN_1806f44b0(param_4,param_1,uVar2);
  }
  else if ((*(int *)(param_2 + 0x40) == 3) || (*(int *)(param_2 + 0x3c) != 0xb)) {
    auStack_78[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_1807696d8,0x1c7);
    uVar2 = FUN_1806e5700(uVar2,&UNK_180766a88);
    func_0x0001806e5630(auStack_78,uVar2);
    FUN_1806e55d0(auStack_68);
  }
  else {
    uVar2 = (**(code **)(*plVar1 + 0x130))(plVar1,param_3,param_2,*(undefined8 *)(param_4 + 0x48));
    FUN_1806f2f00(param_4,uVar2);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

