
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fa5a0(undefined8 param_1,undefined8 param_2)

{
  byte bVar1;
  undefined4 uVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [8];
  undefined8 uStack_60;
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uVar2 = FUN_1807002f0(param_2);
  switch(uVar2) {
  case 1:
    uVar3 = FUN_1806fb670(param_2);
    break;
  case 2:
    uVar3 = FUN_1806fb8d0(param_2);
    break;
  case 3:
    uVar3 = FUN_1806fbf80(param_2);
    break;
  case 4:
    uVar3 = FUN_1806fc1e0(param_2);
    break;
  case 5:
  case 6:
  case 8:
  case 10:
    auStack_68[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0x6b4);
    uVar4 = FUN_1806e5700(uVar4,&UNK_18076ace0);
    func_0x0001806e5630(auStack_68,uVar4);
    FUN_1806e55d0(auStack_48);
  default:
    auStack_68[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0x6c3);
    uVar4 = FUN_1806e5700(uVar4,&UNK_180768590);
    func_0x0001806e5630(auStack_68,uVar4);
    FUN_1806e55d0(auStack_48);
    goto code_r0x0001806fa716;
  case 7:
    bVar1 = FUN_1806fb080(param_2);
    uVar3 = (uint)bVar1;
    break;
  case 9:
    uVar4 = FUN_1806fbd20(param_2);
    FUN_1806c8470(auStack_58,uVar4);
    goto code_r0x0001806fa716;
  }
  uStack_60 = ldiv((uVar3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
code_r0x0001806fa716:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

