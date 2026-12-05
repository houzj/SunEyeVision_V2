
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180726130(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  *(undefined1 *)((longlong)param_1 + 0xf9) = 1;
  if ((longlong *)*param_1 == (longlong *)0x0) {
    auStack_78[0] = 0;
    if (param_2 < 0) {
      uVar1 = func_0x0001806e5510(auStack_68,2,&UNK_180770460,0x12f);
      uVar2 = *(undefined8 *)(param_1[0x1d] + 8);
      uVar1 = FUN_1806e5700(uVar1,&UNK_1807704d8);
      uVar2 = FUN_1806e5640(uVar1,uVar2);
      uVar2 = FUN_1806e5700(uVar2,&UNK_1807e4830);
      uVar2 = FUN_1806e5640(uVar2,param_4);
      func_0x0001806e5630(auStack_78,uVar2);
      FUN_1806e55d0(auStack_68);
    }
    else {
      uVar1 = func_0x0001806e5510(auStack_68,2,&UNK_180770460,0x12a);
      uVar2 = *(undefined8 *)(param_1[0x1d] + 8);
      uVar1 = FUN_1806e5700(uVar1,&UNK_1807704d8);
      uVar2 = FUN_1806e5640(uVar1,uVar2);
      uVar2 = FUN_1806e5700(uVar2,&UNK_1807e4830);
      uVar2 = FUN_1806e5670(uVar2,param_2 + 1);
      uVar2 = FUN_1806e5700(uVar2,&UNK_1807ebe90);
      uVar2 = FUN_1806e5670(uVar2,param_3 + 1);
      uVar2 = FUN_1806e5700(uVar2,&UNK_1807e4830);
      uVar2 = FUN_1806e5640(uVar2,param_4);
      func_0x0001806e5630(auStack_78,uVar2);
      FUN_1806e55d0(auStack_68);
    }
  }
  else {
    (**(code **)(*(longlong *)*param_1 + 8))();
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

