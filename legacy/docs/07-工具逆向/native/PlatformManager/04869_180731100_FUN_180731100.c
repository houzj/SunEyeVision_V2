
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180731100(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(param_1 + 8) * 4)) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    break;
  case 9:
  case 10:
    break;
  default:
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180772010,0x6a6);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180768590);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

