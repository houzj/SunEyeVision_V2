
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bcd70(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  if (*(int *)(param_2 + 0x40) != 3) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_180762470,0x1ac);
    uStack_54 = 1;
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807626b8);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
  }
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4)) {
  case 1:
  case 8:
    FUN_1806bfb10();
    break;
  case 2:
    FUN_1806bfc90();
    break;
  case 3:
    FUN_1806bfb70();
    break;
  case 4:
    FUN_1806bfcf0();
    break;
  case 5:
    FUN_1806bfc30();
    break;
  case 6:
    FUN_1806bfbd0();
    break;
  case 7:
    FUN_1806bfd50();
    break;
  case 9:
    FUN_1806bfe70();
    break;
  case 10:
    cVar1 = func_0x0001806e3890(param_2);
    if (cVar1 == '\0') {
      FUN_1806bfe10();
    }
    else {
      FUN_1806bfdb0();
    }
    break;
  default:
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_180762470,0x1c8);
    uVar2 = FUN_1806e5700(uVar2,&UNK_180762b40);
    func_0x0001806e5630(auStack_58,uVar2);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

