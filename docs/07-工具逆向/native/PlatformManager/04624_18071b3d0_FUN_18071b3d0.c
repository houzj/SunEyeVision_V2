
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18071b3d0(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 0x40) == 3) {
    switch(*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_1 + 0x3c) * 4) + -1) {
    case 0:
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
    case 6:
    case 7:
      break;
    case 8:
      break;
    case 9:
      func_0x0001806e3890(param_1);
      break;
    default:
code_r0x00018071b470:
      auStack_58[0] = 0;
      uVar1 = func_0x0001806e5510(auStack_48,2,&UNK_18076f980,0xa1);
      uVar1 = FUN_1806e5700(uVar1,&UNK_180768590);
      func_0x0001806e5630(auStack_58,uVar1);
      FUN_1806e55d0(auStack_48);
    }
  }
  else {
    switch(*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_1 + 0x3c) * 4) + -1) {
    case 0:
    case 2:
    case 5:
    case 7:
      break;
    case 1:
    case 3:
    case 4:
    case 8:
    case 9:
      break;
    case 6:
      break;
    default:
      goto code_r0x00018071b470;
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

