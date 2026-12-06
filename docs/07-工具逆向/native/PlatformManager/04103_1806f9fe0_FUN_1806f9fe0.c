
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f9fe0(undefined8 *param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 1) != *(int *)(param_2 + 1)) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0xd1);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076acc0);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
  }
  uVar1 = FUN_1807002f0(param_1);
  switch(uVar1) {
  case 1:
  case 3:
    break;
  case 2:
  case 4:
    break;
  case 5:
  case 6:
  case 8:
  case 10:
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0xd8);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ace0);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
  default:
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0xe7);
    uVar2 = FUN_1806e5700(uVar2,&UNK_180768590);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
    break;
  case 7:
    break;
  case 9:
    FUN_1805b2b90(*param_1,*param_2);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

