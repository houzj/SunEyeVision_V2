
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fa900(longlong *param_1,longlong *param_2)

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
  uVar1 = FUN_1807002f0(param_2);
  FUN_1806bdc80(param_1,uVar1);
  switch((int)param_1[1]) {
  case 1:
  case 3:
    *(int *)param_1 = (int)*param_2;
    break;
  case 2:
  case 4:
    *param_1 = *param_2;
    break;
  case 5:
  case 6:
  case 8:
  case 10:
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0xf2);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ace0);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
    break;
  case 7:
    *(char *)param_1 = (char)*param_2;
    break;
  case 9:
    if (*param_1 != *param_2) {
      FUN_180577f30(*param_1,*param_2,0,0xffffffffffffffff);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

