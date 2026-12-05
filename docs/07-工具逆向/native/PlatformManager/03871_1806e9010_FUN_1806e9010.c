
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e9010(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_64 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_1807689b8,&UNK_180768940);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_1807689b8,&UNK_1807689c8);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
    case 1:
    case 8:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 2:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 3:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 4:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 5:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 6:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 7:
      FUN_1806e6490(param_1,param_2,param_3);
      break;
    case 9:
    case 10:
      cVar1 = func_0x0001806e3890(param_3);
      if (cVar1 == '\0') {
        FUN_1806e6490(param_1,param_2,param_3);
      }
      else {
        uVar2 = FUN_1806e6490(param_1,param_2,param_3);
        FUN_1806fbcc0(uVar2);
      }
      break;
    default:
      auStack_68[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_58,3,&UNK_1807685a0,0x31c);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180768590);
      func_0x0001806e5630(auStack_68,uVar2);
      FUN_1806e55d0(auStack_58);
    }
  }
  else {
    func_0x000180730140(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

