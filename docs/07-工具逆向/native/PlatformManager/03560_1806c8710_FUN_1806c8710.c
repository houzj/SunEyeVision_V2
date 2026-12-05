
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c8710(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 uStack_80;
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  plVar1 = *(longlong **)(param_1 + 0x10);
  if (plVar1 == (longlong *)0x0) {
    if (*(char *)(param_1 + 0x30) == '\0') {
      auStack_78[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_1807655f8,0xcb0);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180765978);
      uVar2 = FUN_1806e5640(uVar2,param_1 + 0x38);
      uVar2 = FUN_1806e5700(uVar2,&UNK_18076599c);
      func_0x0001806e5630(auStack_78,uVar2);
      FUN_1806e55d0(auStack_68);
    }
    auStack_78[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_68,2,&UNK_1807655f8,0xcb3);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807659a0);
    uVar2 = FUN_1806e5640(uVar2,param_2);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807e4830);
    uVar2 = FUN_1806e5640(uVar2,param_5);
    func_0x0001806e5630(auStack_78,uVar2);
    FUN_1806e55d0(auStack_68);
  }
  else {
    uStack_80 = param_5;
    uStack_88 = param_4;
    (**(code **)(*plVar1 + 8))(plVar1,param_1 + 0x38,param_2,param_3);
  }
  *(undefined1 *)(param_1 + 0x30) = 1;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

