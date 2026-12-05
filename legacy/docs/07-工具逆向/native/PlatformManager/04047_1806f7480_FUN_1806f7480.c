
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f7480(int *param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if ((*(longlong **)(param_1 + 4) != (longlong *)0x0) &&
     (0 < (param_1[2] - *param_1) + param_1[7] + param_1[0xb])) {
    (**(code **)(**(longlong **)(param_1 + 4) + 0x10))();
    param_1[6] = param_1[6] + ((*param_1 - param_1[2]) - param_1[0xb]);
    *(undefined8 *)(param_1 + 2) = *(undefined8 *)param_1;
    param_1[0xb] = 0;
    param_1[7] = 0;
  }
  if (param_1[0xd] == -2) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,1,&UNK_18076a0c0,0x51);
    uVar1 = FUN_1806e5700(uVar1,&UNK_18076a108);
    uVar1 = FUN_1806e5670(uVar1,param_1[6]);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

